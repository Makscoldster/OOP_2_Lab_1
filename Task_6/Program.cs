using System.Diagnostics;
using System.Text;

namespace Task_6
{
    internal class Program
    {
        static void Main(string[] arg)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("Програма виконує перевірку студенстького і еталоннго методу сортування");
            Console.Write("Введіть розмір масиву: ");
            if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
            {
                Console.WriteLine("Неправильний розмір.");
                return;
            }

            Console.Write("Заповнити вручну (1) чи випадково (2)? Введіть 1 або 2: ");
            string choice1 = Console.ReadLine()?.Trim();

            int[] arr;
            if (choice1 == "1")
            {
                arr = ReadArrayFromUser(n);
            }
            else
            {
                Console.Write("Введіть мінімальне значення для випадкових чисел: ");
                int min = int.TryParse(Console.ReadLine(), out int tmin) ? tmin : 0;
                Console.Write("Введіть максимальне значення для випадкових чисел: ");
                int max = int.TryParse(Console.ReadLine(), out int tmax) ? tmax : 100;
                if (max < min) (min, max) = (max, min);
                arr = FillArrayRandom(n, min, max);
            }

            Console.WriteLine("Масив:");
            PrintArray(arr);


            Console.Write("Запустити SelectionSort (1) чи ShakerSort (2)? Введіть 1 або 2: ");
            string choice2 = Console.ReadLine()?.Trim();

            if (choice2 == "1")
            {
                MeasureAndCompare(TEtalon.SelectionSort, TStud.SelectionSort, arr);
            }
            else
            {
                MeasureAndCompare(TEtalon.ShakerSort, TStud.ShakerSort, arr);
            }

        }

        static int[] ReadArrayFromUser(int n)
        {
            int[] a = new int[n];
            for (int i = 0; i < n; i++)
            {
                while (true)
                {
                    Console.Write($"Елемент [{i + 1}]: ");
                    if (int.TryParse(Console.ReadLine(), out int val))
                    {
                        a[i] = val;
                        break;
                    }
                    Console.WriteLine("Неправильне введення. Введіть ціле число.");
                }
            }
            return a;
        }

        static int[] FillArrayRandom(int n, int minValue = 0, int maxValue = 100)
        {
            var rnd = new Random();
            int[] a = new int[n];
            for (int i = 0; i < n; i++)
                a[i] = rnd.Next(minValue, maxValue + 1);
            return a;
        }

        static void PrintArray(int[] a)
        {
            Console.WriteLine(string.Join(" ", a));
        }

        static void MeasureAndCompare(Func<int[], int[]> etalonSort, Func<int[], int[]> studSort, int[] source, double toleranceMs = 100)
        {
            var arrForEtalon = (int[])source.Clone();
            var arrForStud = (int[])source.Clone();

            var sw = Stopwatch.StartNew();
            var resultEtalon = etalonSort(arrForEtalon);
            sw.Stop();
            double tEtalon = sw.Elapsed.TotalMilliseconds;
            Console.WriteLine($"TEtalon time: {tEtalon} ms");

            sw.Restart();
            var resultStud = studSort(arrForStud);
            sw.Stop();
            double tStud = sw.Elapsed.TotalMilliseconds;
            Console.WriteLine($"TStud time: {tStud} ms");

            bool seqEqual = resultEtalon.SequenceEqual(resultStud);
            bool timeSimilar = Math.Abs(tEtalon - tStud) <= toleranceMs;

            Console.WriteLine($"Результати співпадають (масиви): {seqEqual}");
            Console.WriteLine($"Час сортування подібний (+- {toleranceMs} ms): {timeSimilar}");
            Console.WriteLine($"Загальний результат: {seqEqual && timeSimilar}");
        }

    }
}
