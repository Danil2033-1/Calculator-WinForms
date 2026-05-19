using System;
using System.Linq;

namespace CalculatorPNumber
{
    internal class TEditor
    {
        // Поле для хранения текущей редактируемой строки
        private string numberStr;

        // Константа для разделителя
        private const string Divider = ".";

        // Символы, которые используются в P-ичных системах
        private const string Chars = "0123456789ABCDEF";

        public TEditor()
        {
            numberStr = "0";
        }

        // Проверка, является ли строка "нулем"
        public bool IsZero()
        {
            return numberStr == "0" || numberStr == "0.";
        }

        // Добавление цифры (принимает int — индекс в массиве Chars)
        public string AddDigit(int n)
        {
            if (n < 0 || n >= Chars.Length) return numberStr;

            if (numberStr == "0")
                numberStr = Chars[n].ToString();
            else
                numberStr += Chars[n];

            return numberStr;
        }

        // Добавление разделителя
        public string AddDivider()
        {
            if (!numberStr.Contains(Divider))
            {
                numberStr += Divider;
            }
            return numberStr;
        }

        // Удаление последнего символа (Backspace)
        public string Backspace()
        {
            if (numberStr.Length > 1)
            {
                numberStr = numberStr.Remove(numberStr.Length - 1);
                if (numberStr == "-") numberStr = "0";
            }
            else
            {
                numberStr = "0";
            }
            return numberStr;
        }

        // Полная очистка
        public string Clear()
        {
            numberStr = "0";
            return numberStr;
        }

        // Свойство для получения или установки текущей строки
        public string NumberStr
        {
            get => numberStr;
            set
            {
                if (string.IsNullOrEmpty(value)) numberStr = "0";
                else numberStr = value;
            }
        }

        // Добавление знака минус
        public string ChangeSign()
        {
            if (numberStr == "0") return numberStr;

            if (numberStr.StartsWith("-"))
                numberStr = numberStr.Substring(1);
            else
                numberStr = "-" + numberStr;

            return numberStr;
        }
    }
}