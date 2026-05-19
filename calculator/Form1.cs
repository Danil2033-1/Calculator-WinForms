using System;
using System.Drawing;
using System.Windows.Forms;

namespace CalculatorPNumber
{
    public partial class Form1 : Form
    {
        // Основные модули калькулятора
        private TEditor editor = new TEditor();
        private TMemory<double> memory = new TMemory<double>(0);
        private TProcessor processor = new TProcessor();

        // Текущие настройки системы счисления
        private int currentBase => (int)updBase.Value;
        private int currentPrecision => (int)updPrecision.Value;

        public Form1()
        {
            InitializeComponent();
            SetupEvents();
            UpdateDigitButtons();
            txtDisplay.Text = editor.NumberStr;
        }

        private void SetupEvents()
        {
            // Динамическая подписка цифровых кнопок 0-F
            Button[] digitButtons = {
                btn0, btn1, btn2, btn3, btn4, btn5, btn6, btn7,
                btn8, btn9, btnA, btnB, btnDigitC, btnD, btnE, btnF
            };

            // Настройка NumericUpDown
            updBase.ValueChanged += (s, e) => {
                UpdateDigitButtons();
                // При смене базы сбрасываем редактор, чтобы избежать некорректных символов
                txtDisplay.Text = editor.Clear();
            };
        }

        // Включение/выключение кнопок в зависимости от основания системы P
        private void UpdateDigitButtons()
        {
            Button[] digitButtons = {
                btn0, btn1, btn2, btn3, btn4, btn5, btn6, btn7,
                btn8, btn9, btnA, btnB, btnDigitC, btnD, btnE, btnF
            };

            for (int i = 0; i < digitButtons.Length; i++)
            {
                digitButtons[i].Enabled = i < currentBase;
            }
        }

        // --- ОБРАБОТЧИКИ ВВОДА ---

        private void DigitButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string hexChars = "0123456789ABCDEF";
            int value = hexChars.IndexOf(btn.Text.ToUpper());

            txtDisplay.Text = editor.AddDigit(value);
        }

        private void btnPoint_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = editor.AddDivider();
        }

        private void btnBS_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = editor.Backspace();
        }

        private void btnCE_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = editor.Clear();
            processor.Reset();
        }

        // --- ОПЕРАЦИИ (БИНАРНЫЕ) ---

        private void Operation_Click(object sender, EventArgs e)
        {
            // 1. Сохраняем текущее число как левый операнд
            double currentVal = PConverter.PStringToDouble(txtDisplay.Text, currentBase);
            processor.LeftOp = new TPNumber(currentVal, currentBase, currentPrecision);

            // 2. Определяем операцию
            Button btn = (Button)sender;
            switch (btn.Text)
            {
                case "+": processor.Operation = TProcessor.TOperation.Add; break;
                case "-": processor.Operation = TProcessor.TOperation.Sub; break;
                case "*": processor.Operation = TProcessor.TOperation.Mul; break;
                case "/": processor.Operation = TProcessor.TOperation.Div; break;
            }

            // 3. Очищаем редактор для ввода второго числа
            editor.Clear();
        }

        private void btnEval_Click(object sender, EventArgs e)
        {
            // 1. Сохраняем текущее число как правый операнд
            double currentVal = PConverter.PStringToDouble(txtDisplay.Text, currentBase);
            processor.RightOp = new TPNumber(currentVal, currentBase, currentPrecision);

            // 2. Выполняем расчет
            try
            {
                processor.Calculate();
                // 3. Выводим результат
                txtDisplay.Text = processor.LeftOp.ToPString();
                // Синхронизируем редактор с результатом
                editor.NumberStr = txtDisplay.Text;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
                btnCE_Click(null, null);
            }
        }

        // --- УНАРНЫЕ ОПЕРАЦИИ ---

        private void btnSqr_Click(object sender, EventArgs e)
        {
            double val = PConverter.PStringToDouble(txtDisplay.Text, currentBase);
            TPNumber temp = new TPNumber(val, currentBase, currentPrecision);
            txtDisplay.Text = temp.Sqr().ToPString();
            editor.NumberStr = txtDisplay.Text;
        }

        private void btnRev_Click(object sender, EventArgs e)
        {
            try
            {
                double val = PConverter.PStringToDouble(txtDisplay.Text, currentBase);
                TPNumber temp = new TPNumber(val, currentBase, currentPrecision);
                txtDisplay.Text = temp.Inverse().ToPString();
                editor.NumberStr = txtDisplay.Text;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // --- РАБОТА С ПАМЯТЬЮ ---

        private void btnMS_Click(object sender, EventArgs e)
        {
            double val = PConverter.PStringToDouble(txtDisplay.Text, currentBase);
            memory.Store(val);
            lblMemory.Visible = true; // Если есть индикатор "M"
        }

        private void btnMR_Click(object sender, EventArgs e)
        {
            double val = memory.Get();
            txtDisplay.Text = PConverter.DoubleToPString(val, currentBase, currentPrecision);
            editor.NumberStr = txtDisplay.Text;
        }

        private void btnMC_Click(object sender, EventArgs e)
        {
            memory.Clear();
            lblMemory.Visible = false;
        }

        private void btnMAdd_Click(object sender, EventArgs e)
        {
            double val = PConverter.PStringToDouble(txtDisplay.Text, currentBase);
            memory.Add(val);
            lblMemory.Visible = true;
        }

        private void helpText_Click(object sender, EventArgs e)
        {
            string helpText =
         "=== Справка по P-ичному калькулятору ===\n\n" +
         "1. Выбор системы счисления:\n" +
         "   Используйте счетчик основания (Base) для переключения систем от 2 до 16.\n" +
         "   Доступность цифровых кнопок изменится автоматически.\n\n" +
         "2. Ввод чисел:\n" +
         "   - Кнопки A-F активируются только для систем счисления выше 10-ичной.\n" +
         "   - Точка (разделитель) используется для ввода дробной части.\n" +
         "   - BS (Backspace) стирает последний символ, CE очищает всё.\n\n" +
         "3. Работа с памятью:\n" +
         "   - MS: Сохранить число в память.\n" +
         "   - MR: Извлечь число из памяти.\n" +
         "   - M+: Прибавить текущее значение к числу в памяти.\n" +
         "   - MC: Очистить память.\n" +
         "Выполнил бартуль данил Бригада 5";

            MessageBox.Show(helpText, "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}