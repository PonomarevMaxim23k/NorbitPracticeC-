using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DepositFunction(1000, 3, 10);
            
            DepositFunction(0, 9, 999);

            DepositFunction(1000, 0, 25);

            Console.ReadKey();
        }

        static void DepositFunction(double initial_deposit, int years, double interest_rate)
        {
            // Обработка вариантов
            if (years == 0 || initial_deposit == 0 || interest_rate == 0)
            {
                Console.WriteLine("Смысловая ошибка: начальный депозит, количество лет, или ставка равны нулю\n");
                return;
            }

            double percent_rate = (1 + interest_rate / 100);// Ставка, перведенная в математический формат
            double current_deposit = initial_deposit; // Депозит на текущий год
            
            
            // Цикл расчета
            for (int year = 1; year <= years; year++)
            {
                current_deposit = Math.Round((current_deposit * percent_rate), 2); // Вычисление и округление депозита для следующего года
                Console.WriteLine($"Год {year}: {current_deposit} руб.");
                
            }
            Console.WriteLine("");


            return;
        }
        

    }
}
