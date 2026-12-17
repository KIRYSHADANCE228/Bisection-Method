using AngouriMath;
using AngouriMath.Extensions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace WinForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Безопасное вычисление функции: null, если значение не определено
        private static double? SafeEval(Func<double, double> f, double x)
        {
            try
            {
                double r = f(x);
                if (double.IsNaN(r) || double.IsInfinity(r)) return null;
                return r;
            }
            catch
            {
                return null;
            }
        }

        // Безопасно считываем введённые числа
        private static bool TryParseDouble(string s, out double value)
        {
            s = s.Trim().Replace(',', '.');
            return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                   && !double.IsNaN(value) && !double.IsInfinity(value);
        }

        // Проверка наличия разрывов функции на отрезке [a, b]
        private static bool HasDiscontinuityOnInterval(Func<double, double> f, double a, double b)
        {
            const int sampleCount = 2000;
            double h = (b - a) / sampleCount;

            // Проверяем границы и точки внутри отрезка
            double? prevY = SafeEval(f, a);
            if (!prevY.HasValue) return true;

            double? endY = SafeEval(f, b);
            if (!endY.HasValue) return true;

            // Порог скачка зависит от масштаба и шага сетки, чтобы ловить асимптоты (например, tan(x), 1/x)
            // и не ловить нормальные функции вроде x^2 или sin(x)
            const double jumpThreshold = 50.0;
            const double slopeRatioThreshold = 100.0;

            double? prevDiff = null;

            for (int i = 1; i <= sampleCount; i++)
            {
                double x = (i == sampleCount) ? b : a + i * h;
                double? currY = SafeEval(f, x);

                // Точка разрыва / не определена
                if (!currY.HasValue)
                    return true;

                double diff = Math.Abs(currY.Value - prevY.Value);

                // Резкий скачок между соседними точками (асимптота или разрыв 1-го рода)
                if (diff > jumpThreshold)
                    return true;

                // Резкий рост приращения на соседних шагах (приближение к вертикальной асимптоте)
                if (prevDiff.HasValue && prevDiff.Value > 1e-6 && diff > prevDiff.Value * slopeRatioThreshold && diff > 1.0)
                    return true;

                prevDiff = diff;
                prevY = currY;
            }

            return false;
        }

        private void рассчитатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            result_label.Text = "";
            formsPlot1.Plot.Clear();
            formsPlot1.Refresh();

            // 1. Проверка чисел
            if (!TryParseDouble(accuracy_TextBox.Text, out double eps) ||
                !TryParseDouble(start_interval_TextBox.Text, out double a) ||
                !TryParseDouble(end_interval_TextBox.Text, out double b))
            {
                MessageBox.Show("Ошибка! Введено не вещественное число или не все значения заполнены.",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (a >= b)
            {
                MessageBox.Show("Ошибка! Граница a должна быть меньше границы b.",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (eps <= 0 || eps >= 1)
            {
                MessageBox.Show("Ошибка! Точность должна быть в интервале от 0 до 1 (не включая границы).",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if ((b - a) <= eps)
            {
                MessageBox.Show("Ошибка! Длина отрезка не больше заданной точности.",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Разбор введенной функции
            string funcInput = funcInputTB.Text.Trim().Replace(',', '.');
            if (string.IsNullOrWhiteSpace(funcInput))
            {
                MessageBox.Show("Ошибка! Введите функцию f(x).",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Func<double, double> f;
            try
            {
                Entity expr = funcInput.ToEntity();

                // Допускается только переменная x
                var extra = expr.Vars.Select(v => v.Name).Where(name => name != "x").ToList();
                if (extra.Count > 0)
                {
                    MessageBox.Show($"Ошибка! Недопустимые переменные: {string.Join(", ", extra)}. " +
                                    "Используйте только x.",
                        "Ошибка в формуле", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                f = expr.Compile<double, double>("x");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка в синтаксисе формулы: {ex.Message}",
                    "Ошибка парсинга", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2.5. Проверка на разрывы функции на заданном интервале [a, b]
            if (HasDiscontinuityOnInterval(f, a, b))
            {
                const string msg1 = "Функция имеет разрыв на заданном интервале [a, b]. " +
                                   "Для таких функций невозможно корректно применить метод дихотомии.";
                const string msg2 = "Функция имеет разрыв на\nзаданном интервале [a, b].";
                result_label.Text = msg2;
                MessageBox.Show(msg1, "Разрыв функции", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Поиск локальных минимумов
            // Дихотомия верно работает только на отрезке с одним минимумом, поэтому
            // сначала проходим по [a, b] с мелким шагом и ищем тройки точек, где
            // средняя ниже соседних. На каждом таком участке запускаем дихотомию.
            double step = Math.Min(0.1, (b - a) / 10.0);
            int n = (int)Math.Ceiling((b - a) / step);
            step = (b - a) / n;
            List<double> minima = new List<double>();

            for (int i = 1; i < n; i++)
            {
                double x0 = a + (i - 1) * step;
                double x1 = a + i * step;
                double x2 = Math.Min(a + (i + 1) * step, b);

                double? y0 = SafeEval(f, x0);
                double? y1 = SafeEval(f, x1);
                double? y2 = SafeEval(f, x2);

                if (!y0.HasValue || !y1.HasValue || !y2.HasValue) continue;

                // Функция сначала убывает, потом не убывает - здесь есть минимум
                if (!(y0.Value > y1.Value && y1.Value <= y2.Value)) continue;

                // Отсеиваем разрывы (например, для 1/x или tan(x))
                if (!IsContinuousMinimum(f, x0, x2)) continue;

                double x = DichotomyMin(f, x0, x2, eps);
                if (SafeEval(f, x).HasValue)
                    minima.Add(x);
            }

            // 4. Вывод результата
            const int maxToShow = 10;
            if (minima.Count == 0)
            {
                result_label.Text = "Локальных минимумов внутри\n(a, b) не найдено.";
            }
            else
            {
                string title = minima.Count > maxToShow
                    ? $"Найдено минимумов: {minima.Count}.\nПервые {maxToShow}:\n"
                    : "Локальные минимумы:\n";

                result_label.Text = title + string.Join("\n",
                    minima.Take(maxToShow).Select(x => $"x = {x:F5}, f(x) = {f(x):F5}"));
            }

            DrawPlot(f, a, b, minima, maxToShow);
        }

        // Метод половинного деления (дихотомии) для поиска минимума
        private static double DichotomyMin(Func<double, double> f, double a, double b, double eps)
        {
            double delta = eps / 4.0; // отступ от середины, должен быть меньше eps / 2

            // Ограничение числа итераций защищает от зацикливания при очень малом eps
            for (int k = 0; k < 200 && (b - a) > eps; k++)
            {
                double c = (a + b) / 2.0;
                double? left = SafeEval(f, c - delta);
                double? right = SafeEval(f, c + delta);
                if (!left.HasValue || !right.HasValue) break;

                if (left.Value < right.Value)
                    b = c + delta; // минимум в левой части
                else
                    a = c - delta; // минимум в правой части
            }
            return (a + b) / 2.0;
        }

        // Проверка, что это настоящий минимум, а не разрыв: уточняем точку
        // и убеждаемся, что рядом с ней значения функции почти не меняются
        private static bool IsContinuousMinimum(Func<double, double> f, double a, double b)
        {
            double x = DichotomyMin(f, a, b, 1e-10);
            const double h = 1e-7;

            double? y = SafeEval(f, x);
            double? yLeft = SafeEval(f, x - h);
            double? yRight = SafeEval(f, x + h);
            if (!y.HasValue || !yLeft.HasValue || !yRight.HasValue) return false;

            double tolerance = 1e-3 * (1 + Math.Abs(y.Value));
            return Math.Abs(yLeft.Value - y.Value) < tolerance &&
                   Math.Abs(yRight.Value - y.Value) < tolerance;
        }

        private void DrawPlot(Func<double, double> f, double a, double b, List<double> minima, int maxToShow)
        {
            var plot = formsPlot1.Plot;
            plot.Clear();

            int pointsCount = 1000;
            double[] xs = new double[pointsCount];
            double[] ys = new double[pointsCount];
            double graphStep = (b - a) / (pointsCount - 1);

            for (int i = 0; i < pointsCount; i++)
            {
                xs[i] = a + i * graphStep;
                ys[i] = SafeEval(f, xs[i]) ?? double.NaN;
            }

            // Разрываем линию на асимптотах: большой скачок между соседними точками
            const double maxAllowedDelta = 30.0;
            for (int i = 1; i < pointsCount; i++)
            {
                if (double.IsNaN(ys[i]) || double.IsNaN(ys[i - 1])) continue;

                double deltaY = Math.Abs(ys[i] - ys[i - 1]);
                if (deltaY > maxAllowedDelta)
                    ys[i] = double.NaN;
            }

            // График функции
            var funcLine = plot.Add.Scatter(xs, ys);
            funcLine.Color = ScottPlot.Color.FromHex("#1F77B4");
            funcLine.LineWidth = 3;
            funcLine.MarkerSize = 0;

            // Ось X
            var xAxisLine = plot.Add.HorizontalLine(0);
            xAxisLine.Color = ScottPlot.Color.FromHex("#363636");
            xAxisLine.LineWidth = 2;

            // Ось Y
            var yAxisLine = plot.Add.VerticalLine(0);
            yAxisLine.Color = ScottPlot.Color.FromHex("#363636");
            yAxisLine.LineWidth = 2;

            // Граница отрезка - a
            var aVertLine = plot.Add.VerticalLine(a);
            aVertLine.Color = ScottPlot.Color.FromHex("#363636");
            aVertLine.LinePattern = ScottPlot.LinePattern.Dashed;
            aVertLine.LineWidth = 2;

            // Граница отрезка - b
            var bVertLine = plot.Add.VerticalLine(b);
            bVertLine.Color = ScottPlot.Color.FromHex("#363636");
            bVertLine.LinePattern = ScottPlot.LinePattern.Dashed;
            bVertLine.LineWidth = 2;

            // Найденные минимумы - точки на графике функции
            if (minima.Count <= maxToShow)
            {
                foreach (double x in minima)
                {
                    double y = SafeEval(f, x) ?? 0;

                    var marker = plot.Add.Marker(x, y);
                    marker.Shape = ScottPlot.MarkerShape.FilledCircle;
                    marker.Size = 12;
                    marker.Color = ScottPlot.Color.FromHex("#D62728");

                    var text = plot.Add.Text($"{x:F3}", x, y);
                    text.Alignment = ScottPlot.Alignment.UpperCenter; // подпись под точкой
                    text.OffsetY = 12;
                    text.LabelFontColor = ScottPlot.Color.FromHex("#D62728");
                    text.LabelBold = true;
                }
            }

            // Масштаб графика
            plot.Axes.AutoScale();

            var limits = plot.Axes.GetLimits();
            double minY = limits.Bottom;
            double maxY = limits.Top;

            if (maxY > 50 || minY < -50)
            {
                minY = -15;
                maxY = 15;

                // Найденные минимумы должны оставаться в видимой области
                if (minima.Count > 0 && minima.Count <= maxToShow)
                {
                    minY = Math.Min(minY, minima.Min(x => f(x)) - 5);
                    maxY = Math.Max(maxY, minima.Max(x => f(x)) + 5);
                }
                plot.Axes.SetLimitsY(minY, maxY);
            }

            double yRange = maxY - minY;
            double xRange = b - a;

            // Подпись оси X
            var xLabel = plot.Add.Text("X", b + 0.5, yRange * 0.02);
            xLabel.Alignment = ScottPlot.Alignment.LowerRight;
            xLabel.LabelFontColor = ScottPlot.Color.FromHex("#363636");
            xLabel.LabelBold = true;

            // Подпись оси Y
            var yLabel = plot.Add.Text("Y", xRange * 0.01, maxY);
            yLabel.Alignment = ScottPlot.Alignment.UpperLeft;
            yLabel.LabelFontColor = ScottPlot.Color.FromHex("#363636");
            yLabel.LabelBold = true;

            // Подпись границы a
            var aLabel = plot.Add.Text("a", a + xRange * 0.01, yRange * 0.02);
            aLabel.Alignment = ScottPlot.Alignment.LowerLeft;
            aLabel.LabelFontColor = ScottPlot.Color.FromHex("#363636");
            aLabel.LabelBold = true;

            // Подпись границы b
            var bLabel = plot.Add.Text("b", b - xRange * 0.01, yRange * 0.02);
            bLabel.Alignment = ScottPlot.Alignment.LowerRight;
            bLabel.LabelFontColor = ScottPlot.Color.FromHex("#363636");
            bLabel.LabelBold = true;

            formsPlot1.Refresh();
        }

        private void очиститьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            funcInputTB.Clear();
            accuracy_TextBox.Clear();
            start_interval_TextBox.Clear();
            end_interval_TextBox.Clear();

            result_label.Text = "";

            formsPlot1.Plot.Clear();
            formsPlot1.Reset();
            formsPlot1.Refresh();
        }
    }
}