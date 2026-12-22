namespace Assignment2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            
            #region 

            int num;
            bool isValid = false;

            do {
                Console.WriteLine("Please enter the number:");
                isValid = int.TryParse(Console.ReadLine(),out num);

            } while(!isValid);

            for (int i = 0; i <= num; i++ ) {
                int multiply = num * i;
                Console.WriteLine($"{num} * {i} = {multiply}");
            }
            #endregion
            


            int num1;
            bool isValid1 = false;

            do
            {
                Console.WriteLine("Please enter the number:");
                isValid1 = int.TryParse(Console.ReadLine(), out num1);

            } while (!isValid1);


            int sum = 0;
            for (int i = 0; i < num1; i+=2) {

                sum += i;
            
            }

            Console.WriteLine($"The sum of all even numbers from 0 to {num1} is {sum}");



            #region 
            // დავამატე რიცხვების დიაპაზონი და მინიშნებები, რათა მომხმარებელს შემთხვევითი რიცხვის გამოცნობა გაუადვილდეს.
            Random random = new Random();
            int randomNumber = random.Next(0, 101);

            int number;
            bool isValid2;

            do
            {
                Console.Write("Please enter a number between 0 and 100: ");

                isValid2 = int.TryParse(Console.ReadLine(), out number);

                if (!isValid2)
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                }
                else if (number < 0 || number > 100)
                {
                    Console.WriteLine("Number must be between 0 and 100.");
                }
                else if (number < randomNumber)
                {
                    Console.WriteLine("Too low! Try again.");
                }
                else if (number > randomNumber)
                {
                    Console.WriteLine("Too high! Try again.");
                }

            } while (!isValid2 || number != randomNumber);

            Console.WriteLine("Congratulations! You guessed the correct number!");

            #endregion


        }
    }
}
