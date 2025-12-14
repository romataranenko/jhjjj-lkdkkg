using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace jhjjj_lkdkkg
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string text = File.ReadAllText("C:\\Users\\StudentMKA\\Documents\\hjvf\\всё нормально.docx");
                Console.WriteLine(text);
            }catch(UnauthorizedAccessException ex)
            {
                Console.WriteLine("Нет прав на окрытья файла");
            }

        }
    }
}
