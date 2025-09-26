using System.Drawing;
using System.Net.Quic;
using System.Security.Cryptography.X509Certificates;

namespace PyramidBuilder
{
    internal class Program
    {
        //Louise Bladh, SUT25
        static void Main(string[] args)
        {
            bool play = true;
            //method to welcome the user
            Welcome();
            //while-loop as long as the user want´s to make new pyramids
            while (play)
            {
                //method to ask the user what character they want to use. Saves in a variable
                char charChoises = QuestionChar();
                //method to ask the user what color they want to use for the character. Saves in a variable
                string questionC = QuestionColor(charChoises);
                //method to ask the user about the height. Saves in a variable
                int height = ChoiceHeight();
                //method to change the color of the character, to the color the user wants. 
                ColorChoice(questionC);
                //clean the console
                Console.Clear();
                //method to build the pyramid. Input parameter = height, color and char
                Pyramid(height, questionC, charChoises);
                //get true or false to knew if the user want to play again
                play = QuestionNewPyramid();
            }
            //method to end the game
            End();
            //so the console does not close  
            Console.ReadKey();

        }
        static void Welcome()
        {
            //different colors on each word
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Välkommen");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write(" hit!");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write(" Du");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(" ska");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write(" få");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write(" bygga");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(" en");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write(" pyramid! \r\n");
            Console.ForegroundColor = ConsoleColor.White;
            
           //show the user one exampel
            Console.WriteLine();
            int test = 7;
            for (int i = 0; i < test; i++)
            {
                for (int j = 0; j < test - i - 1; j++)
                {
                    Console.Write(" ");
                }

                for (int k = 0; k < 2 * i + 1; k++)
                {
                    Console.Write("*");
                }

                Console.WriteLine();
            }
            //changes back to white color
            Console.ForegroundColor = ConsoleColor.White;
        }
        static char QuestionChar()
        {
            char charChoises;
            
            Console.WriteLine("\r\nVilket tecken vill DU använda? Skriv in ett tecken och tryck på enter:");
            //while-loop with wrong message if the user don´t write a character. If input is correct it saves in the variable 
            while (!char.TryParse(Console.ReadLine(), out charChoises))
            {
                Console.WriteLine("Skriv in ett tecken");
            }
            
            return charChoises;
        }
        static string QuestionColor(char charChoices)
        {
            Console.WriteLine("\r\nVilken färg vill DU använda på '" + charChoices + "'?\r\n");
            //while-loop to pick a color
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.White;
                //let the user chose colour and save in in a variable                 
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Grön?");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Röd?");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Blå?");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Skriv färgen och tryck på enter:");
                //save user input in a variable and ignore if it is space or different size 
                string? questionC = Console.ReadLine()?.Trim().ToLower();
                //if one of the choises is right, returns the word
                if (questionC == "grön" || questionC == "röd" || questionC == "blå")
                {
                    return questionC;   
                }
                Console.WriteLine("\r\nOgiltigt. Skriv in en färg");
            }            
            
        }
 
        static void ColorChoice(string questionC)
        {            
            //Switch-case for color-choice from method QuestionColor
            switch (questionC?.ToLower())
            {
                case "grön":
                    Console.ForegroundColor = ConsoleColor.Green;
                    break;
                case "röd":
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
                case "blå":
                    Console.ForegroundColor = ConsoleColor.Blue;
                    break;
            }
        }
        static bool QuestionNewPyramid()
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("\r\nVill du göra en ny pyramid? skriv 'ja' eller 'nej'");
                //save user input in a variable and ignore if it is space or different size
                string? answer = Console.ReadLine()?.Trim().ToLower();

                if (answer == "ja")
                {
                    Console.WriteLine("Roligt! Vi kör igen!");
                    return true;
                }
                else if (answer == "nej")
                {
                    Console.WriteLine("Synd.. Det som var så roligt. Välkommen tillbaka!");
                    return false;
                }
                Console.WriteLine("Ange enbart 'ja' eller 'nej'");
            }            
        }
        static int ChoiceHeight()
        {
            int height;
            //Ask user about the high of the pyramid
            Console.WriteLine("\r\nHur hög vill du att DIN pyramid ska vara? Skriv en siffra och tryck på enter:");
            //wrong messages if the users input is incorrect. If it´s correct the number saves in a variable
            while (!int.TryParse(Console.ReadLine(), out height))
            {
                Console.WriteLine("Ange endast siffror!");
            }

            return height;          
        }
        
        static void Pyramid(int height, string questionC, char charChoices)
        {           
            //Clean the console
            Console.Clear();
            //make the writeline white, because the colorchoice makes everything in this method the same color
            Console.ForegroundColor = ConsoleColor.White;
            //informes the user witch choise he did
            Console.WriteLine("Du valde en pyramid med " + height + " rader, i färgen "
                + questionC + " med tecknet '" + charChoices + "'! Snyggt! \r\n");
            
            //for-loop to make each line separated to a new line
            for (int i = 0; i < height; i++)
            {
                //determines the color based on the users choice
                ColorChoice(questionC);

                //The heigh - 0 - 1 is the space (next loop is height - 1 - 1)
                for (int j = 0; j < height - i - 1; j++)
                {
                    //print the space. Write insted of WriteLine to not chance line
                    Console.Write(" ");
                }

                //2 * i + 1 = number of character. i increases with 1 after each loop. Loop number 2 with character: 2 * 1 + 1 = 3 stars and so on.
                for (int k = 0; k < 2 * i + 1; k++)
                {
                    //print the character. Write insted of WriteLine to not chance line
                    Console.Write(charChoices);
                }
                //the characters don´t come after each other. They go down to a new line after each loop
                Console.WriteLine();
            }
        }
        
        static void End()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\r\nTack för att du deltog!");
        }
    }    
}
