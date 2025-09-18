namespace Gissa_talet
{
    internal class Program
    {
        static void Main(string[] args) //Start main menu
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Välkommen till gissa talet!");
                Console.WriteLine("Välj ett alternativ 1-3");
                Console.WriteLine("1. Spela");
                Console.WriteLine("2. Avsluta");
                try
                {
                    int MenuChoice = int.Parse(Console.ReadLine());
                    if (MenuChoice == 1)
                    {
                        GissaTalet(); //Start the game
                    }

                    else if (MenuChoice == 2) //Quit
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Försök igen");
                    }
                }
                catch //Catch for string input in int (Menu)
                {
                    Console.WriteLine("Fel input");
                }
            }




            static void GissaTalet()
            {
                //WIP - Start
                /*int difOne = 11;
                if (difTwo != 0)
                {
                    difOne = difTwo;
                }*/
                //WIP - End
                //Collect pre-game values (Answer, lives counter & round counter) - Start.
                int difTwo = Difficulty();
                Random rnd = new Random();
                int answ = rnd.Next(1, difTwo);
                int lives = 4;
                int round = 1;
                //Collect pre-game values - End.

                Console.Clear();
                //Console.WriteLine(answ); //Bug test for answ.

                //Start of game
                while (true)
                {
                    Console.WriteLine($"Det är nu runda {round}");
                    Console.WriteLine("Välkommen! Jag tänker på ett nummer. Kan du gissa vilket? Du får fem försök.");
                    Console.WriteLine($"Skriv ett nummer mellan 1 & {difTwo - 1}");
                    try
                    {
                        int guess = int.Parse(Console.ReadLine());
                        if (lives == 0) //If you run out of lives - start
                        {
                            Console.WriteLine("Tyvärr du lyckades inte gissa talet på fem försök!");
                            Console.WriteLine($"Talet var: {answ}");
                            Console.WriteLine("Tryck på valfri knapp för att fortsätta");
                            Console.ReadKey();
                            break;
                        } //End

                        else if (guess == answ) //Correct guess - Start
                        {
                            Console.WriteLine("Woohoo! Du gjorde det");
                            Console.WriteLine($"Svaret var {answ}");
                            Console.WriteLine("Tryck på valfri knapp för att fortsätta");
                            Console.ReadKey();
                            break;
                        } //End

                        //Hot (+/-3 from answer) - Start
                        else if (guess >= answ + 1 && guess <= answ + 3 || guess <= answ - 1 && guess >= answ - 3)
                        {
                            Console.WriteLine("du är nära");
                            if (guess < answ)
                            {
                                Console.WriteLine("Tyvärr du gissade för lågt!");
                                lives--;
                                round++;

                            }
                            else if (guess > answ)
                            {
                                Console.WriteLine("Tyvärr du gissade för högt!");
                                lives--;
                                round++;
                            }
                        } //End

                        else if (guess > 20) //If guess is bigger than 20 or smaller than 0 (failsafe) - Start
                        {
                            Console.WriteLine("För högt tal");
                        }
                        else if (guess <= 0)
                        {
                            Console.WriteLine("Inga nummer under 1");
                        }//End.

                        else if (guess < answ) //If the guess is smaller than the answer - Start
                        {
                            Console.WriteLine("Tyvärr du gissade för lågt!");
                            lives--;
                            round++;

                        } //End

                        else if (guess > answ) //If the guess is larger than the answer - Start
                        {
                            Console.WriteLine("Tyvärr du gissade för högt!");
                            lives--;
                            round++;
                        } //End

                    }
                    catch //Catch for string input in int (Game)
                    {
                        Console.WriteLine("Fel input, försök igen!");
                    }
                }
            }//End of game


            static int Difficulty() //Difficulty menu - Start
            {
                int difGuess = 0;
                Console.WriteLine("Välj svårighetsgrad:");
                Console.WriteLine("1. Lätt (1-5)");
                Console.WriteLine("2. Standard (1-10)");
                Console.WriteLine("3. Svår (1-20)");
                try
                {
                    int difChoice = int.Parse(Console.ReadLine());
                    if (difChoice == 1) //Choice for Easy mode
                    {
                        difGuess = 6;
                    }

                    else if (difChoice == 2) //Choice for Normal mode
                    {
                        difGuess = 11;
                    }

                    else if (difChoice == 3) //Choice for Hard mode
                    {
                        difGuess = 21;
                    }
                }
                catch //Catch for string input in int (Difficulty menu)
                {
                    Console.WriteLine("Fel input");
                }

                return (difGuess);
            } //Difficulty menu - End

        }
    }
}
