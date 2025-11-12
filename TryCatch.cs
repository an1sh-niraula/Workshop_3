//using System;

//namespace Workshop_3
//{
//    public class ExceptionHandlingDemo
//    {
        
//        public void ConvertToInteger()
//        {
//            try
//            {
//                Console.Write("Enter a number: ");
//                string input = Console.ReadLine();
//                int number = Convert.ToInt32(input);
//                Console.WriteLine("Converted number: " + number);
//            }
//            catch (FormatException)
//            {
//                Console.WriteLine("Invalid number format");
//            }
//            finally
//            {
//                Console.WriteLine("Program Executed");
//            }
//        }

        
//        public void PasswordCheck()
//        {
//            try
//            {
//                Console.Write("\nEnter your password: ");
//                string password = Console.ReadLine();

//                if (password.Length < 6)
//                {
                   
//                    throw new Exception("Password must be at least 6 characters.");
//                }
//                else
//                {
//                    Console.WriteLine("Password satisfied the requirement");
//                }
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine(ex.Message);
//            }
//        }
//    }
//}
