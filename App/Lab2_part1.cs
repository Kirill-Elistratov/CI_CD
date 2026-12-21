using System;

namespace Lab2
{
    public static class Mat
    {
        private const double PI = 3.14159265358979323846;
        private const double eps = 1e-10;

        // abs
        public static double abs(double x)
        {
            return x < 0 ? -x : x;
        }

        // exp
        public static double exp(double x)
        {
            double sum = 1.0;
            double t = 1.0;
            int n = 1;

            while (abs(t) > eps)
            {
                t *= x / n;
                sum += t;
                n++;
                if (n > 1000) break;
            }

            return sum;
        }

        // sqrt
        public static double sqrt(double x)
        {
            if (x < 0)
                throw new ArgumentException("!!! x < 0 !!!");
            if (x == 0) return 0;

            double y = x / 2;
            double prev = 0;

            while (abs(y - prev) > eps)
            {
                prev = y;
                y = 0.5 * (y + x / y);
            }

            return y;
        }

        // sin
        public static double sin(double x)
        {
            x = x % (2 * PI);
            if (x > PI) x -= 2 * PI;
            if (x < -PI) x += 2 * PI;

            double sum = x;
            double t = x;
            int n = 1;

            while (abs(t) > eps)
            {
                t *= -1 * x * x / ((2 * n) * (2 * n + 1));
                sum += t;
                n++;
                if (n > 1000) break;
            }

            return sum;
        }

        // cos
        public static double cos(double x)
        {
            x = x % (2 * PI);
            if (x > PI) x -= 2 * PI;
            if (x < -PI) x += 2 * PI;

            double sum = 1;
            double t = 1;
            int n = 1;

            while (abs(t) > eps)
            {
                t *= -1 * x * x / ((2 * n - 1) * (2 * n));
                sum += t;
                n++;
                if (n > 1000) break;
            }

            return sum;
        }

        // ln
        public static double ln(double x)
        {
            if (x <= 0)
                throw new ArgumentException("!!! x <= 0 !!!");

            double y = (x - 1) / (x + 1);
            double y2 = y * y;
            double t = y;
            double sum = 0;
            int n = 1;

            while (abs(t) > eps)
            {
                sum += t / n;
                t *= y2;
                n += 2;
                if (n > 10000) break;
            }

            return 2 * sum;
        }
    }

    // Var 2
    public static class F
    {
        // Вспомогательный метод: sin^2(x) - cos(x) без модуля
        public static double raw_f(double x)
        {
            double s = Mat.sin(x);
            double c = Mat.cos(x);
            return s * s - c;
        }

        // Вспомогательные методы для отрицательной ветки
        public static double raw_ln_sin(double x)
        {
            return Mat.ln(Mat.sin(x));
        }

        public static double raw_sqrt_cos(double x)
        {
            return Mat.sqrt(Mat.cos(x));
        }

        public static double raw_f_negative(double x)
        {
            return raw_ln_sin(x) + raw_sqrt_cos(x);
        }

        public static double f(double x)
        {
            if (x >= 0)
            {
                // x >= 0: |sin^2(x) - cos(x)|
                return Mat.abs(raw_f(x));
            }
            else
            {
                double s = Mat.sin(x);
                double c = Mat.cos(x);

                if (s <= 0)
                    throw new ArgumentException("ln argument must be > 0 (sin(x) > 0)");

                if (c < 0)
                    throw new ArgumentException("sqrt argument must be >= 0 (cos(x) >= 0)");

                return raw_f_negative(x);
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Проверка функции f(x) для Варианта 2:");

            // Ветка x >= 0
            Console.WriteLine($"f(0) = {F.f(0)}"); // |0 - 1| = 1
            Console.WriteLine($"f(PI/2) = {F.f(Math.PI / 2)}"); // |1 - 0| = 1
            Console.WriteLine($"f(PI) = {F.f(Math.PI)}"); // |0 - (-1)| = 1

            // Ветка x < 0
            try
            {
                Console.WriteLine($"f(-5.5) = {F.f(-5.5)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при f(-5.5): {ex.Message}");
            }

            // Ветка x < 0
            try
            {
                Console.WriteLine($"f(-1.5) = {F.f(-1.5)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ожидаемая ошибка при f(-1.5): {ex.Message}");
            }
        }
    }
}