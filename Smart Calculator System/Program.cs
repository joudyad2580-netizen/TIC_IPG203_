using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Calculator_System
{
    class Program
    {
        public delegate void Result_NUM(string message);
        public static event Result_NUM Resultt;

        static void Main(string[] args)
        {
            Resultt += Message;

            Console.WriteLine(" Welcome Calculator ");
            Console.WriteLine(" Enter first number : ");
            double x = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine(" Enter second number : ");
            double y = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Choose operation :");
            Console.WriteLine("+");
            Console.WriteLine("-");
            Console.WriteLine("*");
            Console.WriteLine("/");
            string choice = Console.ReadLine();       
            Operation op = null;

            switch (choice)
            {
                case "+":
                    op = new Addition();
                    break;
                case "-":
                    op = new Subtraction();
                    break;
                case "*":
                    op = new Multiplication();
                    break;
                case "/":
                    op = new Division();
                    break;
                default:
                    Console.WriteLine(" Impossible !!! ");
                    return;
            }

            List<Operation> operations = new List<Operation>();
            operations.Add(op);

            foreach (Operation oper in operations)
            {
                double result = oper.Calculate(x,y);
                Console.WriteLine("Result :" + result);  
                
                if (result > 100)
                {
                    Resultt("Result is greater than 100");
                }
            }
        }
             static void Message (string message)
             {
                Console.WriteLine(message); 
             }
    }
}
