namespace Task_4
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Func<double, double>[] op =
            {
                x=> Math.Sqrt(Math.Abs(x)),
                x => x*x*x,
                x => x+3.69,
            };
            Console.WriteLine($"Вводьте рядки посл?довно один за одним.\r\n" +
                $"Поки вони матимуть вигляд 0 x чи 1 x чи 2 x\r\n" +
                $"(тобто, цифра в?д 0 до 2, а п?сля неї запис конкретного д?йсного числа),\r\n" +
                $"програма обчислюватиме одну з трьох функц?й\r\n" +
                $"        0 -- sqrt(abs(x))\r\n" +
                $"        1 -- x^3 (?накше кажучи, x*x*x)\r\n" +
                $"        2 -- x + 3,69\r\n" +
                $"(зг?дно цифри на початку) ? виводитиме результат.\r\n" +
                $"\r\n" +
                $"Якщо вх?дний рядок не задовольнятиме цей формат, програма завершить роботу.\r\n");


            while (true)
            {
                try
                {
                    Console.Write("> ");

                    string input = Console.ReadLine();
                    string[] parts = input.Split(' ');
                    int index = int.Parse(parts[0]);
                    double number = double.Parse(parts[1]);

                    double res = op[index].Invoke(number);
                    Console.WriteLine(res);
                }

                catch (Exception ex)
                {

                    Console.WriteLine(ex);

                    Console.WriteLine("Діточок, як на небі зірочок" +
                        "\nНатисріть для завершення програми");
                    Console.ReadKey();
                    break;
                }
            }

        }
    }
}
