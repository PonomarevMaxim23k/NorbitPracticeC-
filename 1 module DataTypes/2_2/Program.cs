using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RectDrawer(5);

            RectDrawer(9);

            RectDrawer(15);

            Console.ReadKey();
        }
        /// <summary>
        /// Задача написана без использования срезов, т.к. была написана на C# 7.3
        /// </summary>
        static public void RectDrawer(int length)
        {
            
            int big_middle = length / 2 + length % 2; // половина длины с округлением в большую сторону
            // Цикл построения ромба
            for (int i = 1; i <= length; i++)
            {

                var String = new StringBuilder(""); // Общая строка, в дальнейшем выводится

                var newstring = new StringBuilder(""); // Временная строка, содержит в себе нужное количество знаков ромба


                String.Append(new string(' ', Math.Abs(i - big_middle)));
                
                newstring.Append(new string(' ', length - Math.Abs(i - big_middle)*2));

                newstring[0] = 'X';
                newstring[newstring.Length - 1] = 'X';
                
                String.Append(newstring); //Сложение строк
                
                Console.WriteLine(String); // Вывод строки для текущего значения i
            }
            Console.WriteLine();
        }
    }
}
