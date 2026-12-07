using System;
using System.Collections.Generic;

namespace Brackets
{
    class Program
    {
        static void Main()
        {
            Console.Write("Введите текст: ");
            string text = Console.ReadLine();

            if (CheckBrackets(text))
                Console.WriteLine("Баланс скобок правильный");
            else
                Console.WriteLine("Ошибка в балансе скобок");
        }

        static bool CheckBrackets(string text)
        {
            Stack<char> stack = new Stack<char>();

            foreach (char c in text)
            {
                if (c == '(' || c == '[' || c == '{')
                {
                    stack.Push(c);
                }
                else if (c == ')' || c == ']' || c == '}')
                {
                    if (stack.Count == 0)
                        return false;

                    char top = stack.Pop();

                    if (c == ')' && top != '(')
                        return false;
                    if (c == ']' && top != '[')
                        return false;
                    if (c == '}' && top != '{')
                        return false;
                }
            }

            return stack.Count == 0;
        }
    }
}