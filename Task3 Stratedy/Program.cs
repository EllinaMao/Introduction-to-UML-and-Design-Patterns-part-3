namespace Task3_Strategy
{/*Задание 3
Создайте систему, которая позволяет форматировать текст с использованием различных стратегий.

Классы:

Интерфейс ITextFormatter методом Format(string text).
Конкретные стратегии:
UpperCaseFormatter — переводит текст в верхний регистр.
LowerCaseFormatter — переводит текст в нижний регистр.
TitleCaseFormatter — преобразует текст в заглавный регистр (каждое слово с заглавной буквы).
Класс TextEditor, который принимает стратегию форматирования и использует её для обработки текста.
Пример использования:

ITextFormatter upperCase = new UpperCaseFormatter();
ITextFormatter titleCase = new TitleCaseFormatter();

TextEditor editor = new TextEditor(upperCase);
Console.WriteLine(editor.FormatText("hello world")); // HELLO WORLD

editor.SetFormatter(titleCase);
Console.WriteLine(editor.FormatText("hello world")); // Hello World*/
    internal class Program
    {
        static void Main(string[] args)
        {

            ITextFormatter upperCase = new UpperCaseFormatter();
            ITextFormatter titleCase = new TitleCaseFormatter();

            TextEditor editor = new TextEditor(upperCase);
            Console.WriteLine(editor.FormatText("hello world")); // HELLO WORLD

            editor.SetFormatter(titleCase);
            Console.WriteLine(editor.FormatText("hello world")); // Hello World
        }
    }
}
