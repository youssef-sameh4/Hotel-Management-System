using System;

using System;
using System.Threading;

public class CreatTitle
{
    private static void _createTheTitle(string title)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;

        int totalWidth = title.Length + 10;
        string border = new string('=', totalWidth);

        Console.WriteLine(border);

        int leftPadding = (totalWidth - title.Length) / 2;

        Console.Write("||" + new string(' ', leftPadding - 1));

        foreach (char c in title)
        {
            Console.Write(c);
            Thread.Sleep(40);
        }

        Console.WriteLine(new string(' ', leftPadding - 1) + "||");

        Console.WriteLine(border);
        Console.ResetColor();
        Console.WriteLine();
    }

    public static void Title(string title)
    {
        _createTheTitle(title);
    }
}
