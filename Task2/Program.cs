/*
 Завдання 2
Напишіть програму, яка використовує один багатоадресатний делегат для
виклику кілька методів обробки текстових даних.
Створіть методи для підрахунку кількості голосних, приголосних і довжини рядка.
Створіть клієнтську функцію Client, яка приймає два параметри:
➢ делегат public delegate int TextDataProcessing (string text);
➢ рядок тексту (string text).
В середині функції викличте через делегат усі методи, які знаходяться в його
списку викликів.
У функції Main створіть об’єкт делегата TextDataProcessing та додайте до його
списку викликів три створені методи. Викличте функцію Client, передаючи їй через
параметри посилання на об’єкт делегата TextDataProcessing, а також рядок тексту.
 */

using System;
using System.Text;
namespace Delegate
{
    public delegate int TextDataProcessing(string text);

    class Class1
    {
        public static int Vowel(string text)
        {
            string vowels = "aeiouyAEIOUY";
            int count = 0;

            foreach (char c in text)
            {
                if (vowels.Contains(c))
                {
                    count++;
                }
            }
            return count;
        }

        public static int Consonant(string text)
        {
            string consonants = "bcdfghjklmnpqrstvwxyzBCDFGHJKLMNPQRSTVWXYZ";
            int count = 0;

            foreach (char c in text)
            {
                if (consonants.Contains(c))
                {
                    count++;
                }
            }
            return count;
        }

        public static int LengthOf(string text)
        {
            return text.Length;
        }

        public static void Client(TextDataProcessing processor, string text)
        {
            Console.WriteLine($"About text: \"{text}\"");

            foreach (TextDataProcessing item in processor.GetInvocationList())
            {
                int result = item(text);

                Console.WriteLine($"{item.Method.Name}: {result}");
            }
        }

        static void Main()
        {
            try
            {
                TextDataProcessing del = Vowel;
                del += Consonant;
                del += LengthOf;

                Client(del, "Hello World!");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }
    }
}