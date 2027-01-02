using System;
using UnityEngine;

namespace library
{
    public class Counter
    {
        public float Value
        {
            get;
            private set;
        }
        public float Max {
            get;
            private set;
        }

        public float Min
        {
            get;
            private set;
        }

        public Counter(float min, float max, float? value = null)
        {
            if (min >= max) throw new ArgumentException("min must be less than max");
            Min = min;
            Max = max;
            Value = value ?? min;
        }
        
        /**
         * <returns>true if value == max</returns>
         */
        public bool Push(float v = 1)
        {
            var startEqual = Mathf.Approximately(Value, Max);
            if (!startEqual)
            {
                Value = Math.Min(Max, Value + v);
            }
            return startEqual || Mathf.Approximately(Value, Max);
        }
        

        public void Reset()
        {
            Value = Min;
        }

        public bool AtMax()
        {
            return Mathf.Approximately(Value, Max);
        }

        public bool AtMin()
        {
            return Mathf.Approximately(Value, Min);
        }

        public float Set(float v)
        {
            if (v > Max)
            {
                Value = Max;
            }
            else if (v < Min)
            {
                Value = Min;
            }
            else
            {
                Value = v;
            }

            return Value;
        }
    }
}