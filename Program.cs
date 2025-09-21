using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NumbersGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            do
            {
                // Program Loop
                Console.WriteLine("Välkommen till gissnings spelet. Välj en svårighetsgrad från 1-5.");
                int difficulty = Convert.ToInt32(Console.ReadLine());
                int[] difficulties = PickDifficulty(difficulty); // Calls the PickDifficulty method that assigns arrays values based on the difficulty chosen
                int guesses = difficulties[0]; // Amount of guesses
                int numberRange = difficulties[1]; // Range of numbers to guess from

                // Generate and set variables based on difficulty chosen
                Random random = new Random();
                int numberToGuess = random.Next(1, numberRange);
                Console.WriteLine($"DEBUG | Correct answer: {numberToGuess}  ");

                // Read the users input
                Console.WriteLine($"Välkommen! Jag tänker på ett nummer från 1-{numberRange}. Kan du gissa vilket? Du får {guesses} försök.");
                Play(numberToGuess, guesses);

            } while (Replay()); // Loops the game until a false value is returned from the Replay method    
        }

        static int[] PickDifficulty(int difficulty) // Method to pick the difficulty which returns an array with the chosen values
        {
            int[] difficulties = new int[2]; // Array that holds the values for the chosen difficulty, [0] being the amount of guesses, [1] being the range of numbers

            switch (difficulty)
            {
                case 1:
                    difficulties[0] = 5; // The amount of guesses the user gets
                    difficulties[1] = 20; //The range of numbers the user can guess from
                    break;
                case 2:
                    difficulties[0] = 5;
                    difficulties[1] = 25;
                    break;
                case 3:
                    difficulties[0] = 4;
                    difficulties[1] = 25;
                    break;
                case 4:
                    difficulties[0] = 4;
                    difficulties[1] = 30;
                    break;
                case 5:
                    difficulties[0] = 3;
                    difficulties[1] = 30;
                    break;
            }
            return difficulties; // Returns the array with the values set in the switch case
        }

        static void Play(int numberToGuess, int count) // Method to check the users guess against the correct number
        {
            // Assigning arrays with different replies if you guessed too high or too low
            string[] highReplies = new string[]
            {
                "Tyvärr, du gissade för högt!",
                "Synd, det var för högt!",
                "Sakta ner, du gissade för högt!",
                "Nästan! Gissa lite lägre nästa gång.",
                "Nära! Gissa lite lägre nästa gång."
            };

            string[] lowReplies = new string[]
            {
                "Tyvärr, du gissade för lågt",
                "Synd, det var för lågt!",
                "Sakta ner, du gissade för lågt!",
                "Nästan! Gissa lite högre nästa gång.",
                "Nära! Gissa lite högre nästa gång."
            };

            int guessCount = count; // The amount of guesses you have left

            // Console.WriteLine(number); // Debug that writes the correct number in the console
            for (int i = 0; i < count; i++)
            {
                // Randomly selects a reply from the arrays to pick from
                Random randomNew = new Random();
                var lowReply = lowReplies[randomNew.Next(0, 4)];
                var highReply = highReplies[randomNew.Next(0, 4)];
                guessCount--; // Decrease the amount of guesses by 1 after each loop

                //Console.WriteLine($"DEBUG | Checking amount of guesses: {guessCount}");
                int guess = Convert.ToInt32(Console.ReadLine());
                if (guess == numberToGuess) // If the guess is correct
                {
                    Console.WriteLine("Woohoo! Du klarade det!");
                    break;
                }
                else if (guessCount == 0) // If no guesses are left
                {
                    Console.WriteLine("Tyvärr, du har inga fler gissningar kvar!");
                    break;
                }
                else if (guess > numberToGuess) // If the guess is higher
                {
                    Console.Write($"{highReply} {guessCount} gissningar kvar.");
                    CheckDifference(guess, numberToGuess);
                }
                else if (guess < numberToGuess) // If the guess is lower
                {
                    Console.Write($"{lowReply} {guessCount} gissningar kvar.");
                    CheckDifference(guess, numberToGuess);
                }
            }
        }

        static bool Replay() // Method to allow the user to replay or exit the game
        {
            Console.WriteLine("Vill du spela igen? Skriv \"ja\" för att köra igen, tryck ENTER för att avsluta spelet.");
            string? choice = Console.ReadLine();

            if (choice == "ja")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        static void CheckDifference(int numberGuessed, int correctNumber) // Method to check how close the guess was to the correct number, and if within
        {
            int difference = numberGuessed - correctNumber;
            //Console.WriteLine($"DEBUG | Difference: {difference}");
            if (difference >= -5 && difference <= 5)
            {
                Console.WriteLine(" Det bränns! Du är väldigt nära!");
                //Console.WriteLine($"DEBUG | Difference: The difference is less than 5");
            }
            else if (difference >= -15 && difference <= 15)
            {
                Console.WriteLine(" Kallt! Du är väldigt långt ifrån!");
            }
        }
    }
}
