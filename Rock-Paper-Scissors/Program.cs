using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Rock_Paper_Scissors
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // for show stickers in console 
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            bool runs = true;
            while (runs)
            {
                Console.WriteLine("Please Write your choice: [r]ock or [p]aper or [s]cissors or [e]xit: ");
                string userChoice = Console.ReadLine().Trim().ToLower();
                if (userChoice == "e")
                {
                    runs = false;
                    continue;
                }
                else if (userChoice != "r" && userChoice != "p" && userChoice != "s")
                {
                    Console.WriteLine("invalid choice!");
                    continue;
                }
                Random random = new Random();
                int compChoice = random.Next(1, 4);
                switch (compChoice)
                {
                    case 1:
                        Console.WriteLine("Computer Choice is: (✊) rock");
                        break;
                    case 2:
                        Console.WriteLine("Computer Choice is: (✋) paper");
                        break;
                    case 3:
                        Console.WriteLine("Computer Choice is: (✌️) scissors");
                        break;
                }

                if ((userChoice == "r" && compChoice == 1) || (userChoice == "p" && compChoice == 2) || (userChoice == "s" && compChoice == 3))
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine();
                    Console.WriteLine("🤝 DRAW!");
                    Console.WriteLine();
                    Console.ResetColor();
                    Thread.Sleep(700);

                }
                else if ((userChoice == "r" && compChoice == 3) || (userChoice == "p" && compChoice == 1) || (userChoice == "s" && compChoice == 2))
                {

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine();
                    Console.WriteLine("🎉 YOU WIN! 🎉");
                    Console.WriteLine();
                    Console.ResetColor();
                    Thread.Sleep(700);

                }
                else if ((userChoice == "r" && compChoice == 2) || (userChoice == "p" && compChoice == 3) || (userChoice == "s" && compChoice == 1))
                {

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine();
                    Console.WriteLine("❌ YOU Lose! ❌");
                    Console.WriteLine();
                    Console.ResetColor();
                    Thread.Sleep(700);
                }
            }
        }
    }
}
