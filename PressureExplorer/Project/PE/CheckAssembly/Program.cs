using System;
using System.Collections.Generic;
using System.Text;
using RWeb.Importer;
using System.Reflection;
using System.Windows.Forms;




namespace CheckAssembly
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Ganti "NamaNamespace.MainForm" dengan salah satu type dari assembly WinForms Anda
                Assembly asm = typeof(ImporterDialog).Assembly;
                Type[] types = asm.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                StringBuilder sb = new StringBuilder();

                foreach (Exception le in ex.LoaderExceptions)
                {
                    if (le == null) continue;

                    sb.AppendLine(le.Message);
                    sb.AppendLine("--------------------------------");
                }

                Console.WriteLine(sb.ToString());
            }

            Console.WriteLine("Selesai. Tekan Enter.");
            Console.ReadLine();
        }
    }
}
