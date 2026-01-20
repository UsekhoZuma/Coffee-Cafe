
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryCheckout
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Console Coffee Shop! \n");
            Console.WriteLine("Please select an option: ");
            Console.WriteLine("1. Coffee \n2. Cappucino \n3. Latte \n4. Close Order");

            Console.Write("Your Choice: ");
            string sChoice = Console.ReadLine();//Store user input as a string
            int iChoice = 0;
            int iCount = 0;
            string sOrders = "";

            string[] arrayOrders = new string[10]; //An array with a length of 10 to strore the orders

            while (iChoice != 4)
            {
                while (!int.TryParse(sChoice, out iChoice) || iChoice <= 0 || iChoice > 4)//Validate user input
                {
                    Console.WriteLine("\nInvalid choice. Please enter 1, 2, 3 or 4.");//Prompt the user

                    Console.WriteLine("Please select an option: ");
                    Console.WriteLine("1. Coffee \n2. Cappucino \n3. Latte \n4. Close Order");

                    Console.Write("Your Choice: ");//Make sure user enters correct values
                    sChoice = Console.ReadLine();
                }

                if (iChoice > 0 || iChoice < 4)//When user enters the correct value
                {
                    switch(iChoice)
                    {
                        case 1: //Add Coffee to the list of orders
                            arrayOrders[iCount] = "Coffee";
                            iCount++;
                            break;

                        case 2: //Add Cappucino to the list of orders
                            arrayOrders[iCount] = "Cappucino";
                            iCount++;
                            break;

                        case 3:  //Add Cappucino to the list of order
                            arrayOrders[iCount] = "Latte";
                            iCount++;
                            break;
                    }

                    Console.Write("Your Choice: ");
                    sChoice = Console.ReadLine();
                    int.TryParse(sChoice, out iChoice);//Validate user input again
                }

                if (iCount == 10)
                {
                    iChoice = 4;
                }

            }//While loop

            for(int i = 0; i < iCount; i++)
            {
                sOrders += String.Format("{0}. {1}\n", i+1, arrayOrders[i]);
            }//Loop the array and add orders using their array index

            Console.Clear(); //Clear the terminal
            Console.WriteLine("===Your Order Summary===");
            Console.WriteLine(sOrders);//Print out orders

            Console.WriteLine("\nThank your for ordering with Console Coffee Shop. Have a great day!");
            Console.ReadKey();//Keep terminal open till user closes it
        }
    }
}
