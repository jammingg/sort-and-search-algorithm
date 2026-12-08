using System;

namespace ADS.A2
{
    public static class Sorts
    {
        public static void Swap<T>(T[] items, int i, int j)
        {
            T temp = items[i];
            items[i] = items[j];
            items[j] = temp;
        }

        public static void BubbleSort<T>(this T[] items) where T : IComparable<T>
        {
            for (int end = items.Length - 1; end > 0; end--)
            {
                bool swapped = false;
                for (int i = 0; i < end; i++)
                {
                    if (items[i].CompareTo(items[i + 1]) > 0)
                    {
                        Swap(items, i, i + 1);
                        swapped = true;
                    }
                }

                if (!swapped)
                {
                    return;
                }
            }
        }

        public static void InsertionSort<T>(this T[] items) where T : IComparable<T>
        {
            for (int i = 1; i < items.Length; i++)
            {
                T current = items[i];
                int j = i - 1;
                while (j >= 0 && items[j].CompareTo(current) > 0)
                {
                    items[j+1] = items[j--];
                }
                items[j + 1] = current;
            }
        }

        public static void MergeSort<T>(this T[] items) where T : IComparable<T>
        {
            if (items.Length <= 1) return;
            int mid = items.Length / 2;
            T[] left = new T[mid];
            T[] right = new T[items.Length - mid];
            for(int i = 0; i< left.Length; i++)
            {
                left[i] = items[i];
            }
            for (int i = 0; i < right.Length; i++)
            {
                right[i] = items[mid + i];
            }
            MergeSort(left);
            MergeSort(right);
            Merge(items, left, right);

        }

        public static void Merge<T>(T[] items, T[] left, T[] right) where T : IComparable<T>
        {
            int i = 0;
            int j = 0;
            int k = 0;

            while(i < left.Length && j < right.Length)
            {
                if (left[i].CompareTo(right[j]) <= 0)
                {
                    items[k++] = left[i++];

                }
                else
                {
                    items[k++] = right[j++];
                }
            }
            while (j < right.Length)
            {
                items[k++] = right[j++];
            }
            while (i < left.Length)
            {
                items[k++] = left[i++];
            }
        }

        public static void QuickSort<T>(this T[] items) where T : IComparable<T>
        {

            QuickSortRecursion(items, 0, items.Length - 1);
        }

        public static void QuickSortRecursion<T>(T[] items, int start, int end)  where T : IComparable<T>
        {
            if (start >= end) return;

            int privotIndex = start;
            int index = findPivotWithMedium(items, start, end);
            T privot = items[index];
            Swap(items, end, index);

            for (int i = start; i < end; i++)
            {
                if (items[i].CompareTo(privot) < 0)
                {
                    Swap(items, privotIndex, i);
                    privotIndex++;
                }
            }
            Swap(items, privotIndex, end);
   
            QuickSortRecursion(items, start, privotIndex - 1);
            QuickSortRecursion(items, privotIndex + 1, end);
        }
        

        public static int findPivotWithMedium<T>(T[] items, int start, int end) where T : IComparable<T>
        {
            int mid = start + (end - start) / 2;

            T a = items[start];
            T b = items[end];
            T c = items[mid];

            if (a.CompareTo(b) <= 0)
            {
                if (c.CompareTo(a) <= 0) return start;
                if (b.CompareTo(c) <= 0) return end;
            }
            else
            {
                if (c.CompareTo(b) <= 0) return end;
                if (a.CompareTo(c) <= 0) return start;
            }

            return mid;
        }
    }
}
