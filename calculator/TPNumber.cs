using System;

namespace CalculatorPNumber
{
    public class TPNumber
    {
        private double number; // Число в 10-й системе (внутреннее представление)
        private int baseP;      // Основание системы (2-16)
        private int precision; // Точность (знаков после запятой)

        // Конструктор
        public TPNumber(double n, int b, int c)
        {
            if (b < 2 || b > 16)
                throw new ArgumentException("Основание должно быть от 2 до 16");
            if (c < 0)
                throw new ArgumentException("Точность не может быть отрицательной");

            number = n;
            baseP = b;
            precision = c;
        }

        // Свойства
        public double Number { get => number; set => number = value; }
        public int BaseP { get => baseP; set => baseP = value; }
        public int Precision { get => precision; set => precision = value; }

        // --- Арифметические операции ---

        public TPNumber Add(TPNumber d)
        {
            return new TPNumber(this.number + d.number, this.baseP, this.precision);
        }

        public TPNumber Sub(TPNumber d)
        {
            return new TPNumber(this.number - d.number, this.baseP, this.precision);
        }

        public TPNumber Mul(TPNumber d)
        {
            return new TPNumber(this.number * d.number, this.baseP, this.precision);
        }

        public TPNumber Div(TPNumber d)
        {
            if (d.number == 0) throw new DivideByZeroException("Деление на ноль");
            return new TPNumber(this.number / d.number, this.baseP, this.precision);
        }

        // --- Математические функции ---

        // Квадрат числа
        public TPNumber Sqr()
        {
            return new TPNumber(Math.Pow(number, 2), baseP, precision);
        }

        // Обратное число (1/x)
        public TPNumber Inverse()
        {
            if (number == 0) throw new DivideByZeroException("Нельзя вычислить 1/0");
            return new TPNumber(1.0 / number, baseP, precision);
        }

        // --- Преобразование ---

        /// <summary>
        /// Возвращает строковое представление числа в системе счисления P
        /// </summary>
        public string ToPString()
        {
            // Используем ваш PConverter для выполнения перевода
            return PConverter.DoubleToPString(number, baseP, precision);
        }

        // Перегрузка метода ToString для удобства отладки
        public override string ToString()
        {
            return ToPString();
        }
    }
}