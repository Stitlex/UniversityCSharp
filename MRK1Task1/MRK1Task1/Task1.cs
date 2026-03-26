using System;
using System.Collections.Generic;
using System.Text;

namespace MRK1Task1
{
    public class Task1
    {
        public delegate string TextOperation(string text);

        public static void Run()
        {
            string inputPath = "textPD24.txt";
            string outputPath = "resultPD24.txt";


            File.WriteAllText(outputPath, string.Empty);

            ProcessFile(inputPath, outputPath, t => $"UPPERCASE:\n{t.ToUpper()}\n");
            ProcessFile(inputPath, outputPath, t => $"Кількість символів: {t.Length}\n");
            ProcessFile(inputPath, outputPath, t => $"Кількість слів: {t.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length}");
        }

        public static void ProcessFile(string input, string output, TextOperation operation)
        {
            string content;
            using (StreamReader sr = new StreamReader(input))
            {
                content = sr.ReadToEnd();
            }

            string result = operation(content);

            using (StreamWriter sw = new StreamWriter(output, true))
            {
                sw.WriteLine(result);
            }
        }
    }
}
