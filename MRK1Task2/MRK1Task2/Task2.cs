using System;
using System.Collections.Generic;
using System.Text;

namespace MRK1Task2
{
    public class Task2
    {

        public static void Run()
        {
            string outputPath = "logPD24.txt";

            File.WriteAllText(outputPath, string.Empty);

            MessagePublisher publisher = new MessagePublisher();
            FileLogger logger = new FileLogger(publisher, outputPath);

            for (int i = 0; i < 4; i++)
            {
                Console.Write($"Введіть повідомлення (№{i + 1}): ");
                string? input = Console.ReadLine();

                if (input != null)
                {
                    publisher.Send(input);
                }
            }
        }
    }

    public class MessagePublisher
    {
        public event Action<string>? MessageSent;

        public void Send(string message)
        {
            MessageSent?.Invoke(message);
        }
    }

    public class FileLogger
    {
        string _filePath;

        public FileLogger(MessagePublisher publisher, string filePath)
        {
            _filePath = filePath;
            publisher.MessageSent += LogToFile;
        }


        private void LogToFile(string message)
        {
            using (StreamWriter sw = new StreamWriter(_filePath, true))
            {
                sw.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");
            }
        }
    }
}
