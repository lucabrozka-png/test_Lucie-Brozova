using System;
using System.Threading;

namespace GitAdventure
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();
            Console.WriteLine("=== The Great Git Authentication Adventure ===");
            Console.WriteLine("You are a junior developer on your first day.");
            Console.WriteLine("Your boss wants you to push your changes to GitHub.");
            Console.WriteLine("Press ENTER to start...");
            Console.ReadLine();

            Stage1();
        }

        static void Stage1()
        {
            Console.Clear();
            Console.WriteLine("--- STAGE 1: The Missing Tool ---");
            Console.WriteLine("You type 'git push' in your terminal.");
            Console.WriteLine("Error: 'git' is not recognized as an internal or external command.");
            Console.WriteLine("\nWhat do you do?");
            Console.WriteLine("1. Cry in the bathroom.");
            Console.WriteLine("2. Go to git-scm.com and install Git.");
            Console.WriteLine("3. Ask a senior developer to do it for you.");

            string choice = GetChoice("1", "2", "3");

            if (choice == "1")
            {
                GameOver("You cried for 3 hours. You were fired.");
            }
            else if (choice == "3")
            {
                GameOver("The senior developer sighed, told you to read the docs, and ignored you. You failed.");
            }
            else
            {
                Console.WriteLine("\nGood job! You downloaded and clicked 'Next' 15 times.");
                Console.WriteLine("Git is now installed.");
                Console.WriteLine("Press ENTER to continue...");
                Console.ReadLine();
                Stage2();
            }
        }

        static void Stage2()
        {
            Console.Clear();
            Console.WriteLine("--- STAGE 2: The Push ---");
            Console.WriteLine("You commit your code and type 'git push'.");
            Console.WriteLine("Terminal asks for your username and password.");
            Console.WriteLine("You type your GitHub password.");
            Console.WriteLine("Error: Support for password authentication was removed. Please use a personal access token.");
            Console.WriteLine("\nWhat do you do?");
            Console.WriteLine("1. Try the password again, but type it harder.");
            Console.WriteLine("2. Generate an SSH Key instead.");
            Console.WriteLine("3. Go to GitHub Developer Settings and create a Personal Access Token (PAT).");

            string choice = GetChoice("1", "2", "3");

            if (choice == "1")
            {
                GameOver("GitHub servers felt your aggressive typing but still rejected you. Access denied.");
            }
            else if (choice == "2")
            {
                Console.WriteLine("\nYou generate an SSH key using 'ssh-keygen'.");
                Console.WriteLine("You copy the public key and add it to GitHub.");
                Console.WriteLine("You change the remote URL to git@github.com...");
                Console.WriteLine("Press ENTER to continue...");
                Console.ReadLine();
                Win();
            }
            else
            {
                Console.WriteLine("\nYou navigate the maze of GitHub settings, generate a PAT, and save it securely.");
                Console.WriteLine("You paste the PAT into the password prompt.");
                Console.WriteLine("Press ENTER to continue...");
                Console.ReadLine();
                Win();
            }
        }

        static void Win()
        {
            Console.Clear();
            Console.WriteLine("=== SUCCESS ===");
            Console.WriteLine("Writing objects: 100% (3/3), 285 bytes | 285.00 KiB/s, done.");
            Console.WriteLine("Total 3 (delta 0), reused 0 (delta 0)");
            Console.WriteLine("To https://github.com/company/project.git");
            Console.WriteLine("   1234abc..6789def  main -> main");
            Console.WriteLine("\nYou did it! The code is pushed. Your job is safe.");
            Console.WriteLine("\nCongratulations on beating The Great Git Authentication Adventure!");
        }

        static void GameOver(string reason)
        {
            Console.WriteLine("\n=== GAME OVER ===");
            Console.WriteLine(reason);
            Console.WriteLine("Try again next time.");
        }

        static string GetChoice(params string[] validChoices)
        {
            while (true)
            {
                Console.Write("\nEnter choice: ");
                string input = Console.ReadLine()?.Trim() ?? "";
                foreach (var valid in validChoices)
                {
                    if (input == valid) return valid;
                }
                Console.WriteLine("Invalid choice. Try again.");
            }
        }
    }
}
