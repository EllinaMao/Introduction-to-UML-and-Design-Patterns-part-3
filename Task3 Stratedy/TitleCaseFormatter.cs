using System.Globalization;
using System.Text.RegularExpressions;

namespace Task3_Strategy
{
    internal class TitleCaseFormatter : ITextFormatter
    {
        public string Format(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }
            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(text.ToLower());
        }
    }
}