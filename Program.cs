using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.CodeDom;

namespace jhjjj_lkdkkg
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                streamWriter = new StreamWriter(
                    "всё нормально.docx",
                        append: false,
                        encoding: Encoding.UTF8

                streamWriter.WriteLine("Hello!");
                streamWriter.WriteLine("C#");
                Console.WriteLine(" Данные успешно записаны");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (IOException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Неизвестная ошибка");
            }

            finally
            {
                if(streamWriter != null)
            {
                    streamWriter.Close();
                }
            }

            }
        }
    }
