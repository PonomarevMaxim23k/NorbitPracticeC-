using System;
using System.Collections.Generic;
using System.Linq;

namespace _3_1
{
    internal class Program
    {
        static void Main()
        {
            // Проверка Методов и конструкторов
            var s = new SmartStack<int>();
            s.Push(1); s.Push(2); s.Push(3);
            Console.WriteLine($"push 1, push 2, push 3: {string.Join(",", s)}");

            var s2 = new SmartStack<int>(new[] { 10, 20, 30 });
            Console.WriteLine($"из массива: {string.Join(",", s2)}");

            Console.WriteLine($"Pop: {s2.Pop()}, осталось: {string.Join(",", s2)}");
            Console.WriteLine($"Peek: {s2.Peek()}, осталось: {string.Join(",", s2)}");

            s2.PushRange(new[] { 40, 50 });
            Console.WriteLine($"PushRange: {string.Join(",", s2)}");

            Console.WriteLine($"Contains(20): {s2.Contains(20)}, Contains(99): {s2.Contains(99)}");
            Console.WriteLine($"s2[0]={s2[0]}, s2[1]={s2[1]}");

            var s3 = new SmartStack<int>();
            s3.Push(0); s3.Push(0);
            Console.WriteLine($"нули: Count={s3.Count}, IsEmpty={s3.IsEmpty}, {string.Join(",", s3)}");

            var s4 = new SmartStack<int>(2);
            s4.Push(1); s4.Push(2); s4.Push(3);
            Console.WriteLine($"ресайз: Capacity={s4.Capacity}, {string.Join(",", s4)}");

            Console.WriteLine("Ошибки:");

            try { new SmartStack<int>().Pop(); }
            catch (Exception ex) { Console.WriteLine($"Pop на пустом стеке: {ex.Message}"); }

            try { new SmartStack<int>(-1); }
            catch (Exception ex) { Console.WriteLine($"Отрицательный размер стека: {ex.Message}"); }

            try { var x = s2[999]; }
            catch (Exception ex) { Console.WriteLine($"Индекс вне диапазона стека: {ex.Message}"); }
            Console.ReadKey();
        }

    }


    public class SmartStack<T>
    {
        // Создание переменных
        private T[] _items;
        private int _count;
        // Создание Энумератора
        public Enumerator GetEnumerator() => new Enumerator(_items, _count);
        public struct Enumerator
        {
            private readonly T[] _items;
            private int _index;

            public Enumerator(T[] items, int count)
            {
                _items = items;
                _index = count;
            }

            public T Current => _items[_index];

            public bool MoveNext()
            {
                _index--;
                return _index >= 0;
            }
        }

        // Создание массива без аргументов
        public SmartStack()
        {
            _items = new T[4];
            _count = 0;
        }

        // Создание массива с переданным размером
        public SmartStack(int size)
        {
            _items = new T[size];
            _count = 0;
        }

        // Создание массива из переданных элементов
        public SmartStack(IEnumerable<T> collection)
        {
            _items = collection.ToArray();
            _count = _items.Length;
        }

        // Проверка заполненности массива
        public bool IsFull => _count == _items.Length;

        // Проверка пустоты массива
        public bool IsEmpty => _count == 0;

        // Добавление элемента с расширением при надобности
        public void Push(T item)
        {
            if (IsFull)
            {
                Array.Resize(ref _items, _items.Length == 0 ? 4 : _items.Length * 2);
            }
            _items[_count] = item;
            _count++;
        }

        // Добавление коллекции с расширением при надобности
        public void PushRange(IEnumerable<T> collection)
        {

            T[] items = collection.ToArray();
            for (int i = 0; i < items.Length; i++)
            {
                if (IsFull)
                {
                    Array.Resize(ref _items, _items.Length == 0 ? 4 : _items.Length * 2);
                }
                _items[_count] = items[i];
                _count++;
            }

        }

        // Указание на элемент с удалением
        public T Pop()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Операция Pop не может быть выполнена: список пуст\n");
            }
            _count--;
            T result = _items[_count];
            _items[_count] = default;
            return result;

        }

        // Указание на элемент без удаления
        public T Peek()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Операция Peek не может быть выполнена: список пуст\n");
            }
            T result = _items[_count - 1];
            return result;
        }

        // Определение наличе элемента
        public bool Contains(T item)
        {
            var comparer = EqualityComparer<T>.Default;
            for (int i = 0; i < _count; i++)
            {
                if (comparer.Equals(_items[i], item))
                {
                    return true;
                }
            }
            return false;
        }

        // Подсчет элементов
        public int Count => _count;

        // Подсчет емкости
        public int Capacity => _items.Length;

        // Индексатор
        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _items.Length)
                {
                    throw new ArgumentOutOfRangeException("Аргумент вне диапазона");
                }
                return _items[_count - 1 - index];
            }
        }
    }
}
