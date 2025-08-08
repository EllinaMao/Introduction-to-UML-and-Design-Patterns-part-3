
namespace Task3_Strategy
{
    internal class TextEditor
    {
        private ITextFormatter Case;
        public TextEditor(ITextFormatter сase)
        {
            Case = сase;
        }


        internal string FormatText(string text)
        {
            return Case.Format(text);
        }

        internal void SetFormatter(ITextFormatter titleCase)
        {
            Case = titleCase;
        }
    }
}