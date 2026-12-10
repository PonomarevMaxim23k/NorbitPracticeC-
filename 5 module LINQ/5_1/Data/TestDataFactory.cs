using _5_1.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace _5_1.Data
{
    public class TestDataFactory
    {
        public static IReadOnlyList<Category> Categories { get; } = new Category[]
    {
        new(1, "Электроника"),
        new(2, "Бытовая техника"),
        new(3, "Одежда"),
        new(4, "Книги"),
        new(5, "Игрушки"),                       // категория без товаров
    };

        public static IReadOnlyList<Supplier> Suppliers { get; } = new Supplier[]
        {
        new(1, "ООО «ТехноПоставка»", 4.7m),
        new(2, "ООО «БытСервис»", 4.2m),
        new(3, "ИП Смирнов А.А.", 3.9m),
        new(4, "ООО «Книжный мир»", 4.8m),
        new(5, "ООО «Резерв-Поставка»", 4.0m),  // поставщик без товаров
        };

        public static IReadOnlyList<Product> Products { get; } = new Product[]
        {
        // Электроника
        new(1,  "Смартфон Alpha X",        1, 1,    29990m, 15,  true,  new DateTime(2026, 9, 1)),
        new(2,  "Смартфон Beta Y",         1, 1,    19990m, 20,  true,  new DateTime(2026, 9, 1)),
        new(3,  "Наушники беспроводные",   1, 1,    4990m,  50,  true,  new DateTime(2026, 9, 5)),
        new(4,  "Power bank 10000 мА·ч",   1, 1,    1990m,  0,   true,  new DateTime(2026, 9, 10)),
        new(5,  "Кабель USB-C",            1, 1,    490m,   200, true,  new DateTime(2026, 9, 12)),
        new(6,  "Умные часы Fit Band",     1, 1,    9990m,  12,  true,  new DateTime(2026, 9, 15)),
        new(21, "Кабель HDMI",             1, 1,    490m,   80,  true,  new DateTime(2026, 10, 20)),
        new(22, "Чехол для смартфона",     1, 1,    790m,   60,  true,  new DateTime(2026, 10, 20)),
        new(23,  "Чайник электрический",    1, 1,    2490m,  30,  true,  new DateTime(2026, 9, 20)), 

        // Бытовая техника
        new(7,  "Чайник электрический",    2, 2,    2490m,  30,  true,  new DateTime(2026, 9, 20)),
        new(8,  "Микроволновая печь",      2, 2,    7990m,  8,   true,  new DateTime(2026, 9, 20)),
        new(9,  "Пылесос компактный",      2, 2,    12990m, 5,   true,  new DateTime(2026, 9, 25)),
        new(10, "Тостер",                  2, 2,    2490m,  18,  true,  new DateTime(2026, 9, 25)),

        // Одежда
        new(11, "Футболка базовая",        3, 3,    990m,   100, true,  new DateTime(2026, 10, 1)),
        new(12, "Джинсы классические",     3, 3,    3490m,  40,  true,  new DateTime(2026, 10, 1)),
        new(13, "Куртка зимняя",           3, 3,    8990m,  7,   true,  new DateTime(2026, 10, 5)),
        new(14, "Носки (набор 5 пар)",     3, null, 390m,   150, true,  new DateTime(2026, 10, 5)),

        // Книги
        new(15, "«Чистый код»",            4, 4,    1490m,  25,  true,  new DateTime(2026, 10, 10)),
        new(16, "«Совершенный код»",       4, 4,    1690m,  15,  true,  new DateTime(2026, 10, 10)),
        new(17, "«Грокаем алгоритмы»",     4, 4,    1290m,  10,  true,  new DateTime(2026, 10, 12)),
        new(18, "«Справочник по C# 5.0»",  4, 4,    590m,   3,   false, new DateTime(2026, 10, 12)),
        new(19, "«Паттерны проектирования»", 4, 4,  1890m,  6,   true,  new DateTime(2026, 10, 15)),
        new(20, "«Искусство программирования»", 4, 4, 2990m, 4,  true,  new DateTime(2026, 10, 15)),
        };
        public static IReadOnlyList<Order> Orders { get; } = new Order[]
        { 
        
        };
    }
}
