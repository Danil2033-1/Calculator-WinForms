using System;

namespace CalculatorPNumber
{
    /// <summary>
    /// Класс для работы с памятью калькулятора
    /// </summary>
    /// <typeparam name="T">Тип хранимых данных (например, double)</typeparam>
    internal class TMemory<T>
    {
        // Поле для хранения числа в памяти
        private T _fNumber;

        // Состояние памяти (On/Off)
        private bool _fState;

        // Конструктор
        public TMemory(T defaultVal)
        {
            _fNumber = defaultVal;
            _fState = false;
        }

        // Свойство для доступа к состоянию памяти, нужно ли показывать буковку "M"
        public bool IsOn => _fState;

        // Запись числа в память (MS)
        public void Store(T val)
        {
            _fNumber = val;
            _fState = true;
        }

        // Получение числа из памяти (MR)
        public T Get()
        {
            return _fNumber;
        }

        // Очистка памяти (MC)
        public void Clear()
        {
            _fState = false;
            // Сбрасываем число к значению по умолчанию для типа
            _fNumber = default(T);
        }

        // Сложение с числом в памяти (M+)
        // Так как тип T обобщенный, для сложения используем dynamic
        public void Add(T val)
        {
            dynamic a = _fNumber;
            dynamic b = val;
            _fNumber = a + b;
            _fState = true;
        }

        // Вычитание из числа в памяти (M-)
        public void Sub(T val)
        {
            _fNumber = (dynamic)_fNumber - (dynamic)val;
            _fState = true;
        }
    }
}