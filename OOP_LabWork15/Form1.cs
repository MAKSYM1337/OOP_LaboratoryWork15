using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace OOP_LabWork15
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool TryParseDouble(string text, out double value)
        {
            return double.TryParse(
                text.Replace(',', '.'),
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out value);
        }

        private bool TryParseInt(string text, out int value)
        {
            return int.TryParse(text, out value);
        }

        // 1. Formula
        private void btnCalc_Click(object sender, EventArgs e)
        {
            if (!TryParseDouble(txtX1.Text, out double x) ||
                !TryParseDouble(txtY1.Text, out double y))
            {
                MessageBox.Show("Введіть коректні значення x і y.");
                return;
            }

            double denominator = Math.Cos(x) - Math.Sin(x);
            if (Math.Abs(denominator) < 1e-12)
            {
                MessageBox.Show("Знаменник дорівнює нулю.");
                return;
            }

            double cosXY = Math.Cos(x * y);
            if (Math.Abs(cosXY) < 1e-12)
            {
                MessageBox.Show("tg(xy) не існує, бо cos(xy) = 0.");
                return;
            }

            double result = ((Math.Sin(x) + Math.Cos(y)) / denominator) * Math.Tan(x * y);
            lblResult1.Text = "Результат: " + result.ToString("F4");
        }

        // 2. Parallel resistors
        private void btnResistance_Click(object sender, EventArgs e)
        {
            if (!TryParseDouble(txtR1.Text, out double r1) ||
                !TryParseDouble(txtR2.Text, out double r2) ||
                !TryParseDouble(txtR3.Text, out double r3))
            {
                MessageBox.Show("Введіть коректні значення R1, R2, R3.");
                return;
            }

            if (r1 <= 0 || r2 <= 0 || r3 <= 0)
            {
                MessageBox.Show("Опори мають бути додатними.");
                return;
            }

            double result = 1.0 / (1.0 / r1 + 1.0 / r2 + 1.0 / r3);
            lblResistance.Text = "Опір з'єднання: " + result.ToString("F4");
        }

        // 3. Logical statement
        private void btnCheckPoint_Click(object sender, EventArgs e)
        {
            if (!TryParseDouble(txtX2.Text, out double x) ||
                !TryParseDouble(txtY2.Text, out double y) ||
                !TryParseDouble(txtT.Text, out double t) ||
                !TryParseDouble(txtN.Text, out double n))
            {
                MessageBox.Show("Введіть коректні значення x, y, t, n.");
                return;
            }

            if (t >= n)
            {
                MessageBox.Show("Має виконуватись умова t < n.");
                return;
            }

            if (x > t && x < n)
                lblLogic.Text = "true";
            else
                lblLogic.Text = "Точка не належить частині площини між прямими x = t і x = n";
        }

        // 4. Point and circle
        private void btnCircle_Click(object sender, EventArgs e)
        {
            if (!TryParseDouble(txtX0.Text, out double x0) ||
                !TryParseDouble(txtY0.Text, out double y0) ||
                !TryParseDouble(txtXc.Text, out double x1) ||
                !TryParseDouble(txtYc.Text, out double y1) ||
                !TryParseDouble(txtRadius.Text, out double r))
            {
                MessageBox.Show("Введіть коректні значення.");
                return;
            }

            if (r <= 0)
            {
                MessageBox.Show("Радіус повинен бути додатним.");
                return;
            }

            double distance = Math.Sqrt(Math.Pow(x0 - x1, 2) + Math.Pow(y0 - y1, 2));

            if (Math.Abs(distance - r) < 1e-9)
                lblCircle.Text = "Точка лежить на колі";
            else if (distance < r)
                lblCircle.Text = "Точка лежить всередині кола";
            else
                lblCircle.Text = "Точка лежить поза колом";
        }

        // 5. Reverse number
        private void btnReverse_Click(object sender, EventArgs e)
        {
            if (!TryParseInt(txtNumber.Text, out int n))
            {
                MessageBox.Show("Введіть натуральне число.");
                return;
            }

            if (n <= 0)
            {
                MessageBox.Show("Число повинно бути натуральним.");
                return;
            }

            try
            {
                checked
                {
                    int reversed = 0;
                    int temp = n;

                    while (temp > 0)
                    {
                        reversed = reversed * 10 + temp % 10;
                        temp /= 10;
                    }

                    lblReverse.Text = "Обернене число: " + reversed;
                }
            }
            catch (OverflowException)
            {
                lblReverse.Text = "Перетворення неможливе: переповнення.";
            }
        }

        // 6. Two elements with average closest to x
        private void btnArray_Click(object sender, EventArgs e)
        {
            if (!TryParseDouble(txtTargetX.Text, out double x))
            {
                MessageBox.Show("Введіть коректне значення x.");
                return;
            }

            string input = txtArray.Text.Trim();
            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Введіть елементи масиву.");
                return;
            }

            string[] parts = input.Split(new char[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            double[] arr = new double[parts.Length];

            for (int i = 0; i < parts.Length; i++)
            {
                if (!TryParseDouble(parts[i], out arr[i]))
                {
                    MessageBox.Show("Масив повинен містити лише дійсні числа.");
                    return;
                }
            }

            if (arr.Length < 2)
            {
                MessageBox.Show("У масиві має бути щонайменше 2 елементи.");
                return;
            }

            double bestA = arr[0];
            double bestB = arr[1];
            double bestAvg = (bestA + bestB) / 2.0;
            double minDiff = Math.Abs(bestAvg - x);

            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = i + 1; j < arr.Length; j++)
                {
                    double avg = (arr[i] + arr[j]) / 2.0;
                    double diff = Math.Abs(avg - x);

                    if (diff < minDiff)
                    {
                        minDiff = diff;
                        bestA = arr[i];
                        bestB = arr[j];
                        bestAvg = avg;
                    }
                }
            }

            lblArray.Text =
                $"Пара елементів: {bestA} і {bestB}\n" +
                $"Середнє арифметичне: {bestAvg:F4}\n" +
                $"Найближче до x = {x}";
        }

        // 7. Count letters r, k, t
        private void btnCountLetters_Click(object sender, EventArgs e)
        {
            string text = txtText.Text;

            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show("Введіть рядок.");
                return;
            }

            int countR = 0;
            int countK = 0;
            int countT = 0;

            foreach (char ch in text.ToLower())
            {
                if (ch == 'r') countR++;
                if (ch == 'k') countK++;
                if (ch == 't') countT++;
            }

            lblLetters.Text =
                $"Кількість 'r': {countR}\n" +
                $"Кількість 'k': {countK}\n" +
                $"Кількість 't': {countT}";
        }
    }
}