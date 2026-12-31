using System;
using System.Globalization;

namespace Drv.Control.CustomType
{
    /// <summary>
    ///		Encapsulates a late bound number
    /// </summary>
    public readonly struct sNumber :
        IComparable,
        IComparable<sNumber>,
        IComparable<ulong>,
        IComparable<long>,
        IComparable<uint>,
        IComparable<int>,
        IComparable<ushort>,
        IComparable<short>,
        IComparable<byte>,
        IComparable<sbyte>,
        IComparable<decimal>,
        IComparable<double>,
        IComparable<float>,
        IConvertible,
        IFormattable,
        IEquatable<sNumber>,
        IEquatable<ulong>,
        IEquatable<long>,
        IEquatable<uint>,
        IEquatable<int>,
        IEquatable<ushort>,
        IEquatable<short>,
        IEquatable<byte>,
        IEquatable<sbyte>,
        IEquatable<decimal>,
        IEquatable<double>,
        IEquatable<float>
    {
        /// <summary>
        ///		Contains the numeric value
        /// </summary>
        public IConvertible Number
        {
            get { return mValue; }
        }

        private readonly IConvertible mValue;

        internal sNumber(IConvertible fullNumber)
        {
            if (fullNumber is sNumber nr)
            {
                fullNumber = nr.mValue;
            }
            mValue = fullNumber;
        }

        /// <summary>
        ///		Creates an new Integral number
        /// </summary>
        /// <param name="fullNumber"></param>
        public sNumber(long fullNumber)
        {
            mValue = fullNumber;
        }

        /// <summary>
        ///		Creates an new Integral number
        /// </summary>
        /// <param name="fullNumber"></param>
        public sNumber(ulong fullNumber)
        {
            mValue = fullNumber;
        }

        /// <summary>
        ///		Creates an new Integral number
        /// </summary>
        /// <param name="fullNumber"></param>
        public sNumber(int fullNumber)
        {
            mValue = fullNumber;
        }

        /// <summary>
        ///		Creates an new Integral number
        /// </summary>
        /// <param name="fullNumber"></param>
        public sNumber(uint fullNumber)
        {
            mValue = fullNumber;
        }

        /// <summary>
        ///		Creates an new Integral number
        /// </summary>
        /// <param name="fullNumber"></param>
        public sNumber(byte fullNumber)
        {
            mValue = fullNumber;
        }

        /// <summary>
        ///		Creates an new Integral number
        /// </summary>
        /// <param name="fullNumber"></param>
        public sNumber(sbyte fullNumber)
        {
            mValue = fullNumber;
        }

        /// <summary>
        ///		Creates an new Integral number
        /// </summary>
        /// <param name="fullNumber"></param>
        public sNumber(short fullNumber)
        {
            mValue = fullNumber;
        }

        /// <summary>
        ///		Creates an new Integral number
        /// </summary>
        /// <param name="fullNumber"></param>
        public sNumber(ushort fullNumber)
        {
            mValue = fullNumber;
        }

        /// <summary>
        ///		Creates an new floating number
        /// </summary>
        /// <param name="fullNumber"></param>
        public sNumber(float fullNumber)
        {
            mValue = fullNumber;
        }

        /// <summary>
        ///		Creates an new floating number
        /// </summary>
        /// <param name="fullNumber"></param>
        public sNumber(double fullNumber)
        {
            mValue = fullNumber;
        }

        /// <summary>
        ///		Creates an new floating number
        /// </summary>
        /// <param name="fullNumber"></param>
        public sNumber(decimal fullNumber)
        {
            mValue = fullNumber;
        }

        public sNumber(string fullNumber, Type pType)
        {
            if (pType.Equals(typeof(ulong)))
            {
                ulong.TryParse(fullNumber, out ulong r);
                mValue = r;
            }
            else if (pType.Equals(typeof(long)))
            {
                long.TryParse(fullNumber, out long r);
                mValue = r;
            }
            else if (pType.Equals(typeof(uint)))
            {
                uint.TryParse(fullNumber, out uint r);
                mValue = r;
            }
            else if (pType.Equals(typeof(int)))
            {
                int.TryParse(fullNumber, out int r);
                mValue = r;
            }
            else if (pType.Equals(typeof(ushort)))
            {
                ushort.TryParse(fullNumber, out ushort r);
                mValue = r;
            }
            else if (pType.Equals(typeof(short)))
            {
                short.TryParse(fullNumber, out short r);
                mValue = r;
            }
            else if (pType.Equals(typeof(byte)))
            {
                byte.TryParse(fullNumber, out byte r);
                mValue = r;
            }
            else if (pType.Equals(typeof(sbyte)))
            {
                sbyte.TryParse(fullNumber, out sbyte r);
                mValue = r;
            }
            else if (pType.Equals(typeof(decimal)))
            {
                decimal.TryParse(fullNumber, out decimal r);
                mValue = r;
            }
            else if (pType.Equals(typeof(double)))
            {
                double.TryParse(fullNumber, out double r);
                mValue = r;
            }
            else if (pType.Equals(typeof(float)))
            {
                float.TryParse(fullNumber, out float r);
                mValue = r;
            }
            else
            {
                mValue = 0;
            }

        }
        /// <summary>
        ///		checks if the object is ether an instance of <see cref="sNumber"/> or an .net build in floating point number
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        public static bool IsFloatingPointNumber(object number)
        {
            if (number is sNumber nr)
            {
                number = nr.mValue;
            }
            return number is decimal ||
                   number is double ||
                   number is float;
        }

        /// <summary>
        ///		checks if the <see cref="sNumber"/> represents an floating point number
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        public static bool IsFloatingPointNumber(sNumber number)
        {
            return IsFloatingPointNumber(number.mValue);
        }

        /// <summary>
        ///		checks if the object is ether an instance of <see cref="sNumber"/> or an .net build in integral number
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        public static bool IsIntegralNumber(object number)
        {
            if (number is sNumber nr)
            {
                number = nr.mValue;
            }

            return number is ulong ||
                   number is long ||
                   number is uint ||
                   number is int ||
                   number is ushort ||
                   number is short ||
                   number is byte ||
                   number is sbyte;
        }

        /// <summary>
        ///		checks if the <see cref="sNumber"/> represents an integral number
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        public static bool IsIntegralNumber(sNumber number)
        {
            return IsIntegralNumber(number.mValue);
        }

        public static bool IsUnsignedNumber(object number)
        {
            if (number is sNumber nr)
            {
                number = nr.mValue;
            }

            return number is ulong ||
                   number is uint ||
                   number is ushort ||
                   number is byte;
        }

        public static bool IsUnsignedNumber(sNumber number)
        {
            return IsUnsignedNumber(number.mValue);
        }

        /// <summary>
        ///		Contains the list of all .net Integral Types
        /// </summary>
        public static readonly Type[] CsFrameworkIntegralTypes = new[]
        {
            typeof(ulong    ),
            typeof(long     ),
            typeof(uint     ),
            typeof(int      ),
            typeof(ushort   ),
            typeof(short        ),
            typeof(byte     ),
            typeof(sbyte        )
        };

        /// <summary>
        ///		Contains the list of all .net Floating Point numbers and the Decimal type
        /// </summary>
        public static readonly Type[] CsFrameworkFloatingPointNumberTypes = new[]
        {
            typeof(decimal  ),
            typeof(double   ),
            typeof(float    )
        };

        /// <summary>
        ///		Should return the type of any number operations order of return value as some types take prevalence over others
        /// </summary>
        /// <param name="numberLeft"></param>
        /// <param name="numberRight"></param>
        /// <returns></returns>
        private static Type GetOperationTargetType(sNumber numberLeft, sNumber numberRight)
        {
            //if any value is a floating point number the result must always be a floating point number
            if (numberLeft.mValue is decimal || numberRight.mValue is decimal)
            {
                return typeof(decimal);
            }
            if (numberLeft.mValue is double || numberRight.mValue is double)
            {
                return typeof(double);
            }
            if (numberLeft.mValue is float || numberRight.mValue is float)
            {
                return typeof(float);
            }

            //if non of the types are floating point numbers check in order of most to least precision
            if (numberLeft.mValue is ulong || numberRight.mValue is ulong)
            {
                return typeof(ulong);
            }
            if (numberLeft.mValue is long || numberRight.mValue is long)
            {
                return typeof(long);
            }
            if (numberLeft.mValue is uint || numberRight.mValue is uint)
            {
                return typeof(uint);
            }
            if (numberLeft.mValue is int || numberRight.mValue is int)
            {
                return typeof(int);
            }
            if (numberLeft.mValue is ushort || numberRight.mValue is ushort)
            {
                return typeof(ushort);
            }
            if (numberLeft.mValue is short || numberRight.mValue is short)
            {
                return typeof(short);
            }
            if (numberLeft.mValue is byte || numberRight.mValue is byte)
            {
                return typeof(byte);
            }
            if (numberLeft.mValue is sbyte || numberRight.mValue is sbyte)
            {
                return typeof(sbyte);
            }
            throw new InvalidOperationException("Cannot determinate the numbers type");
        }


        /// <summary>
        ///		Zero Int
        /// </summary>
        public static readonly sNumber Zero = new sNumber(0);

        /// <summary>
        ///		Minus one int
        /// </summary>
        public static readonly sNumber MinusOne = new sNumber(-1);

        /// <summary>
        ///		Represents a value that is NaN (Not a number)
        /// </summary>
        public static readonly sNumber NaN = new sNumber(double.NaN);

        #region Number Operations

        /// <summary>
        ///		Returns if this number represents not a number
        /// </summary>
        /// <returns></returns>
        public bool IsNaN()
        {
            return double.IsNaN(ToDouble(null));
        }

        /// <summary>
        ///		Returns the bigger of ether this value or the other value
        /// </summary>
        /// <returns></returns>
        public sNumber Max(sNumber other)
        {
            return this > other ? this : other;
        }

        /// <summary>
        ///		Returns the smaller of ether this value or the other value
        /// </summary>
        /// <returns></returns>
        public sNumber Min(sNumber other)
        {
            return this < other ? this : other;
        }

        /// <summary>
        ///		Gets this number power the times of the other number
        /// </summary>
        /// <returns></returns>
        public sNumber Pow(sNumber other)
        {
            return Math.Pow(ToDouble(null), other.ToDouble(null));
        }

        /// <summary>
        ///		Gets the Absolute value
        /// </summary>
        /// <returns></returns>
        public sNumber Log(sNumber other)
        {
            return Math.Log(ToDouble(null), other.ToDouble(null));
        }

        /// <summary>
        ///		Gets the Absolute value
        /// </summary>
        /// <returns></returns>
        public sNumber Log()
        {
            return Log(Math.E);
        }

        /// <summary>
        ///		Gets the Absolute value
        /// </summary>
        /// <returns></returns>
        public sNumber Log10()
        {
            return Log(10D);
        }

        /// <summary>
        ///		Returns the sine of the current angle.
        /// </summary>
        /// <returns></returns>
        public sNumber Sin()
        {
            return Math.Sin(ToDouble(null));
        }

        /// <summary>
        ///		Returns the hyperbolic sine of the current angle.
        /// </summary>
        /// <returns></returns>
        public sNumber Sinh()
        {
            return Math.Sinh(ToDouble(null));
        }

        /// <summary>
        ///		Returns the square root of the current value
        /// </summary>
        /// <returns></returns>
        public sNumber Sqrt()
        {
            return Math.Sqrt(ToDouble(null));
        }

        /// <summary>
        ///		Returns the hyperbolic tangent of the specified angle.
        /// </summary>
        /// <returns></returns>
        public sNumber Tanh()
        {
            return Math.Tanh(ToDouble(null));
        }

        /// <summary>
        ///		Returns the cosine of the specified angle.
        /// </summary>
        /// <returns></returns>
        public sNumber Cos()
        {
            return Math.Cos(ToDouble(null));
        }

        /// <summary>
        ///		Returns the hyperbolic cosine of the specified angle.
        /// </summary>
        /// <returns></returns>
        public sNumber Cosh()
        {
            return Math.Cosh(ToDouble(null));
        }

        /// <summary>
        ///		Returns the angle whose cosine is the specified number
        /// </summary>
        /// <returns></returns>
        public sNumber Acos()
        {
            return Math.Acos(ToDouble(null));
        }

        /// <summary>
        ///		Returns the angle whose sine is the specified number.
        /// </summary>
        /// <returns></returns>
        public sNumber Asin()
        {
            return Math.Asin(ToDouble(null));
        }

        /// <summary>
        ///		Returns the hyperbolic cosine of the specified angle.
        /// </summary>
        /// <returns></returns>
        public sNumber Atan()
        {
            return Math.Atan(ToDouble(null));
        }

        /// <summary>
        ///		Returns the hyperbolic cosine of the specified angle.
        /// </summary>
        /// <returns></returns>
        public sNumber Atan2(sNumber x)
        {
            return Math.Atan2(ToDouble(null), x.ToDouble(null));
        }

        /// <summary>
        ///		Calculates the integral part of a specified number.
        /// </summary>
        /// <returns></returns>
        public sNumber Truncate()
        {
            if (mValue is decimal)
            {
                return Math.Truncate(ToDecimal(null));
            }
            return Math.Truncate(ToDouble(null));
        }

        /// <summary>
        ///		Returns the smallest integral value that is greater than or equal to the specified decimal number.
        /// </summary>
        /// <returns></returns>
        public sNumber Ceiling()
        {
            if (mValue is decimal)
            {
                return Math.Ceiling(ToDecimal(null));
            }
            return Math.Ceiling(ToDouble(null));
        }

        /// <summary>
        ///		Returns the smallest integral value that is greater than or equal to the specified decimal number.
        /// </summary>
        /// <returns></returns>
        public sNumber Floor()
        {
            if (mValue is decimal)
            {
                return Math.Floor(ToDecimal(null));
            }
            return Math.Floor(ToDouble(null));
        }

        /// <summary>
        ///		Gets the Absolute value
        /// </summary>
        /// <returns></returns>
        public sNumber Negate()
        {
            var targetType = mValue.GetType();
            if (targetType == typeof(decimal))
            {
                return new sNumber(-ToDecimal(null));
            }
            if (targetType == typeof(double))
            {
                return new sNumber(-ToDouble(null));
            }
            if (targetType == typeof(float))
            {
                return new sNumber(-ToSingle(null));
            }
            if (targetType == typeof(long))
            {
                return new sNumber(-ToInt64(null));
            }
            if (targetType == typeof(uint))
            {
                return new sNumber(-ToDouble(null));
            }
            if (targetType == typeof(int))
            {
                return new sNumber(-ToInt32(null));
            }
            if (targetType == typeof(ushort))
            {
                return new sNumber(-ToUInt16(null));
            }
            if (targetType == typeof(short))
            {
                return new sNumber(-ToInt16(null));
            }
            if (targetType == typeof(byte))
            {
                return new sNumber(-ToByte(null));
            }
            if (targetType == typeof(sbyte))
            {
                return new sNumber(-ToSByte(null));
            }
            throw new InvalidCastException($"Cannot get the absolute value for {mValue} ({mValue.GetType()})");
        }

        /// <summary>
        ///		Gets the Absolute value
        /// </summary>
        /// <returns></returns>
        public sNumber Abs()
        {
            var targetType = mValue.GetType();
            if (targetType == typeof(decimal))
            {
                return new sNumber(Math.Abs(ToDecimal(null)));
            }
            if (targetType == typeof(double))
            {
                return new sNumber(Math.Abs(ToDouble(null)));
            }
            if (targetType == typeof(float))
            {
                return new sNumber(Math.Abs(ToSingle(null)));
            }
            if (targetType == typeof(long))
            {
                return new sNumber(Math.Abs(ToInt64(null)));
            }
            if (targetType == typeof(uint))
            {
                return new sNumber(Math.Abs(ToDouble(null)));
            }
            if (targetType == typeof(int))
            {
                return new sNumber(Math.Abs(ToInt32(null)));
            }
            if (targetType == typeof(ushort))
            {
                return new sNumber(Math.Abs(ToUInt16(null)));
            }
            if (targetType == typeof(short))
            {
                return new sNumber(Math.Abs(ToInt16(null)));
            }
            if (targetType == typeof(byte))
            {
                return new sNumber(Math.Abs(ToByte(null)));
            }
            if (targetType == typeof(sbyte))
            {
                return new sNumber(Math.Abs(ToSByte(null)));
            }
            throw new InvalidCastException($"Cannot get the absolute value for {mValue} ({mValue.GetType()})");
        }

        /// <summary>
        ///		Rounds a decimal value to a specified number of fractional digits.
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public sNumber Round(sNumber other)
        {
            if (mValue is decimal)
            {
                return Math.Round(mValue.ToDecimal(null), other.ToInt32(null));
            }
            return Math.Round(mValue.ToDouble(null), other.ToInt32(null));
        }

        /// <summary>
        ///		Adds the two numbers together
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public sNumber Add(sNumber other)
        {
            var targetType = GetOperationTargetType(this, other);
            if (targetType == typeof(decimal))
            {
                return new sNumber(ToDecimal(null) + other.ToDecimal(null));
            }
            if (targetType == typeof(double))
            {
                return new sNumber(ToDouble(null) + other.ToDouble(null));
            }
            if (targetType == typeof(float))
            {
                return new sNumber(ToSingle(null) + other.ToSingle(null));
            }
            if (targetType == typeof(ulong))
            {
                return new sNumber(ToUInt64(null) + other.ToUInt64(null));
            }
            if (targetType == typeof(long))
            {
                return new sNumber(ToInt64(null) + other.ToInt64(null));
            }
            if (targetType == typeof(uint))
            {
                return new sNumber(ToUInt32(null) + other.ToUInt32(null));
            }
            if (targetType == typeof(int))
            {
                return new sNumber(ToInt32(null) + other.ToInt32(null));
            }
            if (targetType == typeof(ushort))
            {
                return new sNumber(ToUInt16(null) + other.ToUInt16(null));
            }
            if (targetType == typeof(short))
            {
                return new sNumber(ToInt16(null) + other.ToInt16(null));
            }
            if (targetType == typeof(byte))
            {
                return new sNumber(ToByte(null) + other.ToByte(null));
            }
            if (targetType == typeof(sbyte))
            {
                return new sNumber(ToSByte(null) + other.ToSByte(null));
            }
            throw new InvalidCastException($"Cannot convert {other.mValue} ({other.mValue.GetType()}) or {mValue} ({mValue.GetType()}) to a numeric type");
        }

        /// <summary>
        ///		Subtracts the other number from this number
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public sNumber Subtract(sNumber other)
        {
            var targetType = GetOperationTargetType(this, other);
            if (targetType == typeof(decimal))
            {
                return new sNumber(ToDecimal(null) - other.ToDecimal(null));
            }
            if (targetType == typeof(double))
            {
                return new sNumber(ToDouble(null) - other.ToDouble(null));
            }
            if (targetType == typeof(float))
            {
                return new sNumber(ToSingle(null) - other.ToSingle(null));
            }
            if (targetType == typeof(ulong))
            {
                return new sNumber(ToUInt64(null) - other.ToUInt64(null));
            }
            if (targetType == typeof(long))
            {
                return new sNumber(ToInt64(null) - other.ToInt64(null));
            }
            if (targetType == typeof(uint))
            {
                return new sNumber(ToUInt32(null) - other.ToUInt32(null));
            }
            if (targetType == typeof(int))
            {
                return new sNumber(ToInt32(null) - other.ToInt32(null));
            }
            if (targetType == typeof(ushort))
            {
                return new sNumber(ToUInt16(null) - other.ToUInt16(null));
            }
            if (targetType == typeof(ushort))
            {
                return new sNumber(ToInt16(null) - other.ToInt16(null));
            }
            if (targetType == typeof(ushort))
            {
                return new sNumber(ToByte(null) - other.ToByte(null));
            }
            if (targetType == typeof(sbyte))
            {
                return new sNumber(ToSByte(null) - other.ToSByte(null));
            }
            throw new InvalidCastException($"Cannot convert {other.mValue} ({other.mValue.GetType()}) or {mValue} ({mValue.GetType()}) to a numeric type");
        }

        /// <summary>
        ///		Multiplies the two numbers
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public sNumber Multiply(sNumber other)
        {
            var targetType = GetOperationTargetType(this, other);
            if (targetType == typeof(decimal))
            {
                return new sNumber(ToDecimal(null) * other.ToDecimal(null));
            }
            if (targetType == typeof(double))
            {
                return new sNumber(ToDouble(null) * other.ToDouble(null));
            }
            if (targetType == typeof(float))
            {
                return new sNumber(ToSingle(null) * other.ToSingle(null));
            }
            if (targetType == typeof(ulong))
            {
                return new sNumber(ToUInt64(null) * other.ToUInt64(null));
            }
            if (targetType == typeof(long))
            {
                return new sNumber(ToInt64(null) * other.ToInt64(null));
            }
            if (targetType == typeof(uint))
            {
                return new sNumber(ToUInt32(null) * other.ToUInt32(null));
            }
            if (targetType == typeof(int))
            {
                return new sNumber(ToInt32(null) * other.ToInt32(null));
            }
            if (targetType == typeof(ushort))
            {
                return new sNumber(ToUInt16(null) * other.ToUInt16(null));
            }
            if (targetType == typeof(ushort))
            {
                return new sNumber(ToInt16(null) * other.ToInt16(null));
            }
            if (targetType == typeof(ushort))
            {
                return new sNumber(ToByte(null) * other.ToByte(null));
            }
            if (targetType == typeof(sbyte))
            {
                return new sNumber(ToSByte(null) * other.ToSByte(null));
            }
            throw new InvalidCastException($"Cannot convert {other.mValue} ({other.mValue.GetType()}) or {mValue} ({mValue.GetType()}) to a numeric type");
        }

        /// <summary>
        ///		Divides the other number from this number
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public sNumber Divide(sNumber other)
        {
            var targetType = GetOperationTargetType(this, other);
            if (targetType == typeof(decimal))
            {
                return new sNumber(ToDecimal(null) / other.ToDecimal(null));
            }
            if (targetType == typeof(double))
            {
                return new sNumber(ToDouble(null) / other.ToDouble(null));
            }
            if (targetType == typeof(float))
            {
                return new sNumber(ToSingle(null) / other.ToSingle(null));
            }
            if (targetType == typeof(ulong))
            {
                return new sNumber(ToUInt64(null) / other.ToUInt64(null));
            }
            if (targetType == typeof(long))
            {
                return new sNumber(ToInt64(null) / other.ToInt64(null));
            }
            if (targetType == typeof(uint))
            {
                return new sNumber(ToUInt32(null) / other.ToUInt32(null));
            }
            if (targetType == typeof(int))
            {
                return new sNumber(ToInt32(null) / other.ToInt32(null));
            }
            if (targetType == typeof(ushort))
            {
                return new sNumber(ToUInt16(null) / other.ToUInt16(null));
            }
            if (targetType == typeof(ushort))
            {
                return new sNumber(ToInt16(null) / other.ToInt16(null));
            }
            if (targetType == typeof(ushort))
            {
                return new sNumber(ToByte(null) / other.ToByte(null));
            }
            if (targetType == typeof(sbyte))
            {
                return new sNumber(ToSByte(null) / other.ToSByte(null));
            }
            throw new InvalidCastException($"Cannot convert {other.mValue} ({other.mValue.GetType()}) or {mValue} ({mValue.GetType()}) to a numeric type");
        }

        /// <summary>
        ///		Gets the reminder from the diversion of the other number
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public sNumber Modulo(sNumber other)
        {
            var targetType = GetOperationTargetType(this, other);
            if (targetType == typeof(decimal))
            {
                return new sNumber(ToDecimal(null) % other.ToDecimal(null));
            }
            if (targetType == typeof(double))
            {
                return new sNumber(ToDouble(null) % other.ToDouble(null));
            }
            if (targetType == typeof(float))
            {
                return new sNumber(ToSingle(null) % other.ToSingle(null));
            }
            if (targetType == typeof(ulong))
            {
                return new sNumber(ToUInt64(null) % other.ToUInt64(null));
            }
            if (targetType == typeof(long))
            {
                return new sNumber(ToInt64(null) % other.ToInt64(null));
            }
            if (targetType == typeof(uint))
            {
                return new sNumber(ToUInt32(null) % other.ToUInt32(null));
            }
            if (targetType == typeof(int))
            {
                return new sNumber(ToInt32(null) % other.ToInt32(null));
            }
            if (targetType == typeof(ushort))
            {
                return new sNumber(ToUInt16(null) % other.ToUInt16(null));
            }
            if (targetType == typeof(ushort))
            {
                return new sNumber(ToInt16(null) % other.ToInt16(null));
            }
            if (targetType == typeof(ushort))
            {
                return new sNumber(ToByte(null) % other.ToByte(null));
            }
            if (targetType == typeof(sbyte))
            {
                return new sNumber(ToSByte(null) % other.ToSByte(null));
            }
            throw new InvalidCastException($"Cannot convert {other.mValue} ({other.mValue.GetType()}) or {mValue} ({mValue.GetType()}) to a numeric type");
        }

        /// <summary>
        ///		Shifts its left-hand operand right by the number of bits defined by its right-hand operand.
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public sNumber ShiftRight(sNumber other)
        {
            var targetType = GetOperationTargetType(this, other);
            if (targetType == typeof(ulong))
            {
                return new sNumber(ToUInt64(null) >> other.ToInt32(null));
            }
            if (targetType == typeof(long))
            {
                return new sNumber(ToInt64(null) >> other.ToInt32(null));
            }
            if (targetType == typeof(uint))
            {
                return new sNumber(ToUInt32(null) >> other.ToInt32(null));
            }
            if (targetType == typeof(int))
            {
                return new sNumber(ToInt32(null) >> other.ToInt32(null));
            }
            if (targetType == typeof(ushort))
            {
                return new sNumber(ToUInt16(null) >> other.ToInt32(null));
            }
            if (targetType == typeof(ushort))
            {
                return new sNumber(ToInt16(null) >> other.ToInt32(null));
            }
            if (targetType == typeof(ushort))
            {
                return new sNumber(ToByte(null) >> other.ToInt32(null));
            }
            if (targetType == typeof(sbyte))
            {
                return new sNumber(ToSByte(null) >> other.ToInt32(null));
            }
            throw new InvalidCastException($"Cannot convert {other.mValue} ({other.mValue.GetType()}) or {mValue} ({mValue.GetType()}) to a numeric type");
        }

        /// <summary>
        ///		Shifts its left-hand operand left by the number of bits defined by its right-hand operand.
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public sNumber ShiftLeft(sNumber other)
        {
            var targetType = GetOperationTargetType(this, other);
            if (targetType == typeof(ulong))
            {
                return new sNumber(ToUInt64(null) << other.ToInt32(null));
            }
            if (targetType == typeof(long))
            {
                return new sNumber(ToInt64(null) << other.ToInt32(null));
            }
            if (targetType == typeof(uint))
            {
                return new sNumber(ToUInt32(null) << other.ToInt32(null));
            }
            if (targetType == typeof(int))
            {
                return new sNumber(ToInt32(null) << other.ToInt32(null));
            }
            if (targetType == typeof(ushort))
            {
                return new sNumber(ToUInt16(null) << other.ToInt32(null));
            }
            if (targetType == typeof(ushort))
            {
                return new sNumber(ToInt16(null) << other.ToInt32(null));
            }
            if (targetType == typeof(ushort))
            {
                return new sNumber(ToByte(null) << other.ToInt32(null));
            }
            if (targetType == typeof(sbyte))
            {
                return new sNumber(ToSByte(null) << other.ToInt32(null));
            }
            throw new InvalidCastException($"Cannot convert {other.mValue} ({other.mValue.GetType()}) or {mValue} ({mValue.GetType()}) to a numeric type");
        }

        /// <summary>
        ///		Checks if this number is bigger as the other number
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public bool GreaterThen(sNumber other)
        {
            var targetType = GetOperationTargetType(this, other);
            if (targetType == typeof(decimal))
            {
                return ToDecimal(null) > other.ToDecimal(null);
            }
            if (targetType == typeof(double))
            {
                return ToDouble(null) > other.ToDouble(null);
            }
            if (targetType == typeof(float))
            {
                return ToSingle(null) > other.ToSingle(null);
            }
            if (targetType == typeof(ulong))
            {
                return ToUInt64(null) > other.ToUInt64(null);
            }
            if (targetType == typeof(long))
            {
                return ToInt64(null) > other.ToInt64(null);
            }
            if (targetType == typeof(uint))
            {
                return ToUInt32(null) > other.ToUInt32(null);
            }
            if (targetType == typeof(int))
            {
                return ToInt32(null) > other.ToInt32(null);
            }
            if (targetType == typeof(ushort))
            {
                return ToUInt16(null) > other.ToUInt16(null);
            }
            if (targetType == typeof(ushort))
            {
                return ToInt16(null) > other.ToInt16(null);
            }
            if (targetType == typeof(ushort))
            {
                return ToByte(null) > other.ToByte(null);
            }
            if (targetType == typeof(sbyte))
            {
                return ToSByte(null) > other.ToSByte(null);
            }
            throw new InvalidCastException($"Cannot convert {other.mValue} ({other.mValue.GetType()}) or {mValue} ({mValue.GetType()}) to a numeric type");
        }

        /// <summary>
        ///		Checks if this number is smaller as the other number
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public bool LessThen(sNumber other)
        {
            var targetType = GetOperationTargetType(this, other);
            if (targetType == typeof(decimal))
            {
                return ToDecimal(null) < other.ToDecimal(null);
            }
            if (targetType == typeof(double))
            {
                return ToDouble(null) < other.ToDouble(null);
            }
            if (targetType == typeof(float))
            {
                return ToSingle(null) < other.ToSingle(null);
            }
            if (targetType == typeof(ulong))
            {
                return ToUInt64(null) < other.ToUInt64(null);
            }
            if (targetType == typeof(long))
            {
                return ToInt64(null) < other.ToInt64(null);
            }
            if (targetType == typeof(uint))
            {
                return ToUInt32(null) < other.ToUInt32(null);
            }
            if (targetType == typeof(int))
            {
                return ToInt32(null) < other.ToInt32(null);
            }
            if (targetType == typeof(ushort))
            {
                return ToUInt16(null) < other.ToUInt16(null);
            }
            if (targetType == typeof(ushort))
            {
                return ToInt16(null) < other.ToInt16(null);
            }
            if (targetType == typeof(ushort))
            {
                return ToByte(null) < other.ToByte(null);
            }
            if (targetType == typeof(sbyte))
            {
                return ToSByte(null) < other.ToSByte(null);
            }
            throw new InvalidCastException($"Cannot convert {other.mValue} ({other.mValue.GetType()}) or {mValue} ({mValue.GetType()}) to a numeric type");
        }

        /// <summary>
        ///		Checks if both numbers are the same type and also the same value
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public bool Equals(sNumber other)
        {
            if (other.mValue.GetType() != mValue.GetType())
            {
                return false;
            }

            return Same(other);
        }

        /// <summary>
        ///		Checks if both numbers are the same value
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public bool Same(sNumber other)
        {
            if (other.mValue == mValue)
            {
                return true;
            }

            var targetType = mValue.GetType();
            if (targetType == typeof(decimal))
            {
                return ToDecimal(null) == other.ToDecimal(null);
            }
            if (targetType == typeof(double))
            {
                return ToDouble(null) == other.ToDouble(null);
            }
            if (targetType == typeof(float))
            {
                return ToSingle(null) == other.ToSingle(null);
            }
            if (targetType == typeof(ulong))
            {
                return ToUInt64(null) == other.ToUInt64(null);
            }
            if (targetType == typeof(long))
            {
                return ToInt64(null) == other.ToInt64(null);
            }
            if (targetType == typeof(uint))
            {
                return ToUInt32(null) == other.ToUInt32(null);
            }
            if (targetType == typeof(int))
            {
                return ToInt32(null) == other.ToInt32(null);
            }
            if (targetType == typeof(ushort))
            {
                return ToUInt16(null) == other.ToUInt16(null);
            }
            if (targetType == typeof(short))
            {
                return ToInt16(null) == other.ToInt16(null);
            }
            if (targetType == typeof(byte))
            {
                return ToByte(null) == other.ToByte(null);
            }
            if (targetType == typeof(sbyte))
            {
                return ToSByte(null) == other.ToSByte(null);
            }
            throw new InvalidCastException($"Cannot convert {other.mValue} ({other.mValue.GetType()}) or {mValue} ({mValue.GetType()}) to a numeric type");
        }

        public static bool TryParse(string input, out sNumber number)
        {
            return TryParse(input, out number, CultureInfo.CurrentCulture);
        }
        ///  <summary>
        /// 		Tries to parse the input to any number, following roughly the rules of msbuild.
        /// 		Like:
        /// 		Has Suffix? (u,m,l,f,d)
        /// 		Has Prefix? (0x)
        /// 		Is int?
        /// 		Is long?
        /// 		Is Double?
        /// 		Is sbyte?
        /// 		Is ushort?
        /// 		Is decimal?
        ///  </summary>
        ///  <param name="input"></param>
        ///  <param name="number"></param>
        ///  <param name="culture"></param>
        ///  <returns></returns>
        public static bool TryParse(string input, out sNumber number, CultureInfo culture)
        {
            if (input.Length == 0)
            {
                number = NaN;
                return false;
            }

            if (char.IsLetter(input[input.Length - 1]))
            {
                //according to MSDN folloring literals are allowed

                if (input.EndsWith("u", StringComparison.CurrentCultureIgnoreCase))
                {
                    input = input.TrimEnd('u', 'U');
                    //its an unsigned number
                    //evaluate of which type it is
                    if (uint.TryParse(input, NumberStyles.Integer, culture, out var uIntVal))
                    {
                        number = new sNumber(uIntVal);
                        return true;
                    }
                    if (ushort.TryParse(input, NumberStyles.Integer, culture, out var ushortVal))
                    {
                        number = new sNumber(ushortVal);
                        return true;
                    }
                    if (ulong.TryParse(input, NumberStyles.Integer, culture, out var uLongVal))
                    {
                        number = new sNumber(uLongVal);
                        return true;
                    }
                    if (byte.TryParse(input, NumberStyles.Integer, culture, out var byteVal))
                    {
                        number = new sNumber(byteVal);
                        return true;
                    }

                    number = default;
                    return false;
                }

                if (input.EndsWith("m", StringComparison.CurrentCultureIgnoreCase))
                {
                    input = input.TrimEnd('m', 'M');
                    //its an unsigned number
                    //evaluate of which type it is
                    if (decimal.TryParse(input, NumberStyles.Number, culture, out var uIntVal))
                    {
                        number = new sNumber(uIntVal);
                        return true;
                    }

                    number = default;
                    return false;
                }

                if (input.EndsWith("l", StringComparison.InvariantCultureIgnoreCase))
                {
                    //its an long
                    if (input.EndsWith("ul", StringComparison.InvariantCultureIgnoreCase))
                    {
                        input = input.TrimEnd('u', 'U', 'l', 'L');
                        //its unsigned
                        if (ulong.TryParse(input, NumberStyles.Integer, culture, out var uLongVal))
                        {
                            number = new sNumber(uLongVal);
                            return true;
                        }

                        number = default;
                        return false;
                    }
                    input = input.TrimEnd('l', 'L');
                    //its signed
                    if (long.TryParse(input, NumberStyles.Integer, culture, out var explLongVal))
                    {
                        number = new sNumber(explLongVal);
                        return true;
                    }

                    number = default;
                    return false;
                }

                if (input.EndsWith("f", StringComparison.InvariantCultureIgnoreCase))
                {
                    //its an float
                    input = input.TrimEnd('f', 'F');
                    if (float.TryParse(input, NumberStyles.Float | NumberStyles.AllowThousands, culture, out var floatVal))
                    {
                        number = new sNumber(floatVal);
                        return true;
                    }

                    number = default;
                    return false;
                }

                if (input.EndsWith("d", StringComparison.InvariantCultureIgnoreCase))
                {
                    //its an float
                    input = input.TrimEnd('d', 'D');
                    if (double.TryParse(input, NumberStyles.Float | NumberStyles.AllowThousands, culture, out var doubleVal))
                    {
                        number = new sNumber(doubleVal);
                        return true;
                    }

                    number = default;
                    return false;
                }
            }

            if (input.StartsWith("0x", StringComparison.InvariantCultureIgnoreCase))
            {
                input = input.TrimStart('0', 'x', 'X');
                if (int.TryParse(input, NumberStyles.HexNumber, culture, out var hexIntVal))
                {
                    number = new sNumber(hexIntVal);
                    return true;
                }

                number = default;
                return false;
            }

            //we start with parsing an int as its the default for any number in msbuild
            if (int.TryParse(input, NumberStyles.Integer, culture, out var intVal))
            {
                number = new sNumber(intVal);
                return true;
            }
            //if its bigger then an int it is most likely an long
            if (long.TryParse(input, NumberStyles.Integer, culture, out var longVal))
            {
                number = new sNumber(longVal);
                return true;
            }
            //if (uint.TryParse(input, out var impliUIntVal))
            //{
            //	number = new Number(impliUIntVal);
            //	return true;
            //}
            //if (ulong.TryParse(input, out var impliULongVal))
            //{
            //	number = new Number(impliULongVal);
            //	return true;
            //}

            if (double.TryParse(input, NumberStyles.Float | NumberStyles.AllowThousands, culture, out var impliDoubleVal))
            {
                number = new sNumber(impliDoubleVal);
                return true;
            }
            if (sbyte.TryParse(input, NumberStyles.Integer, culture, out var sByteVal))
            {
                number = new sNumber(sByteVal);
                return true;
            }
            if (ushort.TryParse(input, NumberStyles.Integer, culture, out var shortVal))
            {
                number = new sNumber(shortVal);
                return true;
            }
            if (decimal.TryParse(input, NumberStyles.Number, culture, out var decimalVal))
            {
                number = new sNumber(decimalVal);
                return true;
            }

            number = NaN;
            return false;
        }

        /// <summary>
        ///		Renderes the current value of <see cref="sNumber"/>
        /// </summary>
        /// <returns></returns>
        public string AsParsableString()
        {
            var targetType = mValue.GetType();
            if (targetType == typeof(decimal))
            {
                return mValue + "M";
            }
            if (targetType == typeof(double))
            {
                return mValue + "D";
            }
            if (targetType == typeof(float))
            {
                return mValue + "F";
            }
            if (targetType == typeof(ulong))
            {
                return mValue + "UL";
            }
            if (targetType == typeof(long))
            {
                return mValue + "L";
            }
            if (targetType == typeof(uint))
            {
                return mValue + "U";
            }
            if (targetType == typeof(int))
            {
                return mValue.ToString(null);
            }
            if (targetType == typeof(ushort))
            {
                return mValue.ToString(null) + "U";
            }
            if (targetType == typeof(short))
            {
                return mValue.ToString(null);
            }
            if (targetType == typeof(byte))
            {
                return "0x" + mValue;
            }
            if (targetType == typeof(sbyte))
            {
                return "0x" + mValue + "u";
            }

            return null;
        }

        #endregion

        /// <inheritdoc />
        public int CompareTo(ulong other)
        {
            return CompareTo((object)other);
        }

        /// <inheritdoc />
        public int CompareTo(long other)
        {
            return CompareTo((object)other);
        }

        /// <inheritdoc />
        public int CompareTo(uint other)
        {
            return CompareTo((object)other);
        }

        /// <inheritdoc />
        public int CompareTo(int other)
        {
            return CompareTo((object)other);
        }

        /// <inheritdoc />
        public int CompareTo(ushort other)
        {
            return CompareTo((object)other);
        }

        /// <inheritdoc />
        public int CompareTo(short other)
        {
            return CompareTo((object)other);
        }

        /// <inheritdoc />
        public int CompareTo(byte other)
        {
            return CompareTo((object)other);
        }

        /// <inheritdoc />
        public int CompareTo(sbyte other)
        {
            return CompareTo((object)other);
        }

        /// <inheritdoc />
        public int CompareTo(decimal other)
        {
            return CompareTo((object)other);
        }

        /// <inheritdoc />
        public int CompareTo(double other)
        {
            return CompareTo((object)other);
        }

        /// <inheritdoc />
        public int CompareTo(float other)
        {
            return CompareTo((object)other);
        }

        /// <inheritdoc />
        public bool Equals(ulong other)
        {
            return Equals((object)other);
        }

        /// <inheritdoc />
        public bool Equals(long other)
        {
            return Equals((object)other);
        }

        /// <inheritdoc />
        public bool Equals(uint other)
        {
            return Equals((object)other);
        }

        /// <inheritdoc />
        public bool Equals(int other)
        {
            return Equals((object)other);
        }

        /// <inheritdoc />
        public bool Equals(ushort other)
        {
            return Equals((object)other);
        }

        /// <inheritdoc />
        public bool Equals(short other)
        {
            return Equals((object)other);
        }

        /// <inheritdoc />
        public bool Equals(byte other)
        {
            return Equals((object)other);
        }

        /// <inheritdoc />
        public bool Equals(sbyte other)
        {
            return Equals((object)other);
        }

        /// <inheritdoc />
        public bool Equals(decimal other)
        {
            return Equals((object)other);
        }

        /// <inheritdoc />
        public bool Equals(double other)
        {
            return Equals((object)other);
        }

        /// <inheritdoc />
        public bool Equals(float other)
        {
            return Equals((object)other);
        }

        /// <inheritdoc />
        public override bool Equals(object obj)
        {
            return (obj is sNumber other && Equals(other)) || (obj is IConvertible objCom && new sNumber(objCom).Same(this));
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return (mValue != null ? mValue.GetHashCode() : 0);
        }

        #region IConvertable

        /// <inheritdoc />
        public TypeCode GetTypeCode()
        {
            return mValue.GetTypeCode();
        }

        /// <inheritdoc />
        public bool ToBoolean(IFormatProvider provider)
        {

            if (mValue is bool realVal)
            {
                return realVal;
            }
            if (provider == null) return Convert.ToBoolean(mValue);
            return mValue.ToBoolean(provider);
        }

        /// <inheritdoc />
        public char ToChar(IFormatProvider provider)
        {
            if (mValue is char realVal)
            {
                return realVal;
            }
            if (provider == null) return Convert.ToChar(mValue);
            return mValue.ToChar(provider);
        }

        /// <inheritdoc />
        public sbyte ToSByte(IFormatProvider provider)
        {
            if (mValue is sbyte realVal)
            {
                return realVal;
            }
            if (provider == null) return Convert.ToSByte(mValue);
            return mValue.ToSByte(provider);
        }

        /// <inheritdoc />
        public byte ToByte(IFormatProvider provider)
        {
            if (mValue is byte realVal)
            {
                return realVal;
            }
            if (provider == null) return Convert.ToByte(mValue);
            return mValue.ToByte(provider);
        }

        /// <inheritdoc />
        public short ToInt16(IFormatProvider provider)
        {
            if (mValue is short realVal)
            {
                return realVal;
            }
            if (provider == null) return Convert.ToInt16(mValue);
            return mValue.ToInt16(provider);
        }

        /// <inheritdoc />
        public ushort ToUInt16(IFormatProvider provider)
        {
            if (mValue is ushort realVal)
            {
                return realVal;
            }
            if (provider == null) return Convert.ToUInt16(mValue);
            return mValue.ToUInt16(provider);
        }

        /// <inheritdoc />
        public int ToInt32(IFormatProvider provider)
        {

            if (mValue is int realVal)
            {
                return realVal;
            }
            if (provider == null) return Convert.ToInt32(mValue);
            return mValue.ToInt32(provider);
        }

        /// <inheritdoc />
        public uint ToUInt32(IFormatProvider provider)
        {
            if (mValue is uint realVal)
            {
                return realVal;
            }
            if (provider == null) return Convert.ToUInt32(mValue);
            return mValue.ToUInt32(provider);
        }

        /// <inheritdoc />
        public long ToInt64(IFormatProvider provider)
        {
            if (mValue is long realVal)
            {
                return realVal;
            }
            if (provider == null) return Convert.ToInt64(mValue);
            return mValue.ToInt64(provider);
        }

        /// <inheritdoc />
        public ulong ToUInt64(IFormatProvider provider)
        {
            if (mValue is ulong realVal)
            {
                return realVal;
            }
            if (provider == null) return Convert.ToUInt64(mValue);
            return mValue.ToUInt64(provider);
        }

        /// <inheritdoc />
        public float ToSingle(IFormatProvider provider)
        {
            if (mValue is float realVal)
            {
                return realVal;
            }
            if (provider == null) return Convert.ToSingle(mValue);
            return mValue.ToSingle(provider);
        }

        /// <inheritdoc />
        public double ToDouble(IFormatProvider provider)
        {
            if (mValue is double realVal)
            {
                return realVal;
            }
            if (provider == null) return Convert.ToDouble(mValue);
            return mValue.ToDouble(provider);
        }

        /// <inheritdoc />
        public decimal ToDecimal(IFormatProvider provider)
        {
            if (mValue is decimal realVal)
            {
                return realVal;
            }
            if (provider == null) return Convert.ToDecimal(mValue);
            return mValue.ToDecimal(provider);
        }

        /// <inheritdoc />
        public DateTime ToDateTime(IFormatProvider provider)
        {
            if (mValue is DateTime realVal)
            {
                return realVal;
            }
            if (provider == null) return Convert.ToDateTime(mValue);
            return mValue.ToDateTime(provider);
        }

        /// <inheritdoc />
        public string ToString(IFormatProvider provider)
        {
            if (provider == null) return Convert.ToString(mValue);
            return mValue.ToString(provider);
        }

        /// <inheritdoc />
        public object ToType(Type conversionType, IFormatProvider provider)
        {
            if (mValue.GetType() == conversionType)
            {
                return mValue;
            }
            if (provider == null) return Convert.ChangeType(mValue, conversionType);
            return mValue.ToType(conversionType, provider);
        }

        /// <inheritdoc />
        public string ToString(string format, IFormatProvider formatProvider)
        {
            if (mValue is IFormattable formattable)
            {
                return formattable.ToString(format, formatProvider);
            }

            return mValue.ToString(formatProvider);
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return mValue?.ToString();
        }

        /// <inheritdoc />
        public int CompareTo(object obj)
        {
            if (!(mValue is IComparable comparable))
            {
                throw new ArgumentException($"Cannot compare '{obj}' with '{mValue}'");
            }

            return comparable.CompareTo(obj);
        }

        /// <inheritdoc />
        public int CompareTo(sNumber obj)
        {
            if (!(mValue is IComparable comparable))
            {
                throw new ArgumentException($"Cannot compare '{obj}' with '{mValue}'");
            }

            return comparable.CompareTo(obj.mValue);
        }

        #endregion

        #region Operator Overloading

        public static sNumber operator +(sNumber a) => a;
        public static sNumber operator ++(sNumber a) => a.Add(1);
        public static sNumber operator -(sNumber a) => a * -1;
        public static sNumber operator --(sNumber a) => a.Subtract(1);
        public static sNumber operator <<(sNumber a, int b) => a.ShiftLeft(b);
        public static sNumber operator >>(sNumber a, int b) => a.ShiftRight(b);
        public static bool operator ==(sNumber a, sNumber b) => a.Equals(b);
        public static bool operator !=(sNumber a, sNumber b) => !a.Equals(b);
        public static bool operator <(sNumber a, sNumber b) => a.LessThen(b);
        public static bool operator >(sNumber a, sNumber b) => a.GreaterThen(b);
        public static bool operator <=(sNumber a, sNumber b) => a.Equals(b) || a.LessThen(b);
        public static bool operator >=(sNumber a, sNumber b) => a.Equals(b) || a.GreaterThen(b);

        public static sNumber operator +(sNumber a, sNumber b) => a.Add(b);
        public static sNumber operator -(sNumber a, sNumber b) => a.Subtract(b);
        public static sNumber operator *(sNumber a, sNumber b) => a.Multiply(b);
        public static sNumber operator /(sNumber a, sNumber b) => a.Divide(b);
        public static sNumber operator %(sNumber a, sNumber b) => a.Modulo(b);

        public static sNumber operator +(sNumber a, decimal b) => a.Add(b);
        public static sNumber operator -(sNumber a, decimal b) => a.Subtract(b);
        public static sNumber operator *(sNumber a, decimal b) => a.Multiply(b);
        public static sNumber operator /(sNumber a, decimal b) => a.Divide(b);
        public static sNumber operator %(sNumber a, decimal b) => a.Modulo(b);

        public static sNumber operator +(sNumber a, double b) => a.Add(b);
        public static sNumber operator -(sNumber a, double b) => a.Subtract(b);
        public static sNumber operator *(sNumber a, double b) => a.Multiply(b);
        public static sNumber operator /(sNumber a, double b) => a.Divide(b);
        public static sNumber operator %(sNumber a, double b) => a.Modulo(b);

        public static sNumber operator +(sNumber a, float b) => a.Add(b);
        public static sNumber operator -(sNumber a, float b) => a.Subtract(b);
        public static sNumber operator *(sNumber a, float b) => a.Multiply(b);
        public static sNumber operator /(sNumber a, float b) => a.Divide(b);
        public static sNumber operator %(sNumber a, float b) => a.Modulo(b);

        public static sNumber operator +(sNumber a, ulong b) => a.Add(b);
        public static sNumber operator -(sNumber a, ulong b) => a.Subtract(b);
        public static sNumber operator *(sNumber a, ulong b) => a.Multiply(b);
        public static sNumber operator /(sNumber a, ulong b) => a.Divide(b);
        public static sNumber operator %(sNumber a, ulong b) => a.Modulo(b);

        public static sNumber operator +(sNumber a, long b) => a.Add(b);
        public static sNumber operator -(sNumber a, long b) => a.Subtract(b);
        public static sNumber operator *(sNumber a, long b) => a.Multiply(b);
        public static sNumber operator /(sNumber a, long b) => a.Divide(b);
        public static sNumber operator %(sNumber a, long b) => a.Modulo(b);

        public static sNumber operator +(sNumber a, uint b) => a.Add(b);
        public static sNumber operator -(sNumber a, uint b) => a.Subtract(b);
        public static sNumber operator *(sNumber a, uint b) => a.Multiply(b);
        public static sNumber operator /(sNumber a, uint b) => a.Divide(b);
        public static sNumber operator %(sNumber a, uint b) => a.Modulo(b);

        public static sNumber operator +(sNumber a, int b) => a.Add(b);
        public static sNumber operator -(sNumber a, int b) => a.Subtract(b);
        public static sNumber operator *(sNumber a, int b) => a.Multiply(b);
        public static sNumber operator /(sNumber a, int b) => a.Divide(b);
        public static sNumber operator %(sNumber a, int b) => a.Modulo(b);

        public static sNumber operator +(sNumber a, ushort b) => a.Add(b);
        public static sNumber operator -(sNumber a, ushort b) => a.Subtract(b);
        public static sNumber operator *(sNumber a, ushort b) => a.Multiply(b);
        public static sNumber operator /(sNumber a, ushort b) => a.Divide(b);
        public static sNumber operator %(sNumber a, ushort b) => a.Modulo(b);

        public static sNumber operator +(sNumber a, short b) => a.Add(b);
        public static sNumber operator -(sNumber a, short b) => a.Subtract(b);
        public static sNumber operator *(sNumber a, short b) => a.Multiply(b);
        public static sNumber operator /(sNumber a, short b) => a.Divide(b);
        public static sNumber operator %(sNumber a, short b) => a.Modulo(b);

        public static sNumber operator +(sNumber a, byte b) => a.Add(b);
        public static sNumber operator -(sNumber a, byte b) => a.Subtract(b);
        public static sNumber operator *(sNumber a, byte b) => a.Multiply(b);
        public static sNumber operator /(sNumber a, byte b) => a.Divide(b);
        public static sNumber operator %(sNumber a, byte b) => a.Modulo(b);

        public static sNumber operator +(sNumber a, sbyte b) => a.Add(b);
        public static sNumber operator -(sNumber a, sbyte b) => a.Subtract(b);
        public static sNumber operator *(sNumber a, sbyte b) => a.Multiply(b);
        public static sNumber operator /(sNumber a, sbyte b) => a.Divide(b);
        public static sNumber operator %(sNumber a, sbyte b) => a.Modulo(b);

        public static implicit operator sNumber(decimal d) => new sNumber(d);
        public static implicit operator sNumber(double d) => new sNumber(d);
        public static implicit operator sNumber(float d) => new sNumber(d);
        public static implicit operator sNumber(ulong d) => new sNumber(d);
        public static implicit operator sNumber(long d) => new sNumber(d);
        public static implicit operator sNumber(uint d) => new sNumber(d);
        public static implicit operator sNumber(int d) => new sNumber(d);
        public static implicit operator sNumber(ushort d) => new sNumber(d);
        public static implicit operator sNumber(short d) => new sNumber(d);
        public static implicit operator sNumber(byte d) => new sNumber(d);
        public static implicit operator sNumber(sbyte d) => new sNumber(d);

        public static explicit operator int(sNumber value) => (int)value.Number;
        public static explicit operator double(sNumber value)
        {
            return Convert.ToDouble(value.Number);
        }
        #endregion
    }
}
