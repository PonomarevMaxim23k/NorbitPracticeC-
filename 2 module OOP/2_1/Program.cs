using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2_1
{

    /// <summary>
    /// Для работы был выбран Вариант 2.
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            int IdCounter = 0;
            try 
            {
                Console.Write("Введите ID товара: ");
                int id = int.Parse(Console.ReadLine());

                Console.Write("Введите наименование товара: ");
                string name = Console.ReadLine();

                Console.Write("Введите описание товара: ");
                string description = Console.ReadLine();

                Console.Write("Введите категорию: ");
                string category = Console.ReadLine();

                Console.Write("Введите цену: ");
                decimal price = decimal.Parse(Console.ReadLine());

                Console.Write("Введите срок годности (в днях): ");
                int productionLifeDays = int.Parse(Console.ReadLine());

                Console.Write("Введите дату производства (дд.мм.гггг): ");
                DateTime productionDate = DateTime.ParseExact(Console.ReadLine(), "dd.MM.yyyy", null);

                // Создание объекта класса Product
                Product product = new Product(IdCounter, name, description, category, price, productionDate, productionLifeDays);

                // Вывод результата ToString()
                Console.WriteLine("\n=== Информация о товаре ===");
                Console.WriteLine(product.ToString());
            }
            catch (FormatException)
            {
                Console.WriteLine("\nОшибка: Неверный формат числа или даты.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"\nОшибка валидации: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nНепредвиденная ошибка: {ex.Message}");
            }
            IdCounter++;
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        } 
        
    }
public class Product
{

    private int _id;
    private string _name;
    private string _description;
    private string _category;
    private decimal _price;
    private DateTime _productionDate;
    private int _productionLifeDays;

    public int Id
    {
        get => _id; set { _id = value; }
    }
    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentNullException("Название не может быть пустым.");
            _name = value.Trim();
        }
    }
    public string Description
    {
        get => _description;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                _description = null;
            else
                _description = value.Trim();
        }
    }
    public string Category
    {
        get => _category;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                _category = null;
            else
                _category = value.Trim();
        }
    }
    public decimal Price
    {
        get => _price;
        set
        {
            if (value < 0)
                throw new ArgumentNullException("Цена товара не может быть отрицательной.");
            else
                _price = value;
        }
    }
    public DateTime ProductionDate
    {
        get => _productionDate;
        set
        {
            if (value > DateTime.Today)
                throw new ArgumentException("Дата производства не может быть в будущем.");
            else
                _productionDate = value;
        }
    }


    public int ProductionLifeDays
    {
        get => _productionLifeDays;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Срок годности должен быть положительным числом.");
            else
                _productionLifeDays = value;
        }
    }
    //Свойство окончания срока годности
    public DateTime ExpirationDate => ProductionDate.AddDays(ProductionLifeDays);

    // Конструктор класса
    public Product(int id, string name, string description, string category, decimal price, DateTime productionDate, int productionLifeDays)
    {
        Id = id;
        Name = name;
        Description = description;
        Category = category;
        Price = price;
        ProductionDate = productionDate;
        ProductionLifeDays = productionLifeDays;
    }

    //Переопределение ToString()
    public override string ToString()
    {
        return
                $"ID: {Id}\n" +
                $"Товар: {Name}\n" +
                $"Категория: {Category}\n" +
                $"Описание: {Description}\n" +
                $"Цена: {Price:C}\n" +
                $"Дата производства: {ProductionDate:dd.MM.yyyy}\n" +
                $"Срок годности: {ProductionLifeDays} дней\n" +
                $"Годен до: {ExpirationDate:dd.MM.yyyy}";
    }
}
}
