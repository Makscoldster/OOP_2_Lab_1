using System;
using System.Collections.Generic;
using System.Text;

namespace Task_6
{
    internal class TEtalon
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
            if (arr == null) return null;
            int n = arr.Length;
            int left = 0, right = n - 1;

            while (left < right)
            {
                int newRight = left;
                for (int i = left; i < right; i++)
                {
                    if (arr[i] > arr[i + 1])
                    {
                        int tmp = arr[i];
                        arr[i] = arr[i + 1];
                        arr[i + 1] = tmp;
                        newRight = i;
                    }
                }
                right = newRight;

                int newLeft = right;
                for (int i = right; i > left; i--)
                {
                    if (arr[i - 1] > arr[i])
                    {
                        int tmp = arr[i - 1];
                        arr[i - 1] = arr[i];
                        arr[i] = tmp;
                        newLeft = i;
                    }
                }
                left = newLeft;
            }

            return arr;
        }
    }
}
