using Examples;

namespace UnitTests
{
    public class RomanNumeralsTests
    {
        private RomanNumerals RomanNumerals = new();

        [Fact]
        public void ConvertsOneToI()
        {
            var result = RomanNumerals.ToRoman(1);
            Assert.Equal("I", result);
        }

        [Fact]
        public void ConvertsTwoToII()
        {
            var result = RomanNumerals.ToRoman(2);
            Assert.Equal("II", result);
        }

        [Fact]
        public void ConvertsFourToIV()
        {
            var result = RomanNumerals.ToRoman(4);
            Assert.Equal("IV", result);
        }

        [Fact]
        public void ConvertsFiveToV()
        {
            var result = RomanNumerals.ToRoman(5);
            Assert.Equal("V", result);
        }

        [Fact]
        public void ConvertsNineToIX()
        {
            var result = RomanNumerals.ToRoman(9);
            Assert.Equal("IX", result);
        }

        [Fact]
        public void ConvertsTenToX()
        {
            var result = RomanNumerals.ToRoman(10);
            Assert.Equal("X", result);
        }

        [Fact]
        public void ConvertsFortyTwoToXLII()
        {
            var result = RomanNumerals.ToRoman(42);
            Assert.Equal("XLII", result);
        }

        [Fact]
        public void ConvertsNineteenNinetyFourToMCMXCIV()
        {
            var result = RomanNumerals.ToRoman(1994);
            Assert.Equal("MCMXCIV", result);
        }

        [Fact]
        public void ThrowsExceptionForNumbersOutsideRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => RomanNumerals.ToRoman(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => RomanNumerals.ToRoman(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => RomanNumerals.ToRoman(4000));
        }
    }
}
