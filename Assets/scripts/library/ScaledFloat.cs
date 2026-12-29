using System;
using System.Globalization;
using UnityEngine;

namespace Scenes.classes
{
    public struct ScaledFloat
    {
        public float Value;
        public float Scale;
        public float DefaultScale;
        public ScaledFloat(float v, float percent = 1f)
        {
            Value = v;
            DefaultScale = 1f;
            Scale = DefaultScale;
        }

        public float ResetScale()
        {
            Scale = DefaultScale;
            return Scale;
        }

        public bool IsUnscaled()
        {
            return Scale == DefaultScale;
        }
            
        public static implicit operator float(ScaledFloat scale) => scale.Value * scale.Scale;

        public override string ToString()
        {
            return $"{Value}*{Scale}";
        }
    }
}