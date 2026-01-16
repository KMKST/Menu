static int ShowMenu(string title, string[] options)
{
    int selectedIndex = 0;
    ConsoleKey key;

    do
    {
        Console.Clear();
        Console.WriteLine(title);
        Console.WriteLine(new string('-', title.Length));
        Console.WriteLine();

        for (int i = 0; i < options.Length; i++)
        {
            if (i == selectedIndex)
            {
                Console.BackgroundColor = ConsoleColor.White;
                Console.ForegroundColor = ConsoleColor.Black;
            }

            Console.WriteLine(options[i]);
            Console.ResetColor();
        }

        key = Console.ReadKey(true).Key;

        if (key == ConsoleKey.UpArrow)
            selectedIndex = (selectedIndex - 1 + options.Length) % options.Length;

        if (key == ConsoleKey.DownArrow)
            selectedIndex = (selectedIndex + 1) % options.Length;

    } while (key != ConsoleKey.Enter);

    return selectedIndex;
}
