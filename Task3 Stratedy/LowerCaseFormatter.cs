namespace Task3_Strategy
{
    internal class LowerCaseFormatter : ITextFormatter
    {
        public string Format(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }
            return text.ToLower();
        }
    }
}