using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvC_01
{
    internal class Range<T>
    { T Min { get; set; }
      T Max { get; set; }
        public Range(T min, T max)
        {
            Min = min;
            Max = max;
        }
        public bool IsInRange(T value)
        {
            return Comparer<T>.Default.Compare(value, Min) >= 0 && Comparer<T>.Default.Compare(value, Max) <= 0;
        }
        public override string ToString()
        {
            return $"Range: [{Min}, {Max}]";
        }
    }
}
