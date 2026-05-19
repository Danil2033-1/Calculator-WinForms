using System;
using System.Text;
using System.Linq;

namespace CalculatorPNumber
{
    public static class PConverter
    {
        private const string Chars = "0123456789ABCDEF";

        // 1. Перевод из double в строку в системе P
        public static string DoubleToPString(double number, int baseP, int precision)
        {
            if (double.IsNaN(number) || double.IsInfinity(number)) return "Ошибка";

            bool isNegative = number < 0;
            number = Math.Abs(number);

            long intPart = (long)Math.Floor(number);
            double fracPart = number - intPart;

            // Перевод целой части
            string intStr = IntToPString(intPart, baseP);

            // Перевод дробной части
            StringBuilder fracStr = new StringBuilder();
            for (int i = 0; i < precision; i++)
            {
                fracPart *= baseP;
                int digit = (int)Math.Floor(fracPart);
                fracStr.Append(Chars[digit]);
                fracPart -= digit;
                if (fracPart == 0) break; // Останавливаемся, если дробная часть исчерпана
            }

            string result = intStr;
            if (fracStr.Length > 0)
                result += "." + fracStr.ToString();

            return isNegative ? "-" + result : result;
        }

        private static string IntToPString(long number, int baseP)
        {
            if (number == 0) return "0";
            StringBuilder sb = new StringBuilder();
            while (number > 0)
            {
                sb.Insert(0, Chars[(int)(number % baseP)]);
                number /= baseP;
            }
            return sb.ToString();
        }

        // 2. Перевод из строки системы P в double (для ввода)
        public static double PStringToDouble(string pString, int baseP)
        {
            pString = pString.ToUpper().Replace(',', '.');
            bool isNegative = pString.StartsWith("-");
            if (isNegative) pString = pString.Substring(1);

            string[] parts = pString.Split('.');

            // Целая часть
            double res = 0;
            string intPart = parts[0];
            for (int i = 0; i < intPart.Length; i++)
            {
                int val = Chars.IndexOf(intPart[i]);
                res = res * baseP + val;
            }

            // Дробная часть
            if (parts.Length > 1)
            {
                string fracPart = parts[1];
                for (int i = 0; i < fracPart.Length; i++)
                {
                    int val = Chars.IndexOf(fracPart[i]);
                    res += val / Math.Pow(baseP, i + 1);
                }
            }

            return isNegative ? -res : res;
        }
    }
}