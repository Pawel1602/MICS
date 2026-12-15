using System.Globalization;

namespace StringUtilities.Net10
{
    public static class TextHelper
    {
        /// <summary>
        /// Converts a string to Title Case using the current culture.
        /// </summary>
        public static string ToTitleCase(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(input.ToLower());
        }

        /// <summary>
        /// Reverses the characters in a string.
        /// </summary>
        public static string Reverse(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            char[] chars = input.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        }
    }
}
