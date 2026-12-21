using Lab1;

using Lab1testirovanie;
using NUnit.Framework;
using System;

namespace Lab1testirovanie.Tests
{
    [TestFixture]
    public class Tests
    {
        [Test]
        public void Sort_NullArray_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => Tasks.Sortir(null));
        }

        [Test]
        public void Sort_EmptyArray_ReturnsEmptyArray()
        {
            int[] result = Tasks.Sortir(new int[0]);
            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Sort_UnsortedArray_ReturnsSorted()
        {
            int[] result = Tasks.Sortir(new[] { 5, 2, 9, 1, 7 });
            Assert.That(result, Is.EqualTo(new[] { 1, 2, 5, 7, 9 }));
        }

        [Test]
        public void Sort_WithNegatives_SortsCorrectly()
        {
            int[] result = Tasks.Sortir(new[] { -3, 0, -10, 5 });
            Assert.That(result, Is.EqualTo(new[] { -10, -3, 0, 5 }));
        }

        [Test]
        public void Palind_Null_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => Tasks.Palind(null));
        }

        [Test]
        public void Palind_EmptyString_ReturnsTrue()
        {
            Assert.That(Tasks.Palind(""), Is.True);
        }

        [Test]
        public void Palind_SingleChar_ReturnsTrue()
        {
            Assert.That(Tasks.Palind("a"), Is.True);
        }

        [Test]
        public void Palind_SimplePalind_ReturnsTrue()
        {
            Assert.That(Tasks.Palind("level"), Is.True);
        }

        [Test]
        public void Palind_NotPalind_ReturnsFalse()
        {
            Assert.That(Tasks.Palind("hello"), Is.False);
        }

        [Test]
        public void Factor_Negative_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Tasks.Factor(-1));
        }

        [Test]
        public void Factor_Zero_ReturnsOne()
        {
            Assert.That(Tasks.Factor(0), Is.EqualTo(1));
        }

        [Test]
        public void Factor_Five_Returns120()
        {
            Assert.That(Tasks.Factor(5), Is.EqualTo(120));
        }

        [Test]
        public void Factor_Ten_Returns3628800()
        {
            Assert.That(Tasks.Factor(10), Is.EqualTo(3628800L));
        }

        [Test]
        public void Factor_Twenty_ReturnsLongValue()
        {
            // 20! = 2 432 902 008 176 640 000
            Assert.That(Tasks.Factor(20), Is.EqualTo(2432902008176640000L));
        }

        [Test]
        public void Fib_Negative_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Tasks.Fib(-1));
        }

        [Test]
        public void Fib_Zero_ReturnsZero()
        {
            Assert.That(Tasks.Fib(0), Is.EqualTo(0));
        }

        [Test]
        public void Fib_Two_ReturnsOne()
        {
            Assert.That(Tasks.Fib(2), Is.EqualTo(1));
        }

        [Test]
        public void Fib_Three_ReturnsTwo()
        {
            Assert.That(Tasks.Fib(3), Is.EqualTo(2));
        }

        [Test]
        public void Fib_Ten_ReturnsFiftyFive()
        {
            Assert.That(Tasks.Fib(10), Is.EqualTo(55));
        }

        [Test]
        public void FSS_NullString_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => Tasks.FSS(null, "a"));
        }

        [Test]
        public void FSS_EmptySubstring_ReturnsZero()
        {
            Assert.That(Tasks.FSS("abc", ""), Is.EqualTo(0));
        }

        [Test]
        public void FSS_FoundInMiddle_ReturnsIndex()
        {
            Assert.That(Tasks.FSS("hello world", "wor"), Is.EqualTo(6));
        }

        [Test]
        public void FSS_FoundAtEnd_ReturnsIndex()
        {
            Assert.That(Tasks.FSS("hello", "lo"), Is.EqualTo(3));
        }

        [Test]
        public void FSS_SubstringLongerThanString_ReturnsMinusOne()
        {
            Assert.That(Tasks.FSS("ab", "abcdef"), Is.EqualTo(-1));
        }

        [Test]
        public void Prost_LessThanTwo_ReturnsFalse()
        {
            // еЋџж–‡е¦‚ж­¤пјљиї™й‡Ње†™зљ„жЇ Tasks.Prost(...)пјЊз–‘дјјеє”дёє Tasks.Prost(...)
            Assert.That(Tasks.Prost(0), Is.False);
            Assert.That(Tasks.Prost(1), Is.False);
            Assert.That(Tasks.Prost(-5), Is.False);
        }

        [Test]
        public void Prost_Two_ReturnsTrue()
        {
            Assert.That(Tasks.Prost(2), Is.True);
        }

        [Test]
        public void Prost_Four_ReturnsFalse()
        {
            Assert.That(Tasks.Prost(4), Is.False);
        }

        [Test]
        public void Prost_PrimeLarge_ReturnsTrue()
        {
            Assert.That(Tasks.Prost(97), Is.True);
        }

        [Test]
        public void Prost_CompositeLarge_ReturnsFalse()
        {
            Assert.That(Tasks.Prost(100), Is.False);
        }

        [Test]
        public void Rev_PositiveNumber_ReturnsRevd()
        {
            Assert.That(Tasks.Rev(123), Is.EqualTo(321));
        }

        [Test]
        public void Rev_NegativeNumber_ReturnsRevd()
        {
            Assert.That(Tasks.Rev(-120), Is.EqualTo(-21));
        }

        [Test]
        public void Rev_Zero_ReturnsZero()
        {
            Assert.That(Tasks.Rev(0), Is.EqualTo(0));
        }

        [Test]
        public void Rev_Overflow_ReturnsZero()
        {
            Assert.That(Tasks.Rev(int.MaxValue), Is.EqualTo(0));
        }

        [Test]
        public void Rim_One_ReturnsI()
        {
            Assert.That(Tasks.Rim(1), Is.EqualTo("I"));
        }

        [Test]
        public void Rim_Ten_ReturnsX()
        {
            Assert.That(Tasks.Rim(10), Is.EqualTo("X"));
        }

        [Test]
        public void Rim_TwentySeven_ReturnsXXVII()
        {
            Assert.That(Tasks.Rim(27), Is.EqualTo("XXVII"));
        }

        [Test]
        public void Rim_1994_ReturnsMCMXCIV()
        {
            Assert.That(Tasks.Rim(1994), Is.EqualTo("MCMXCIV"));
        }

        [Test]
        public void Rim_3999_ReturnsMMMCMXCIX()
        {
            Assert.That(Tasks.Rim(3999), Is.EqualTo("MMMCMXCIX"));
        }
    }
}
