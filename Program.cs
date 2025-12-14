using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace jhjjj_lkdkkg
{
    class Program
    {
        
            static void Main(string[] args)
            {
                
                int[] numbers = new int[5] { 10, 20, 30, 40, 50 };
               

                try
                {
                    
                    int index = int.Parse(Console.ReadLine());

                    // Выводим элемент массива по введенному индексу
                    Console.WriteLine($"Элемент массива по индексу {index}: {numbers[index]}");
                }
                catch (IndexOutOfRangeException)
                {
                    Console.WriteLine("Ошибка: Индекс выходит за границы массива!");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка: Введено недопустимое значение. Пожалуйста, введите целое число.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Произошла ошибка: {ex.Message}");
                }
            }
    }
}
