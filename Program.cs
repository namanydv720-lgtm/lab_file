using System;

class Program {
    public static void Main()
    {
        string str = Console.ReadLine().ToLower(); 
        foreach(char ch in str)
        {
            switch(ch)
            {
                case 'a': Console.Write("2 "); break;
                case 'b': Console.Write("22 "); break;
                case 'c': Console.Write("222 "); break;

                case 'd': Console.Write("3 "); break;
                case 'e': Console.Write("33 "); break;
                case 'f': Console.Write("333 "); break;

                case 'g': Console.Write("4 "); break;
                case 'h': Console.Write("44 "); break;
                case 'i': Console.Write("444 "); break;

                case 'j': Console.Write("5 "); break;
                case 'k': Console.Write("55 "); break;
                case 'l': Console.Write("555 "); break;

                case 'm': Console.Write("6 "); break;
                case 'n': Console.Write("66 "); break;
                case 'o': Console.Write("666 "); break;

                case 'p': Console.Write("7 "); break;
                case 'q': Console.Write("77 "); break;
                case 'r': Console.Write("777 "); break;
                case 's': Console.Write("7777 "); break;

                case 't': Console.Write("8 "); break;
                case 'u': Console.Write("88 "); break;
                case 'v': Console.Write("888 "); break;

                case 'w': Console.Write("9 "); break;
                case 'x': Console.Write("99 "); break;
                case 'y': Console.Write("999 "); break;
                case 'z': Console.Write("9999 "); break;

                case ' ': Console.Write("0 "); break;
            }
        }
    }
}