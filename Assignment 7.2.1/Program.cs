// Implement merge sort on an unsorted array of numbers.
// Take the array input from user.

using System.Security.Cryptography;

namespace MergeSortUnsortedArray
{
    public class Unsorted
    {
        static void Main(string[] args)
        {
            // User input
            Console.Write("Enter the number of array element");
            int size;
            while (!int.TryParse(Console.ReadLine(), out size) || size <= 0)
            {
                Console.Write("Enter a postive integer:");
            }
            // Create array
            int[] arr = new int[size];

            // Get array element from user
            Console.WriteLine($"Element {size} intergers:");
            for (int i = 0; i < size; i++)
            {
                Console.Write($" Element {i + 1}: ");
                while (!int.TryParse(Console.ReadLine(), out arr[i]))
                {
                    Console.Write($"Enter a valid interger for element {i + 1}:");
                }
            }
            Console.WriteLine("Original array:");
            PrintArray(arr);

            MergeSort(arr, 0, arr.Length - 1);

            Console.WriteLine("Sorted array:");
            PrintArray(arr);           
        }
        static void MergeSort(int[] arr, int left, int right)
        {
            if (left < right)
            {
                int mid = left + (right - left) / 2;

                // Recusive sort first and secound half
                MergeSort(arr, left, mid);
                MergeSort(arr, mid + 1, right);

                Merge(arr, left, mid, right);
            }
        }
        static void Merge(int[] arr, int left, int mid, int right)
        {
            int array1 = mid - left + 1;
            int array2 = right - mid;

            int[] leftArray = new int[array1];
            int[] rightArray = new int[array2];

            for (int i = 0; i < array1; i++)
                leftArray[i] = arr[left + i];
            for (int j = 0; j < array2; j++)
                rightArray[j] = arr[mid + 1  + j];

            // Merge Temp array
            int iLeft = 0, iRight = 0;
            int k = left;

            while (iLeft < array1 && iRight < array2)
            {
                if (leftArray[iLeft] <= rightArray[iRight])
                {
                    arr[k] = leftArray[iLeft];
                    iLeft++;
                }
                else
                {
                    arr[k] = rightArray[iRight];
                    iRight++;
                }
                k++;
            }
            while (iLeft < array1)
            {
                arr[k] = leftArray[iLeft];
                iLeft++;
                k++;
            }
            while (iRight < array2)
            {
                arr[k] = rightArray[iRight];
                iRight++;
                k++;
            }
        }
        static void PrintArray(int[] arr)
        {
            Console.Write("[");
            for (int i = 0; i < arr.Length;i++)
            {
                Console.Write(arr[i]);
                if (i < arr.Length - 1)
                    Console.Write(",");
            }
            Console.WriteLine("]");
        }
            
    }
}
