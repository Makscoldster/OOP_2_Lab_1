namespace Task_1
{
    public delegate void TimerAction();

    internal class Program
    {


        static void Method1()
        {
            Console.WriteLine("Method 1 виконано");
        }

        static void Method2()
        {
            Console.WriteLine("Method 2 виконано");
        }
        static void ShowTime(int time)
        {

            Console.WriteLine($"{time} сек");

        }

        static void Main()
        {
            Console.Write("Введіть затримку для Method1: ");
            int t1 = int.Parse(Console.ReadLine());

            Console.Write("Введіть затримку для Method2: ");
            int t2 = int.Parse(Console.ReadLine());

            Timer timer1 = new Timer(t1, Method1);
            Timer timer2 = new Timer(t2, Method2);

            int time = 0;

            while (true)
            {
                Thread.Sleep(1000);
                ShowTime(++time);

                timer1.Tick();
                timer2.Tick();
            }
        }
    }
}
