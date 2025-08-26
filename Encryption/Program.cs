using System;

class Program
{
    static void Main()
    {
        bool running = true;

        while (running)
        {
            Console.Write("Enter text to encrypt: ");
            string input = Console.ReadLine();

            Console.Write("Enter shift (number): ");
            int shift = int.Parse(Console.ReadLine());

            string encrypted = CaesarEncrypt(input, shift);
            Console.WriteLine($"Encrypted: {encrypted}");

            string decrypted = CaesarDecrypt(encrypted, shift);
            Console.WriteLine($"Decrypted: {decrypted}");

            Console.Write("Do you want to encrypt/decrypt another text? (y/n): ");
            string choice = Console.ReadLine().ToLower();

            if (choice != "y")
            {
                Console.Clear();
                Console.WriteLine("Exiting the program. Goodbye!");
                running = false;
            }
            else
            {
                Console.Clear();
            }
        }

        string CaesarEncrypt(string text, int shift)
        {
            char[] buffer = text.ToCharArray();
            for (int i = 0; i < buffer.Length; i++)
            {
                char c = buffer[i];
                if (char.IsLetter(c))
                {
                    char offset = char.IsUpper(c) ? 'A' : 'a';
                    buffer[i] = (char)(((c + shift - offset) % 26) + offset);
                }
            }
            return new string(buffer);
        }

        string CaesarDecrypt(string text, int shift)
        {
            return CaesarEncrypt(text, 26 - shift); // decryption is just reverse shift
        }
    }
}
