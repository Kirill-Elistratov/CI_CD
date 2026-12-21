using NUnit.Framework;
using Lab2;
using System;

namespace Lab2Tests
{
    // модуль
    [TestFixture]
    public class AbsTest
    {
        [TestCase(134.8889, 134.8889)]
        [TestCase(-0.203403, 0.203403)]
        [TestCase(0, 0)]
        public void abs1(double input, double vuvod)
        {
            double res = Mat.abs(input);
            Assert.That(res, Is.EqualTo(vuvod));
        }
    }

    // экспонента
    [TestFixture]
    public class ExpTestv
    {
        [TestCase(0, 1)]
        [TestCase(1, 2.7182818284582302)]
        [TestCase(-0.5, 0.60653065971214259)]
        public void exp1(double input, double vuvod)
        {
            double res = Mat.exp(input);
            Assert.That(res, Is.EqualTo(vuvod).Within(1e-9));
        }
    }

    // корень
    [TestFixture]
    public class SqrtTest
    {
        [TestCase(25, 5)]
        [TestCase(0, 0)]
        [TestCase(45792289, 6767)]
        public void sqrt1(double input, double vuvod)
        {
            double res = Mat.sqrt(input);
            Assert.That(res, Is.EqualTo(vuvod).Within(1e-9));
        }

        [Test]
        public void sqrt_negative_throws()
        {
            Assert.Throws<ArgumentException>(() => Mat.sqrt(-234));
        }
    }

    // синус
    [TestFixture]
    public class SinTest
    {
        [TestCase(0, 0)]
        [TestCase(Math.PI, 0)]
        [TestCase(Math.PI / 6, 0.5)]
        [TestCase(7 * Math.PI, 0)]
        [TestCase(-Math.PI / 2, -1)]
        public void sin1(double input, double vuvod)
        {
            double res = Mat.sin(input);
            Assert.That(res, Is.EqualTo(vuvod).Within(0.00001));
        }
    }

    // косинус
    [TestFixture]
    public class CosTest
    {
        [TestCase(0, 1)]
        [TestCase(Math.PI, -1)]
        [TestCase(Math.PI / 3, 0.5)]
        [TestCase(7 * Math.PI, -1)]
        [TestCase(-Math.PI / 2, 0)]
        public void cos1(double input, double vuvod)
        {
            double res = Mat.cos(input);
            Assert.That(res, Is.EqualTo(vuvod).Within(0.00001));
        }
    }

    // логарифм
    [TestFixture]
    public class LnTest
    {
        [TestCase(1, 0)]
        [TestCase(100, 4.60517019)]
        [TestCase(0.01, -4.60517019)]
        [TestCase(2.718281828, 1)]
        public void ln1(double input, double vuvod)
        {
            double res = Mat.ln(input);
            Assert.That(res, Is.EqualTo(vuvod).Within(0.00001));
        }

        [Test]
        public void ln_invalid_throws()
        {
            Assert.Throws<ArgumentException>(() => Mat.ln(0));
            Assert.Throws<ArgumentException>(() => Mat.ln(-67));
        }
    }

    // функция f(x)
    [TestFixture]
    public class FTest
    {
        // F.f(x) == |sin^2(x) - cos(x)|
        [TestCase(0)]
        [TestCase(0.5)]
        [TestCase(Math.PI / 4)]
        [TestCase(Math.PI)]
        [TestCase(10)]
        [TestCase(100)]
        [TestCase(0.1)]
        [TestCase(1.0)]
        [TestCase(2.0)]
        [TestCase(3.0)]
        [TestCase(5.0)]
        [TestCase(50.0)]
        public void F_Positive(double x)
        {
            double expected = Math.Abs(Math.Sin(x) * Math.Sin(x) - Math.Cos(x));
            double actual = F.f(x);
            Assert.That(actual, Is.EqualTo(expected).Within(0.00001));
        }

        // x < 0, где sin(x) > 0 и cos(x) >= 0
        [TestCase(-5.0)]
        [TestCase(-5.5)]
        [TestCase(-6.0)]
        [TestCase(-6.2)]
        public void F_Negative_Valid(double x)
        {
            double sinX = Math.Sin(x);
            double cosX = Math.Cos(x);

            if (sinX <= 0 || cosX < 0)
            {
                Assert.Ignore($"x = {x} не подходит для отрицательной ветки: sin={sinX}, cos={cosX}");
            }

            double expected = Math.Log(sinX) + Math.Sqrt(cosX);
            double actual = F.f(x);
            Assert.That(actual, Is.EqualTo(expected).Within(0.00001));
        }

        // x < 0
        [Test]
        public void F_Negative_Throws()
        {
            // sin(x) < 0
            Assert.Throws<ArgumentException>(() => F.f(-0.5));
            Assert.Throws<ArgumentException>(() => F.f(-1.5));
            Assert.Throws<ArgumentException>(() => F.f(-3.0));

            // sin(x) = 0
            Assert.Throws<ArgumentException>(() => F.f(-Math.PI));

            // sin(x) < 0
            Assert.Throws<ArgumentException>(() => F.f(-13.5));

            // sin(x) > 0
            Assert.Throws<ArgumentException>(() => F.f(-4.0));
            Assert.Throws<ArgumentException>(() => F.f(-4.5));

            // sin(x) < 0
            Assert.Throws<ArgumentException>(() => F.f(-9.5));
        }

        // sin^2(x) - cos(x) БЕЗ модуля
        [TestCase(0)]
        [TestCase(0.5)]
        [TestCase(Math.PI / 4)]
        [TestCase(Math.PI)]
        [TestCase(10)]
        [TestCase(100)]
        [TestCase(0.1)]
        [TestCase(1.0)]
        [TestCase(2.0)]
        [TestCase(3.0)]
        [TestCase(5.0)]
        [TestCase(50.0)]
        public void RawDifference_NoModulus(double x)
        {
            double expected = Math.Sin(x) * Math.Sin(x) - Math.Cos(x);
            double actual = F.raw_f(x);
            Assert.That(actual, Is.EqualTo(expected).Within(0.00001));
        }

        [TestCase(0)]
        [TestCase(0.5)]
        [TestCase(Math.PI / 4)]
        public void RawDifference_CanBeNegative(double x)
        {
            double actual = F.raw_f(x);
            Assert.That(actual, Is.LessThan(0),
                $"Ожидалось отрицательное значение raw_f({x}), получено {actual}");
        }

        [TestCase(Math.PI)]
        [TestCase(2.0)]
        [TestCase(3.0)]
        public void RawDifference_CanBePositive(double x)
        {
            double actual = F.raw_f(x);
            Assert.That(actual, Is.GreaterThan(0),
                $"Ожидалось положительное значение raw_f({x}), получено {actual}");
        }

        [TestCase(0)]
        [TestCase(0.5)]
        [TestCase(Math.PI / 4)]
        [TestCase(Math.PI)]
        [TestCase(2.0)]
        [TestCase(10)]
        [TestCase(100)]
        public void F_Equals_AbsOfRaw(double x)
        {
            double raw = F.raw_f(x);
            double fValue = F.f(x);
            Assert.That(fValue, Is.EqualTo(Mat.abs(raw)).Within(0.00001));
        }

        // ln(sin(x)) + sqrt(cos(x))

        // 5.1. ln(sin(x))
        [TestCase(-5.0)]
        [TestCase(-5.5)]
        [TestCase(-6.0)]
        [TestCase(-6.2)]
        public void Raw_LnSin_Only(double x)
        {
            double sinX = Math.Sin(x);
            // Дальше в документе код обрывается
        }
    }
}