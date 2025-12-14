using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace jhjjj_lkdkkg
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                int age = -5;
                if( age<0)
                {
                    throw new AccessViolationException ("Возрост неможет быть отрецательным");
                }
                //код который может вызвать ошибку
            } catch (DivideByZeroException ex)
            {
                //обработка исключений
                Console.WriteLine(ex.Source);
            } catch    
            {
                Console.WriteLine("неизвестная ошибка");
            } finally
            {
                Console.WriteLine("операция выполнена");
            }
        }
    }
}
