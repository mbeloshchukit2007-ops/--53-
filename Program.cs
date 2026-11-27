using System;
using System.IO;
using System.Text;

namespace FileIODemo
{
    internal class Program
    {
        // Формат: 8 цифр із доповненням нулями зліва
        private const string NumFormat = "D8";
        private const int DigitWidth = 8;

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            string filePath = "numbers.txt";

            // ── Крок 1. Створення файла та запис першого числа ─────────
            Console.WriteLine("── Крок 1. Створення файла та запис числа ──");

            int value1 = 15;

            using (StreamWriter sw = new StreamWriter(filePath))
            {
                sw.WriteLine(value1.ToString(NumFormat));
            }
            Console.WriteLine($"  Записано: {value1} → {value1.ToString(NumFormat)}");

            // ── Крок 2. Зчитування числа з файла та перетворення в int ──
            Console.WriteLine("\n── Крок 2. Зчитування та розбір числа ──");

            using (StreamReader sr = new StreamReader(filePath))
            {
                string? rawLine = sr.ReadLine();
                if (rawLine is not null)
                {
                    int parsed = int.Parse(rawLine);
                    Console.WriteLine($"  Рядок із файла:  \"{rawLine}\"");
                    Console.WriteLine($"  Ціле число (int): {parsed}");
                }
            }

            // ── Крок 3. Дописування двох нових чисел у кінець файла ────
            Console.WriteLine("\n── Крок 3. Дописування двох чисел ──");

            int value2 = 308;
            int value3 = 7049;

            using (StreamWriter sw = new StreamWriter(filePath, append: true))
            {
                sw.WriteLine(value2.ToString(NumFormat));
                sw.WriteLine(value3.ToString(NumFormat));
            }
            Console.WriteLine($"  Дописано: {value2} → {value2.ToString(NumFormat)}");
            Console.WriteLine($"  Дописано: {value3} → {value3.ToString(NumFormat)}");

            // ── Крок 4. Порядкове читання всіх рядків ──────────────────
            Console.WriteLine("\n── Крок 4. Поточний вміст файла ──");
            ReadAndPrintFile(filePath);

            // ── Крок 5. Заміна другого рядка через FileStream.Position ──
            Console.WriteLine("\n── Крок 5. Заміна 2-го рядка без перезапису ──");

            int replacement = 9123;
            int targetIndex = 1;  // рядок з індексом 1 = другий рядок
            int bytesPerLine = DigitWidth + Environment.NewLine.Length;

            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Write))
            using (StreamWriter sw = new StreamWriter(fs))
            {
                fs.Position = targetIndex * bytesPerLine;
                sw.Write(replacement.ToString(NumFormat));
            }
            Console.WriteLine($"  Рядок №{targetIndex + 1} замінено: {value2} → {replacement} ({replacement.ToString(NumFormat)})");

            // Повторне читання після заміни
            Console.WriteLine("\n── Оновлений вміст файла ──");
            ReadAndPrintFile(filePath);
        }

        /// <summary>
        /// Зчитує файл через StreamReader рядок за рядком і друкує з нумерацією.
        /// </summary>
        private static void ReadAndPrintFile(string path)
        {
            using (StreamReader sr = new StreamReader(path))
            {
                int lineNo = 1;
                string? line;
                while ((line = sr.ReadLine()) is not null)
                {
                    Console.WriteLine($"  {lineNo}: {line}");
                    lineNo++;
                }
            }
        }
    }
}
