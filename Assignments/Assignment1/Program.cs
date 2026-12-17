namespace Assignment1
{
    internal class Program
    {
        static void Main(string[] args)
        {

           
            #region
            Console.Write("Enter your age: ");

            bool isValidAge = int.TryParse(Console.ReadLine(), out int age);

            if (!isValidAge || age <= 0)
            {
                Console.WriteLine("Wrong input");
            }
            else if (age < 18)
            {
                Console.WriteLine("Sorry, you cannot vote");
            }
            else
            {
                Console.WriteLine("You can vote");
            }

            #endregion



            #region

            Console.WriteLine("Enter three number");

            int a, b, c;
            bool isValidNumA = int.TryParse(Console.ReadLine(),out a);
            bool isValidNumB = int.TryParse(Console.ReadLine(), out b);
            bool isValidNumC = int.TryParse(Console.ReadLine(),out c);

            if (!isValidNumA || !isValidNumB || !isValidNumC)
            {
                Console.WriteLine("invalid input");
                return;
            }


            int maxValue = a;

            if (b > maxValue)
            {
                maxValue = b;
            }

            if (c > maxValue)
            {
                maxValue = c;
            }

            Console.WriteLine($"Max value is {maxValue}");

            #endregion



            #region

            Console.WriteLine("Enter two numbers:");

            bool isValidD = int.TryParse(Console.ReadLine(), out int d);
            bool isValidF = int.TryParse(Console.ReadLine(), out int f);

            if (!isValidD || !isValidF)
            {
                Console.WriteLine("Invalid input");
                return;
            }

            int result = d + f;

            if (d == f)
            {
                result *= 3;
            }

            Console.WriteLine(result);


            #endregion




        }
    }
}
