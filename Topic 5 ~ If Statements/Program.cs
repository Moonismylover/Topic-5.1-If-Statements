namespace Topic_5___If_Statements
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Topic 5 ~ If Statements";

            int people, cats, dogs;

            people = 30;
            cats = 30;
            dogs = 15;

            Console.WriteLine("People: " + people + " Dogs: " + dogs + " Cats: " + cats);

            if (people < cats)
            {
                Console.WriteLine("Too many cats! The word is doomed!");
            }

            if (people > cats)
            {
                Console.WriteLine("Not many cats! The word is saved!");
            }

            if (people == cats)
            {
                Console.WriteLine("People are cats!");
            }

            if (people < dogs)
            {
                Console.WriteLine("The world is drooled on!");
            }

            if (people > dogs)
            {
                Console.WriteLine("The world is dry!");
            }

            Console.WriteLine("Press ENTER to continue.");
            Console.ReadLine();
            Console.Clear();

            // Add 5 to dogs.
            dogs += 5;

            Console.WriteLine("People: " + people + " Dogs: " + dogs + " Cats: " + cats);


            if (people >= dogs)
            {
                Console.WriteLine("People are greater or equal to dogs.");
            }

            if (people <= dogs)
            {
                Console.WriteLine("People are less than or equal to dogs.");
            }

            if (people == dogs)
            {
                Console.WriteLine("People are dogs.");
            }

            /*
              What does the 'if' statement do to the code under it? 
              It sees which scenario is true and then executes the code for that scenario. 
              If one such scenario is not true, then it will skip the instructions fo that scenario and move on to the next one.
            */

            /*
              What is the purpose of curly braces '{}' in the 'if' statement?
              The curly brackets separate he code from the rest of the code and indicate that that code belongs to that scenario specifically.
            */


            string dinosaur;

            Console.WriteLine(" ");
            Console.WriteLine("What famous dinosaur has three large horns?");
            dinosaur = Console.ReadLine();

            if (dinosaur == "triceratops")
            {
                Console.WriteLine("You are correct!");
            }
            if (dinosaur != "triceratops")
            {
                Console.WriteLine("You are incorrect!");
            }
            /*
              .ToLower() is a method that converts all the characters in a string to lowercase.
              .ToUpper() is a method that converts all the characters in a string to uppercase.
            */

            Console.WriteLine(" ");
            Console.WriteLine("Press ENTER to continue.");  

            Console.ReadLine();
            Console.Clear();

            // Task 1

            Console.Title = "Task 1";

            string magicWord;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("What is the magic word? \nEnter here: ");
            Console.ForegroundColor = ConsoleColor.Red;
            magicWord = Console.ReadLine();
            Console.WriteLine(" "); 

            if (magicWord.ToUpper() == "PLEASE")
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("You're welcome!");
            }

            Console.WriteLine(" ");
            Console.WriteLine("Press ENTER to continue.");

            Console.ReadLine();
            Console.Clear();

            // Task 2

            Console.Title = "Task 2";

            int age;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("What is your age? \nEnter here: ");
            Console.ForegroundColor = ConsoleColor.Red;
            age = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(" ");

            if (age < 16)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("You can't drive! Sad!");
            }

            if (age < 18)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("You can't vote! Sad!");
            }

            if (age < 25)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("You can't rent a car! Sad!");
            }

            if (age >= 25)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("You can do anything that's legal! Congrats!");  
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(" ");
            Console.WriteLine("Press ENTER to continue.");

            Console.ReadLine();
            Console.Clear();

            // Task 3

            Console.Title = "Task 3";

            double temp;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("You are asked to enter the freezing temperature of water. \nEnter here: ");
            Console.ForegroundColor = ConsoleColor.Red;
            temp = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine(" ");
            Console.ForegroundColor = ConsoleColor.Green;

            if (temp == 0)
            {
                Console.WriteLine("Ahh yes! 0 degrees Celsius is correct!");
            }

            if (temp == 32)
            {
                Console.WriteLine("Ahh yes! 32 degrees Fahrenheit is correct!");
            }

            if (temp == 273)
            {
                Console.WriteLine("Ahh yes! 273 degrees Kelvin is correct!");
            }
            
            Console.WriteLine(" ");
            Console.WriteLine("Press ENTER to continue.");

            Console.ReadLine();
            Console.Clear();
        }
    }
}
