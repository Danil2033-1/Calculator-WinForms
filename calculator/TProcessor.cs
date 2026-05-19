using System;

namespace CalculatorPNumber
{
    public class TProcessor
    {
        // Перечисление возможных операций
        public enum TOperation { None, Add, Sub, Mul, Div }

        // Поля для двух операндов и текущей операции
        private TPNumber leftOp;
        private TPNumber rightOp;
        private TOperation operation;

        public TProcessor()
        {
            Reset();
        }

        // Полный сброс процессора
        public void Reset()
        {
            leftOp = new TPNumber(0, 10, 3);
            rightOp = new TPNumber(0, 10, 3);
            operation = TOperation.None;
        }

        // Свойства для доступа к операндам
        public TPNumber LeftOp { get => leftOp; set => leftOp = value; }
        public TPNumber RightOp { get => rightOp; set => rightOp = value; }
        public TOperation Operation { get => operation; set => operation = value; }

        // Выполнение бинарной операции (+, -, *, /)
        public void Calculate()
        {
            switch (operation)
            {
                case TOperation.Add: leftOp = leftOp.Add(rightOp); break;
                case TOperation.Sub: leftOp = leftOp.Sub(rightOp); break;
                case TOperation.Mul: leftOp = leftOp.Mul(rightOp); break;
                case TOperation.Div: leftOp = leftOp.Div(rightOp); break;
            }
        }

        // Выполнение унарных операций (Sqr, Rev)
        // Они применяются сразу к числу на экране
        public void RunUnary(string funcName)
        {
            if (funcName == "Sqr") leftOp = leftOp.Sqr();
            if (funcName == "Rev") leftOp = leftOp.Inverse();
        }
    }
}