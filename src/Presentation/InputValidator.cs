namespace SonderborgLibrary.Presentation;

public class InputValidator
{
    public int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt + " (" + min + "-" + max + "): ");
            string? input = Console.ReadLine();

            int value;
            if (int.TryParse(input, out value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine("Enter a number from " + min + " to " + max + ".");
        }
    }

    public string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt + ": ");
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            Console.WriteLine("Text cannot be empty.");
        }
    }
}