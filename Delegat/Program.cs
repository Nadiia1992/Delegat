/*
 Делегати. Практичні завдання.
Завдання 1
Створіть наступний набір методів:
➢ метод для відображення поточного часу;
➢ метод для відображення поточної дати;
➢ метод для відображення поточного дня тижня.
Створіть клієнтську функцію Client, яка приймає в якості параметра стандартний
делегат Action. В середині функції викличте через делегат переданий метод.
У функції Main тричі викличте функцію Client, послідовно передаючи їй посилання
на створені методи
 */

using System;

class Program
{

    public static void DateShow()
    {
        Console.WriteLine("Today is: " + DateTime.Now.ToShortDateString());
    }

    public static void TimeShow()
    {
        Console.WriteLine("Time is: " + DateTime.Now.ToLongTimeString());
    }

    public static void DayShow()
    {
        Console.WriteLine("Today is: " + DateTime.Now.DayOfWeek);
    }

    public static void Client(Action method)
    {
        method();
    }

    static void Main()
    {
        try
        {
            Client(DateShow);
            Client(TimeShow);
            Client(DayShow);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
    }