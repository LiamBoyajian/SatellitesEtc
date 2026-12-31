using System;

namespace library
{
    public struct Counter
    {
        public int Value
        {
            get;
            private set;
        }
        public int Max {
            get;
            private set;
        }

        public int Min
        {
            get;
            private set;
        }

        public Counter(int min, int max, int? value = null)
        {
            if (min >= max) throw new ArgumentException("min must be less than max");
            Min = min;
            Max = max;
            Value = value ?? min;
        }
        
        public bool Push(bool loop = false)
        {
            var startEqual = Value == Max;
            if (startEqual)
            {
                if (loop) Value = Min;
            }
            else
            {
                ++Value;
            }
            return startEqual || Value == Max;
        }

        public bool Pop()
        {
            var startEqual = Value == Min;
            if (!startEqual)
            {
                --Value;
            }
            return startEqual || Value == Min;
        }

        public void Reset()
        {
            Value = Min;
        }

        public bool AtMax()
        {
            return Value == Max;
        }

        public bool AtMin()
        {
            return Value == Min;
        }
        
    }
}