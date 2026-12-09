using System;

namespace ADS.A2
{
    public static class Search
    {
        public static int BinarySearch<T>(this T[] sorted, T target) where T : IComparable<T>
        {
            if (sorted.Length <= 0) return -1;
            int start = 0;
            int end = sorted.Length - 1;
            return BinarySearchRecursion(sorted, target, start, end);
        }
        public static int BinarySearchRecursion<T>(T[] sorted, T target, int start, int end) where T : IComparable<T>
        {
            if(start > end)
            {
                return -1;
            }
            int mid = start + (end - start) / 2;
            if (sorted[mid].CompareTo(target) < 0) return BinarySearchRecursion(sorted, target, mid + 1, end);
            else if (sorted[mid].CompareTo(target) > 0) return BinarySearchRecursion(sorted, target, start, mid - 1);
            return mid;
        }

        // example : sorted = [1, 4, 10, 20, 90, 100]
        // BinarySearch(sorted, 20)
        // 1st pass: start = 0, end = 5, mid = 2, sorted[mid] = 10 < 20
        // 2nd pass: start = 3, end = 5 , mid = 4, sorted[mid] = 90 > 20
        // 3rd pass: strat = 3, end = 3, mid = 3, sorted[mid] = 20 found
    }
}
