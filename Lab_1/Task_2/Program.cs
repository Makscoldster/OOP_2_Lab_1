namespace Task_2
{
    internal class Program
    {
        static bool IsMultiple(int x, int k)
        {
            return x % k == 0;
        }

        static int[] Myfilter(int[] arr, Predicate<int> filter)
        {
            int count = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (filter(arr[i]))
                    count++;
            }

            int[] result = new int[count];

            int index = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                if (filter(arr[i]))
                {
                    result[index++] = arr[i];
                }
            }
            return result;

        }

        static void Main(string[] args)
        {
            int[] numbers = { 1, 2, 3, 4, 5, 6, 9, 12, 15, 27, 34, 41, 55 };

            Console.WriteLine("Введіть число k");
            int k = int.Parse(Console.ReadLine());


            var filter = new Predicate<int> (x => IsMultiple(x, k));
            //Linq
            int[] result1 = numbers.Where(x => filter(x)).ToArray();
            //Myfilter
            int[] result2 = Myfilter(numbers, filter);

            Console.WriteLine(String.Join(" ", result1));
            Console.WriteLine(String.Join(" ", result2));
        }
    }
}
