//using System;

//namespace Workshop_3
//{
//    public class LoopOperations
//    {
        
//        public void SumUsingForLoop()
//        {
//            Console.Write("Enter a number (N): ");
//            int N = Convert.ToInt32(Console.ReadLine());
//            int sum = 0;

//            for (int i = 1; i <= N; i++)
//            {
//                sum += i;
//            }

//            Console.WriteLine($"The sum from 1 to {N} is: {sum}");
//        }

        
//        public void PrintNumbersUsingWhile()
//        {
//            int i = 1;
//            Console.WriteLine("\nNumbers from 1 to 20 (skip multiples of 4, stop at 15):");

//            while (i <= 20)
//            {
//                if (i == 15)
//                    break;

//                if (i % 4 == 0)
//                {
//                    i++;
//                    continue;
//                }

//                Console.WriteLine(i);
//                i++;
//            }
//        }

        
//        public void SumArrayUsingForeach()
//        {
//            int[] numbers = { 5, 10, 15, 20, 25 };
//            int sum = 0;

//            foreach (int num in numbers)
//            {
//                sum += num;
//            }

//            Console.WriteLine($"\nSum of array elements: {sum}");
//        }
//    }
//}
