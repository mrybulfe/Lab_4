using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lab_2
{
    public class BigNumber
    {
        private List<int> number;
        private const int Base = 1000;

        public BigNumber()
        {
            number = new List<int> { 0 };
        }

        public BigNumber(string numberStr)
        {
            number = new List<int>();
            ParseString(numberStr);
        }

        public BigNumber(int value)
        {
            number = new List<int>();
            ParseString(value.ToString());
        }

        public BigNumber(long value)
        {
            number = new List<int>();
            ParseString(value.ToString());
        }

        private void ParseString(string numberStr)
        {
            numberStr = numberStr.Replace(" ", "").Trim();

            if (string.IsNullOrEmpty(numberStr))
            {
                number.Add(0);
                return;
            }

            // Разбиваем строку на блоки по 3 цифры с конца
            for (int i = numberStr.Length; i > 0; i -= 3)
            {
                int start = Math.Max(0, i - 3);
                int length = i - start;
                string blockStr = numberStr.Substring(start, length);

                if (int.TryParse(blockStr, out int block))
                {
                    number.Add(block);
                }
                else
                {
                    throw new ArgumentException("Invalid number format");
                }
            }

            number.Reverse();
            TrimLeadingZeros();
        }

        public BigNumber Clone()
        {
            BigNumber clone = new BigNumber();
            clone.number = new List<int>(number);
            return clone;
        }

        private void TrimLeadingZeros()
        {
            while (number.Count > 1 && number[0] == 0)
            {
                number.RemoveAt(0);
            }
        }

        public static BigNumber operator +(BigNumber a, BigNumber b) => a.Add(b);
        public static BigNumber operator -(BigNumber a, BigNumber b) => a.Subtract(b);
        public static BigNumber operator *(BigNumber a, double multiplier) => a.Multiply(multiplier);

        public static bool operator >(BigNumber a, BigNumber b) => a.CompareTo(b) > 0;
        public static bool operator <(BigNumber a, BigNumber b) => a.CompareTo(b) < 0;
        public static bool operator >=(BigNumber a, BigNumber b) => a.CompareTo(b) >= 0;
        public static bool operator <=(BigNumber a, BigNumber b) => a.CompareTo(b) <= 0;

        private BigNumber Add(BigNumber other)
        {
            BigNumber result = new BigNumber();
            result.number.Clear();

            int maxLength = Math.Max(number.Count, other.number.Count);
            int carry = 0;

            for (int i = 0; i < maxLength || carry > 0; i++)
            {
                int sum = carry;

                if (i < number.Count)
                    sum += number[number.Count - 1 - i];

                if (i < other.number.Count)
                    sum += other.number[other.number.Count - 1 - i];

                result.number.Insert(0, sum % Base);
                carry = sum / Base;
            }

            result.TrimLeadingZeros();
            return result;
        }

        private BigNumber Subtract(BigNumber other)
        {
            if (this < other)
                return new BigNumber("0");

            BigNumber result = this.Clone();
            int borrow = 0;

            for (int i = 0; i < other.number.Count; i++)
            {
                int idxA = result.number.Count - 1 - i;
                int idxB = other.number.Count - 1 - i;

                int diff = result.number[idxA] - borrow;
                if (idxB >= 0)
                    diff -= other.number[idxB];

                if (diff < 0)
                {
                    diff += Base;
                    borrow = 1;
                }
                else
                {
                    borrow = 0;
                }

                result.number[idxA] = diff;
            }

            // Обработка оставшегося заёма
            for (int i = other.number.Count; i < result.number.Count && borrow > 0; i++)
            {
                int idx = result.number.Count - 1 - i;
                if (result.number[idx] >= borrow)
                {
                    result.number[idx] -= borrow;
                    borrow = 0;
                }
                else
                {
                    result.number[idx] = result.number[idx] + Base - borrow;
                    borrow = 1;
                }
            }

            result.TrimLeadingZeros();
            return result;
        }

        public BigNumber Multiply(double multiplier)
        {
            if (multiplier == 0)
                return new BigNumber("0");

            if (multiplier == 1.0)
                return this.Clone();

            // ПРОСТОЙ И НАДЕЖНЫЙ ПОДХОД: преобразуем в double и обратно
            try
            {
                double thisValue = this.ToDouble();
                double resultValue = thisValue * multiplier;

                // Проверяем на переполнение
                if (double.IsInfinity(resultValue) || double.IsNaN(resultValue))
                {
                    throw new OverflowException("Result is too large for double");
                }

                Console.WriteLine($"BigNumber Multiply: {thisValue} * {multiplier} = {resultValue}");
                return new BigNumber(resultValue.ToString("F0"));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in Multiply (fallback): {ex.Message}");

                // РЕЗЕРВНЫЙ МЕТОД: используем сложение для целых множителей
                if (multiplier == (int)multiplier)
                {
                    BigNumber result = new BigNumber("0");
                    int intMultiplier = (int)multiplier;

                    for (int i = 0; i < intMultiplier; i++)
                    {
                        result = result + this;
                    }
                    return result;
                }
                else
                {
                    // Для дробных множителей используем упрощенный подход
                    double thisValue = this.ToDouble();
                    double resultValue = thisValue * multiplier;
                    return new BigNumber(((long)resultValue).ToString());
                }
            }
        }

        public BigNumber Divide(double divisor)
        {
            if (divisor == 0)
                throw new DivideByZeroException();

            if (divisor == 1.0)
                return this.Clone();

            try
            {
                // Преобразуем в double, делим и создаем новое BigNumber
                double resultValue = this.ToDouble() / divisor;
                return new BigNumber((long)resultValue);
            }
            catch
            {
                // Резервный метод
                BigNumber result = new BigNumber("0");
                BigNumber remainder = this.Clone();
                BigNumber divisorBig = new BigNumber((long)divisor);

                while (remainder >= divisorBig)
                {
                    remainder = remainder - divisorBig;
                    result = result + new BigNumber(1);
                }

                return result;
            }
        }

        public int CompareTo(BigNumber other)
        {
            if (number.Count != other.number.Count)
                return number.Count.CompareTo(other.number.Count);

            for (int i = 0; i < number.Count; i++)
            {
                if (number[i] != other.number[i])
                    return number[i].CompareTo(other.number[i]);
            }

            return 0;
        }

        public override string ToString()
        {
            if (number.Count == 0 || (number.Count == 1 && number[0] == 0))
                return "0";

            var sb = new StringBuilder();
            for (int i = 0; i < number.Count; i++)
            {
                if (i == 0)
                {
                    sb.Append(number[i]);
                }
                else
                {
                    sb.Append(number[i].ToString("D3"));
                }

                if (i < number.Count - 1)
                    sb.Append(" ");
            }

            return sb.ToString();
        }

        public double ToDouble()
        {
            try
            {
                double result = 0;
                for (int i = 0; i < number.Count; i++)
                {
                    result = result * Base + number[i];

                    // Проверка на переполнение
                    if (double.IsInfinity(result))
                    {
                        throw new OverflowException("Number too large for double");
                    }
                }
                return result;
            }
            catch (OverflowException)
            {
                // Если число слишком большое, возвращаем максимальное значение double
                Console.WriteLine("Warning: Number too large, returning double.MaxValue");
                return double.MaxValue;
            }
        }

        // Добавим метод для проверки равенства
        public override bool Equals(object obj)
        {
            if (obj is BigNumber other)
                return this.CompareTo(other) == 0;
            return false;
        }
        public int ToInt()
        {
            try
            {
                double value = this.ToDouble();
                if (value > int.MaxValue)
                    return int.MaxValue;
                if (value < int.MinValue)
                    return int.MinValue;
                return (int)value;
            }
            catch
            {
                return 0;
            }
        }
        public override int GetHashCode()
        {
            return number.GetHashCode();
        }
    }
}