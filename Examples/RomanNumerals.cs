using System.Text;

namespace Examples
{
    public class RomanNumerals
    {
        private static readonly (int Value, string Numeral)[] Mappings =
        {
            (1000, "M"),
            (900, "CM"),
            (500, "D"),
            (400, "CD"),
            (100, "C"),
            (90, "XC"),
            (50, "L"),
            (40, "XL"),
            (10, "X"),
            (9, "IX"),
            (5, "V"),
            (4, "IV"),
            (1, "I"),
        };

        public string ToRoman(int number)
        {
            if (number < 1 || number > 3999)
            {
                throw new ArgumentOutOfRangeException(nameof(number), "Number must be between 1 and 3999.");
            }

            var result = new StringBuilder();

            foreach (var (value, numeral) in Mappings)
            {
                while (number >= value)
                {
                    result.Append(numeral);
                    number -= value;
                }
            }

            return result.ToString();
        }
    }
}
