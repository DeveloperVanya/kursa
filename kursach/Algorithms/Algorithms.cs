using System;
using System.Collections.Generic;
using System.Linq;
using kursach.Models;

namespace kursach.Algorithms
{
    public static class QuickSort
    {
        public static void Sort<T>(List<T> list, Comparison<T> compare)
        {
            if (list == null || list.Count < 2) return;
            SortRange(list, 0, list.Count - 1, compare);
        }

        private static void SortRange<T>(List<T> list, int lo, int hi, Comparison<T> cmp)
        {
            if (lo >= hi) return;
            int p = Partition(list, lo, hi, cmp);
            SortRange(list, lo, p - 1, cmp);
            SortRange(list, p + 1, hi, cmp);
        }

        private static int Partition<T>(List<T> list, int lo, int hi, Comparison<T> cmp)
        {
            var pivot = list[hi];
            int i = lo - 1;
            for (int j = lo; j < hi; j++)
            {
                if (cmp(list[j], pivot) <= 0)
                {
                    i++;
                    (list[i], list[j]) = (list[j], list[i]);
                }
            }
            (list[i + 1], list[hi]) = (list[hi], list[i + 1]);
            return i + 1;
        }

        public static List<TestTask> ByTopic(List<TestTask> t)
        {
            var c = t.ToList();
            Sort(c, (a, b) => string.Compare(a.TopicId, b.TopicId, StringComparison.Ordinal));
            return c;
        }

        public static List<TestTask> ByDifficulty(List<TestTask> t)
        {
            var c = t.ToList();
            Sort(c, (a, b) => a.DifficultyLevel.CompareTo(b.DifficultyLevel));
            return c;
        }

        public static List<TestTask> ByQuestionLength(List<TestTask> t)
        {
            var c = t.ToList();
            Sort(c, (a, b) => a.QuestionText.Length.CompareTo(b.QuestionText.Length));
            return c;
        }

        public static List<TestTask> ByErrorCount(List<TestTask> t)
        {
            var c = t.ToList();
            Sort(c, (a, b) => b.FormattingErrorCount.CompareTo(a.FormattingErrorCount));
            return c;
        }
    }

    public static class BinarySearch
    {
        public static TestTask? FindById(List<TestTask> sorted, string id)
        {
            if (sorted == null || sorted.Count == 0 || string.IsNullOrEmpty(id)) return null;
            int lo = 0, hi = sorted.Count - 1;
            while (lo <= hi)
            {
                int mid = lo + (hi - lo) / 2;
                int cmp = string.Compare(sorted[mid].Id, id, StringComparison.Ordinal);
                if (cmp == 0) return sorted[mid];
                if (cmp < 0) lo = mid + 1; else hi = mid - 1;
            }
            return null;
        }
    }

    public static class Levenshtein
    {
        public static int Distance(string a, string b)
        {
            if (string.IsNullOrEmpty(a)) return b == null ? 0 : b.Length;
            if (string.IsNullOrEmpty(b)) return a.Length;

            int[,] dp = new int[a.Length + 1, b.Length + 1];
            for (int i = 0; i <= a.Length; i++) dp[i, 0] = i;
            for (int j = 0; j <= b.Length; j++) dp[0, j] = j;

            for (int i = 1; i <= a.Length; i++)
            {
                for (int j = 1; j <= b.Length; j++)
                {
                    int cost = (a[i - 1] == b[j - 1]) ? 0 : 1;
                    dp[i, j] = Math.Min(Math.Min(dp[i - 1, j] + 1, dp[i, j - 1] + 1), dp[i - 1, j - 1] + cost);
                }
            }
            return dp[a.Length, b.Length];
        }

        public static List<TestTask> FuzzySearch(List<TestTask> tasks, string query, int threshold = 5)
        {
            if (tasks == null) return new List<TestTask>();
            if (string.IsNullOrEmpty(query)) return tasks;

            string lowerQuery = query.ToLower();
            return tasks.Where(t => {
                if (t.QuestionText == null) return false;
                var q = t.QuestionText.ToLower();
                if (q.Contains(lowerQuery)) return true;

                for (int i = 0; i <= q.Length - lowerQuery.Length; i++)
                {
                    if (Distance(q.Substring(i, lowerQuery.Length), lowerQuery) <= threshold)
                        return true;
                }
                return false;
            }).ToList();
        }
    }
}