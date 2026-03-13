namespace Task_3
{
    internal class Program
    {
        delegate Func<int, double> Row();
        static void Main(string[] args)
        {
            double epsilon = 0.0001;
            double result1 = CalculateSeriesSum(n => 1.0 / Math.Pow(2, n), epsilon);
            double result2 = CalculateSeriesSum(n => 1.0 / Factorial(n), epsilon);
            double result3 = CalculateSeriesSum(n => (n % 2 == 0) ? -1.0 / Math.Pow(2, n) : 1.0 / Math.Pow(2, n), epsilon);

            Console.WriteLine(result1);
            Console.WriteLine(result2);
            Console.WriteLine(result3);
        }
        static double CalculateSeriesSum(Func<int, double> func, double epsilon)
        {
            int n = 0;
            double sum = 0;
            double temp;
            do
            {
                temp = func(n);
                sum += temp;
                n++;

            } while (temp > epsilon);
            return sum;
        }
        public static double Factorial(int n)
        {
            double res = 1;
            for (int i = 2; i <= n; i++)
            {
                res *= i;
            }
            return res;

        }
    }
}
