using System;
using System.Diagnostics;
using System.IO;

namespace pdf_to_xml
{
    class Program
    {
        static void Main(string[] args)
        {
            string pdfPath = @"C:\Users...";
            string xmlPath = Path.ChangeExtension(pdfPath, ".xml");

            Console.WriteLine($"Конвертация: {pdfPath} → {xmlPath}");

            // 1. Проверяем, существует ли PDF
            if (!File.Exists(pdfPath))
            {
                Console.WriteLine("❌ Файл PDF не найден!");
                return;
            }

            SautinSoft.PdfFocus f = new SautinSoft.PdfFocus();

            try
            {
                // 2. Открываем PDF 
                Console.WriteLine("Открываю PDF...");
                f.OpenPdf(pdfPath);

                // 3. Конвертируем в XML
                Console.WriteLine("Конвертирую в XML...");
                f.ToXml(xmlPath);

                // 4. Проверяем, создался ли XML
                if (File.Exists(xmlPath))
                {
                    Console.WriteLine($"✅ XML создан: {xmlPath}");
                    Process.Start(new ProcessStartInfo(xmlPath) { UseShellExecute = true });
                }
                else
                {
                    Console.WriteLine("❌ XML не создан!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"🔥 Ошибка: {ex.Message}");
            }
            finally
            {
                f.ClosePdf();
            }

            Console.WriteLine("Готово. Дважды нажмите на любую клавишу...");
            Console.ReadKey();
        }

    }
}