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
                File.AppendAllText("всё нормально.docx","Hello word");
                Console.WriteLine(text);
            }catch(UnauthorizedAccessException ex)
            {
                Console.WriteLine("Нет прав на окрытья файла");
            }

        }
    }
}
