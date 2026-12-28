using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tirt.UIToolkit.Mvvm
{
    /// <summary>
    /// Type-safe option list for ViewModels driving a spinner or dropdown. Maps domain values (enums, presets,
    /// numeric steps) to display labels and list indices without assuming index equals enum value.
    /// </summary>
    public sealed class OptionList<T>
    {
        public readonly struct Entry
        {
            public readonly T Value;
            public readonly string Label;

            public Entry(T value, string label)
            {
                Value = value;
                Label = label ?? string.Empty;
            }
        }

        private readonly Entry[] entries;
        private readonly string[] labels;
        private readonly Func<T, T, double> distanceMetric;

        public int Count => entries.Length;
        public IReadOnlyList<string> Labels => labels;
        public IReadOnlyList<Entry> Entries => entries;

        public OptionList(IReadOnlyList<Entry> items, Func<T, T, double> distanceMetric = null)
        {
            this.distanceMetric = distanceMetric;
            if (items == null || items.Count == 0)
            {
                entries = Array.Empty<Entry>();
                labels = Array.Empty<string>();
                return;
            }

            entries = new Entry[items.Count];
            labels = new string[items.Count];
            for (int i = 0; i < items.Count; i++)
            {
                entries[i] = items[i];
                labels[i] = items[i].Label;
            }
        }

        public static OptionList<T> FromValues(
            IReadOnlyList<T> values,
            Func<T, string> labelSelector,
            Func<T, T, double> distanceMetric = null
        )
        {
            if (values == null || values.Count == 0)
                return new OptionList<T>(Array.Empty<Entry>(), distanceMetric);

            var items = new Entry[values.Count];
            for (int i = 0; i < values.Count; i++)
            {
                T value = values[i];
                string label = labelSelector != null ? labelSelector(value) : value?.ToString() ?? string.Empty;
                items[i] = new Entry(value, label);
            }

            return new OptionList<T>(items, distanceMetric);
        }

        public bool TryGetValue(int index, out T value)
        {
            if (index >= 0 && index < entries.Length)
            {
                value = entries[index].Value;
                return true;
            }

            value = default;
            return false;
        }

        public int IndexOf(T target, bool allowNearest = false)
        {
            for (int i = 0; i < entries.Length; i++)
            {
                if (EqualityComparer<T>.Default.Equals(entries[i].Value, target))
                    return i;
            }

            if (!allowNearest || distanceMetric == null || entries.Length == 0)
                return -1;

            int closestIndex = 0;
            double closestDiff = Math.Abs(distanceMetric(target, entries[0].Value));
            for (int i = 1; i < entries.Length; i++)
            {
                double diff = Math.Abs(distanceMetric(target, entries[i].Value));
                if (diff < closestDiff)
                {
                    closestDiff = diff;
                    closestIndex = i;
                }
            }

            return closestIndex;
        }
    }

    /// <summary>Factory helpers for common strongly-typed numeric <see cref="OptionList{T}"/> ranges.</summary>
    public static class OptionList
    {
        public static OptionList<int> NumericRange(int min, int max, int step, string format = "{0}")
        {
            int low = Mathf.Min(min, max);
            int high = Mathf.Max(min, max);
            int safeStep = Mathf.Max(1, step);

            var items = new List<OptionList<int>.Entry>();
            for (int v = low; v <= high; v += safeStep)
                items.Add(new OptionList<int>.Entry(v, FormatSafe(format, v)));

            return new OptionList<int>(items, static (a, b) => (double)a - b);
        }

        public static OptionList<float> NumericRange(float min, float max, float step, string format = "{0:0%}")
        {
            float low = Mathf.Min(min, max);
            float high = Mathf.Max(min, max);
            float safeStep = Mathf.Max(0.0001f, step);

            var items = new List<OptionList<float>.Entry>();
            int steps = Mathf.FloorToInt((high - low) / safeStep + 0.0001f);
            for (int i = 0; i <= steps; i++)
            {
                float v = Mathf.Min(high, low + i * safeStep);
                items.Add(new OptionList<float>.Entry(v, FormatSafe(format, v)));
            }

            return new OptionList<float>(items, static (a, b) => (double)a - b);
        }

        private static string FormatSafe<TVal>(string format, TVal value)
        {
            if (string.IsNullOrEmpty(format))
                return value?.ToString() ?? string.Empty;

            try
            {
                return string.Format(format, value);
            }
            catch (FormatException)
            {
                Debug.LogError($"{nameof(OptionList)} expected a valid format string; actual: '{format}'.");
                return value?.ToString() ?? string.Empty;
            }
        }
    }
}
