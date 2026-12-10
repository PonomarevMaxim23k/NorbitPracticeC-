using _5_1.Data;
using _5_1.Models;
using _5_1.Services;

namespace _5_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var report = StoreAnalyticsService.BuildReport(
                    categories: TestDataFactory.Categories,
                    suppliers: TestDataFactory.Suppliers,
                    products: TestDataFactory.Products,
                    orders: TestDataFactory.Orders,
                    minPrice: null,
                    maxPrice: null,
                    categoryId: null,
                    searchText: null,
                    pageNumber: 1,
                    pageSize: 10);
            Console.WriteLine($"Всего товаров: {report.TotalProducts}");
            Console.WriteLine($"Средняя цена: {report.AverageActiveProductPrice:F2}");
            Console.WriteLine($"Всего товаров в наличии: {report.ActiveProducts}");
            Console.WriteLine($"Всего товаров нет в наличии: {report.OutOfStockProducts}");
            Console.WriteLine($"Стоимость товаров на складе: {report.TotalStockValue:F2}");


            Console.WriteLine();
            //Вывод отчета по категориям
            Console.WriteLine("--Категории--");
            foreach(var category in report.Categories)
            {
                Console.WriteLine($"- {category.CategoryName} товаров: {category.ProductCount}, сумма: {category.TotalStockValue:F2}");
            }
            //Вывод отчета по странице каталога
            Console.WriteLine();
            Console.WriteLine("--Страница каталога--");
            foreach (var product in report.CatalogPage)
            {
                Console.WriteLine($"{product.Id}. {product.Name,-15} [{product.CategoryName}] - {product.SupplierName} - {product.Price:F2} Р ({product.StockStatus})");
            }
            //Вывод отчета по топ продажам
            Console.WriteLine("--Топ продаж--");
            foreach (var product in report.TopSellingProducts)
            {
                Console.WriteLine($"{product.ProductName} - Продано: {product.TotalQuantity}, Заказов: {product.OrdersCount}, Выручка: {product.Revenue:F2} Р");
            }

        }
    }
}
