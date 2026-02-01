using System.Text;

namespace TextReportGenerator
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.Write("Введіть заголовок звіту: ");
            string title = Console.ReadLine(); 

            if (string.IsNullOrWhiteSpace(title))
            {
                title = "Текстовий звіт";
            }

            Console.WriteLine();
            Console.WriteLine("Введення подій. Щоб завершити — введіть порожній рядок і натисніть Enter.");
            Console.WriteLine();

            StringBuilder eventsBuilder = new StringBuilder();

            int index = 1;

            while (true)
            {
                Console.Write("Подія #" + index + ": ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    break;
                }

                eventsBuilder.Append(index);
                eventsBuilder.Append(". ");
                eventsBuilder.AppendLine(input);

                index++;
            }

            DateTime now = DateTime.Now;

            StringBuilder reportBuilder = new StringBuilder();

            reportBuilder.AppendLine(title);
            reportBuilder.Append("Дата: ");
            reportBuilder.AppendLine(now.ToString("dd.MM.yyyy HH:mm"));
            reportBuilder.AppendLine();

            reportBuilder.AppendLine("Список подій:");

            if (index == 1)
            {
                reportBuilder.AppendLine("- (подій не введено)");
            }
            else
            {
                reportBuilder.Append(eventsBuilder);
            }

            Console.WriteLine();
            Console.WriteLine("ЗГЕНЕРОВАНИЙ ЗВІТ");
            Console.WriteLine(reportBuilder.ToString());
        }
    }
}
