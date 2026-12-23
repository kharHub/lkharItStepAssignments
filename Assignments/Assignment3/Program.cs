namespace Assignment3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region task1
            Console.WriteLine("Hello, World!");

            int[] arr1 = { 1, 2, 3 };
            int[] arr2 = { 4, 5, 6 };

            //ჩაშენებული Concat კლასით
            int[] arr3 = arr1.Concat(arr2).ToArray();
            foreach (int number in arr3)
            {
                Console.Write(number);
            }
            //შემიძლია for ციკლით
            int newLength = arr1.Length + arr2.Length;
            int[] arr4 = new int[newLength];
            for (int i = 0; i < newLength; i++)
            {
                if (i < arr1.Length)
                {
                    arr4[i] = arr1[i];
                }
                else
                {
                    arr4[i] = arr2[i - arr1.Length];
                }


            }
            Console.WriteLine();
            foreach (int number in arr4)
            {
                Console.Write(number);
            }

            Console.WriteLine();

            #endregion



            #region task2
            int[] nums = { 3, 5,-4, 8, 11, 1,-1, 6, 2, 2, 3, 1, 2, 1};
            //შეგვიძლია შევინახოთ უნიკალური წყვილები
            HashSet<int[]> resultset = new HashSet<int[]>();

            //შეგვიძლია შევინახოთ ყველა არსებული წყვილი
            Queue<int[]> allresults = new Queue<int[]>();

            bool isValid = false;
            int targetSum;
            Console.WriteLine("Please enter the target sum number: ");
            do {
                isValid = int.TryParse(Console.ReadLine(), out targetSum);
                if (!isValid) {
                    Console.WriteLine("It is invalid input, enter again:");
                }
            
            } while(!isValid);



            Console.WriteLine("now we will find all 2 number pairs  to get this target ");

            
            for (int i = 0; i<nums.Length; i++) {
                for (int j = i+1; j < nums.Length; j++) {
                    if (nums[i] + nums[j] == targetSum) {
                        int[] curr = { nums[i], nums[j] };
                        resultset.Add(curr);
                        allresults.Enqueue(curr);
                        Console.WriteLine($"this sum is {nums[i]} + {nums[j]} = {targetSum}");
                    }
                }
            }

            Console.WriteLine("unique pairs:");
            foreach (int[] i in resultset)
            {
                Console.WriteLine($"[{string.Join(", ", i)}]");
            }

            Console.WriteLine("All possible pairs:");
            foreach (int[] i in allresults) {
                Console.WriteLine($"[{string.Join(", ", i)}]");
            }

            #endregion


        }
    }
}
