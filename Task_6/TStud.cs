using System;
using System.Collections.Generic;
using System.Text;

namespace Task_6
{
    internal class TStud
    {
        public static int[] SelectionSort(int[] arr)
        {
            if (arr == null) return null;
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (arr[j] < arr[minIndex])
                        minIndex = j;
                }
                if (minIndex != i)
                {
                    int tmp = arr[i];
                    arr[i] = arr[minIndex];
                    arr[minIndex] = tmp;
                }
            }
            return arr;
        }

        public static int[] ShakerSort(int[] arr)
        {
            // Array.Sort(arr);

            if (arr == null) return null;
            int n = arr.Length;
            bool swapped;
            for (int i = 0; i < n - 1; i++)
            {
                swapped = false;
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] < arr[j + 1])
                    {
                        int tmp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = tmp;
                        swapped = true;
                    }
                }
                if (!swapped) break; // массив уже отсортирован
            }
            return arr;
        }

    }
}
