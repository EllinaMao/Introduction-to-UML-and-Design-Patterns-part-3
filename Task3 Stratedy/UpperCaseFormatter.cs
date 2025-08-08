namespace Task3_Strategy
{
    internal class UpperCaseFormatter : ITextFormatter
    {
        public string Format(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }
            return text.ToUpper();
        }
    }
}