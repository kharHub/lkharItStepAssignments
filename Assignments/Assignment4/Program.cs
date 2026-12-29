
namespace Assignment4
{
    internal class Program
    {


         #region 
        // Task1 პირველი დავალების ფუნქციები
        static double CalculateAverage(int a, int b, int c)
        {
            return (double)(a + b + c) / 3;
        }

        static string GetGrade(double average)
        {
            if (average >= 90)
                return "A";
            else if (average >= 80)
                return "B";
            else if (average >= 70)
                return "C";
            else if (average >= 60)
                return "D";
            else if (average >= 50)
                return "E";

            return "F";
        }

        static bool IsPassed(double average)
        {
            return average > 50;
        }


        #endregion
        static bool IsEven(int a) {
            return a % 2 == 0;
        }

        static bool IsPrime(int a)
        {

            for (int i = 2; i < a; i++)
            {
                if (a%i == 0) {
                    return false;
                }
            }
            return true;

        }

        static int CountDigits(int a) {

            int num = a;
            int count = 0;

            while (num != 0) {
                count++;
                num = num / 10;
            }
            return count;
        
        }

        static string ReverseNumber(int a) {
            int num = a;
            string revers = "";
            while (num != 0) {
                revers += num%10;
                num = num / 10;
            }
            return revers;
        
        }

        static bool IsPositive(int a) {
            return a > 0;
        }


        static void Main(string[] args)
        {


            #region task1
            bool IsValidScore(int score)
            {
                return score >= 0 && score <= 100;
            }

            int ReadScore(string subject)
            {
                int score;
                bool isValid;

                do
                {
                    Console.Write($"Enter {subject} score (0-100): ");

                    isValid = int.TryParse(Console.ReadLine(), out score)
                              && IsValidScore(score);

                    if (!isValid)
                    {
                        Console.WriteLine("Invalid score! Try again.");
                    }

                } while (!isValid);

                return score;
            }

            int pointA = ReadScore("First exam");
            int pointB = ReadScore("Second exam");
            int pointC = ReadScore("Third exam");

            double average = CalculateAverage(pointA, pointB, pointC);

            string grade = GetGrade(average);

            bool passed = IsPassed(average);

            Console.WriteLine($"Average score: {average}");
            Console.WriteLine($"Grade: {grade}");
            Console.WriteLine($"Status: {(passed ? "Passed" : "Failed")}");

            #endregion task1

            #region task2


            int number;
            bool isValidNumber = false;
            Console.WriteLine("Please enter eny number: ");
            do {
                isValidNumber = int.TryParse(Console.ReadLine(), out number);
                if (!isValidNumber) {
                    Console.WriteLine("It was incorrect please enter again: ");
                }
            
            } while (!isValidNumber);

            int count = CountDigits(number);
            string reversNumber = ReverseNumber(number);



            Console.WriteLine($"Number is {(IsEven(number) ? "Even" : "Odd")}");
            Console.WriteLine($"Number is {(IsPrime(number) ? "Prime" : "Not Prime")}");
            Console.WriteLine($"Number of digits: {count}");
            Console.WriteLine($"Reversed number: {reversNumber}");
            Console.WriteLine($"Number is {(IsPositive(number) ? "Positive" : "Negative or Zero")}");
            #endregion task2





        }



    }
}
