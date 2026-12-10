using _5_1.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace _5_1.Services
{
    public class StoreAnalyticsService
    {
        public static StoreAnalyticsReport BuildReport(
            IEnumerable<Category> categories,
            IEnumerable<Supplier> suppliers,
            IEnumerable<Product> products,
            IEnumerable<Order> orders,
            decimal? minPrice,
            decimal? maxPrice,
            int? categoryId,
            string? searchText,
            int pageNumber,
            int pageSize)
        {

            ArgumentNullException.ThrowIfNull(categories, nameof(categories));
            ArgumentNullException.ThrowIfNull(suppliers, nameof(suppliers));
            ArgumentNullException.ThrowIfNull(products, nameof(products));
            ArgumentNullException.ThrowIfNull(orders, nameof(orders));
            if (pageNumber < 1) throw new ArgumentOutOfRangeException(nameof(pageNumber), "Номер страницы должен быть больше 0.");
            if (pageSize < 1) throw new ArgumentOutOfRangeException(nameof(pageSize), "Размер страницы должен быть больше 0.");

            var productList = products.ToList();
            int totalCount = productList.Count;

            decimal averagePrice = productList.Where(p => p.IsActive)
                .Select(p => (decimal?)p.Price)
                .Average() ?? 0m;


            //DTO Товара
            var catalogQuery =
                from p in productList
                join c in categories
                    on p.CategoryId equals c.Id into catGroup
                from c in catGroup.DefaultIfEmpty()
                join s in suppliers
                    on p.SupplierId equals s.Id into supGroup
                from s in supGroup.DefaultIfEmpty()
                orderby p.Price descending, p.Name
                select new ProductCatalogItem(
                    Id: p.Id,
                    Name: p.Name,
                    CategoryName: c?.Name ?? "Неизвестная категория",
                    SupplierName: s?.Name ?? "Неизвестный поставщик",
                    Price: p.Price,
                    PriceWithTax: Decimal.Round(p.Price * 1.2m, 2, MidpointRounding.AwayFromZero),
                    StockStatus: p.StockQuantity switch
                    {
                        0 => "Нет в наличии",
                        <= 5 => "Осталось мало",
                        _ => "В наличии"
                    },
                    IsActive: p.IsActive
                );
            //Формирование страницы каталога
            var page = catalogQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .OrderBy(p => p.Price)
                .ToList();


            // Отчет по категориям
            var categorySummaries =
                from c in categories
                let catProducts = productList.Where(p => p.CategoryId == c.Id).ToList()
                orderby c.Name
                select new CategoryStockReport(
                    CategoryName: c.Name,
                    ProductCount: catProducts.Count(),
                    ActiveProductCount: catProducts.Count(p => p.IsActive),
                    InStockProductCount: catProducts.Where(p => p.StockQuantity > 0).Count(),
                    TotalStockQuantity: catProducts.Sum(p => p.StockQuantity),
                    TotalStockValue: catProducts.Sum(p => p.Price * p.StockQuantity),
                    AveragePrice: catProducts.Select(p => (decimal?)p.Price).Average(),
                    MinPrice: catProducts.Min(p => (decimal?)p.Price),
                    MaxPrice: catProducts.Max(p => (decimal?)p.Price)
                    );

            //Отчет по продажам
            var productsSold = orders
                .SelectMany(order => order.Items, (order, item) => new
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    LineTotal = item.Quantity * item.UnitPrice
                })

                .Join(products, sale => sale.ProductId, product => product.Id, (sale, product) => new
                {
                    sale.OrderId,
                    sale.ProductId,
                    ProductName = product.Name,
                    sale.Quantity,
                    sale.UnitPrice,
                    sale.LineTotal
                })

                .GroupBy(sale => sale.ProductId)

                .Select(group => new ProductSalesReport(
                    ProductId: group.Key,
                    ProductName: group.First().ProductName,
                    TotalQuantity: group.Sum(sale => sale.Quantity),
                    OrdersCount: group.Select(sale => sale.OrderId).Distinct().Count(),
                    Revenue: group.Sum(sale => sale.LineTotal)))
                .OrderByDescending(report => report.Revenue)
                .ThenByDescending(report => report.TotalQuantity)
                .ThenBy(report => report.ProductName)
                .ThenBy(report => report.ProductId)
                .Take(5)
                .ToList();
                


            // Сборка итогового отчета
            return new StoreAnalyticsReport(
                TotalProducts: totalCount,
                ActiveProducts: productList.Count(p => p.IsActive),
                OutOfStockProducts: productList.Count(p => p.StockQuantity == 0),
                TotalStockValue: productList.Sum(p => p.Price * p.StockQuantity),
                AverageActiveProductPrice: productList
                .Where(p => p.IsActive)
                .Select(p => (decimal?)p.Price).Average(),
                CatalogPage: page,
                Categories: categorySummaries.ToList(),
                TopSellingProducts: productsSold
                );
        }



    }

}
