using System;
using System.Collections;
using System.Collections.Generic;
using PredefineEnums;
using UnityEditor.Rendering;
#if UNITY_EDITOR
using UnityEngine;
#else
using System.Text.Json;
#endif

namespace Tool
{
    public static class Sort
    {
        public static void BubbleSort<T>(IList<T> datas) where T : IComparable<T>
        {
            for (int i = 0; i < datas.Count - 1; i++)
            {
                bool isSwaped = false;
                for (int j = 0; j < datas.Count - 1 - i; j++)
                {
                    if (datas[j].Compare(datas[j + 1]) is CompareType.Bigger)
                    {
                        (datas[j], datas[j + 1]) = (datas[j + 1], datas[j]);
                        isSwaped = true;
                    }
                }
                if (!isSwaped) break;
            }
        }

        public static void SelectionSort<T>(IList<T> datas) where T : IComparable<T>
        {
            for (int i = 0; i < datas.Count - 1; i++)
            {
                int minIndex = i;
                for (int j = i; j < datas.Count - 1 - i; j++)
                {
                    if (datas[j].Compare(datas[minIndex]) is CompareType.Smaller)
                    {
                        minIndex = j;
                    }
                }
                if (minIndex != i)
                {
                    (datas[i], datas[minIndex]) = (datas[minIndex], datas[i]);
                }
            }
        }

        public static void InsertionSort<T>(IList<T> datas) where T : IComparable<T>
        {
            
        }

        public static void MergeSort<T>(IList<T> datas) where T : IComparable<T>
        {
            T[] buffer = new T[datas.Count];
            RecursiveMergeSort(0, datas.Count);
            void RecursiveMergeSort(int start, int end)
            {
                if (end - start <= 1) return;
                int middle = ((end - start) / 2) + start;
                RecursiveMergeSort(start, middle);
                RecursiveMergeSort(middle, end);
                Merge(start, middle, end);
            }

            void Merge(int startIndex, int middleIndex, int endIndex)
            {
                while (false)
                {
                    
                }
            }
        }

        public static void QuickSort<T>(IList<T> datas) where T : IComparable
        {
            
        }

        public static void HeapSort<T>(IList<T> datas) where T : IComparable
        {
            
        }

        public static void ShellSort<T>(IList<T> datas) where T : IComparable
        {
            
        }
    }

    public static class Calculate
    {
        /// <summary>
        /// 用于比较两个数值是否相等  允许两者有一定误差
        /// </summary>
        /// <param name="thisValue">数值1</param>
        /// <param name="thatValue">数值2</param>
        /// <param name="deviation">允许的误差</param>
        /// <returns>是否相等  数值误差小于允许误差即视为相等</returns>
        public static bool IsCanEquals(float thisValue, float thatValue, float deviation)
        {
            return Mathf.Abs(thisValue - thatValue) < deviation;
        }

        public static CompareType Compare<T>(this T self, T other) where T : IComparable<T>
        {
            return self.CompareTo(other) switch
            {
                -1 => CompareType.Smaller,
                0 => CompareType.Equal,
                1 => CompareType.Bigger,
                _ => CompareType.None,
            };
        }
    }

    public class Help
    {
        /// <summary>
        /// 二分查找  得到对应元素
        /// </summary>
        /// <param name="datas">数据集合</param>
        /// <param name="target">目标值</param>
        /// <typeparam name="T">可被比较的类型</typeparam>
        /// <returns>结果：有则返回对应值 无则返回默认值</returns>
        public static T BinarySearch4Item<T>(IList<T> datas, T target) where T : IComparable<T>
        {
            int start = 0;
            int middle = datas.Count / 2;
            int end = datas.Count;
            while (start <= end)
            {
                if (datas[middle].Compare(target) is CompareType.Equal)
                {
                    return datas[middle];
                }
                else if (datas[middle].Compare(target) is CompareType.Smaller)
                {
                    start = middle;
                }
                else if (datas[middle].Compare(target) is CompareType.Bigger)
                {
                    end = middle;
                }
                middle = ((end - start) / 2) + start;
            }
            return default;
        }

        /// <summary>
        /// 二分查找  得到对应元素的索引
        /// </summary>
        /// <param name="datas">数据集合</param>
        /// <param name="target">目标值</param>
        /// <typeparam name="T">可被比较的类型</typeparam>
        /// <returns>结果：有则返回对应元素的索引 无则返回-1</returns>
        public static int BinarySearch4Index<T>(IList<T> datas, T target) where T : IComparable<T>
        {
            int start = 0;
            int middle = datas.Count / 2;
            int end = datas.Count;
            while (start <= end)
            {
                if (datas[middle].Compare(target) is CompareType.Equal)
                {
                    return middle;
                }
                else if (datas[middle].Compare(target) is CompareType.Smaller)
                {
                    start = middle;
                }
                else if (datas[middle].Compare(target) is CompareType.Bigger)
                {
                    end = middle;
                }
                middle = ((end - start) / 2) + start;
            }
            return -1;
        }
        [Serializable]
        public class DirtyFlagger<T> where T : IEquatable<T>
        {
            private T lastValue;
            [SerializeField] private T nowValue;
            public bool IsDirty => nowValue?.Equals(lastValue) ?? false;
            public T NowValue => nowValue;
            public void SetValue(T value) => nowValue = value;
            public void KnowIt() => lastValue = nowValue;
        }
    }

    public class Paths
    {
#if UNITY_EDITOR
        /// <summary>
        /// 得到当前Unity项目在本机的绝对路径
        /// </summary>
        /// <returns></returns>
        public static string GetAbsoluteProjectPath()
        {
            string projectPath = Application.dataPath;
            return null;
        }
#endif
    }

    public static class Test
    {
        public static string JsonSerialize(object obj)
        {
            string json = null;
#if UNITY_EDITOR
            JsonUtility.ToJson(obj, true);
#else
            json = JsonSerializer.Serialize(obj, new JsonSerializerOptions
            {
                WriteIndented = true,
                IncludeFields = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            });
#endif
            return json;
        }
    }


    public class DoTweenCurve
    {
        public float totalRoad;
        public float speed;
        public float passedRoad;

        public float SimplePass(float speed, float time)
        {
            float increase = speed * time;
            passedRoad += increase;
            return increase;
        }

        public float AcceleratePass(float originSpeed, float multiples, float time)
        {
            float accelerate = Mathf.Pow(originSpeed, multiples);
            float increase = accelerate * time;
            passedRoad += increase;
            return increase;
        }
    }
}

