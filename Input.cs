using System;

namespace konzolosCoreX
{
    public static class Input
    {
        public static int Beolvasas(string prompt, int min, int max)
        {
            while (true)
            {
                UI.Prompt(prompt);
                if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                {
                    return value;
                }
                UI.Error($"Invalid input. Enter a whole number between {min} and {max}.");
            }
        }
    }
}
