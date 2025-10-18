using Abstraction.NewFolder;
using Abstraction.q3;
using System.ComponentModel;

namespace Abstraction
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region q1
            ///*1.	Define 3D Point Class and the basic Constructors (use chaining in constructors).
            //2.	Override the ToString Function to produce this output:
            //Point3D P = new Point3D (10,10,10);
            //Console. WriteLine (P. ToString( ));
            //Output: “Point Coordinates: (10, 10, 10)”.
            //3.	Read from the User the Coordinates for 2 points P1, P2 (Check the input using try Pares, Parse, Convert).
            //4.	Try to use  ==
            //If (P1 == P2)   Does it work properly? 
            //5.	Define an array of points and sort this array based on X & Y coordinates.
            //6.	Implement ICloneable interface to be able to clone the object.
            //*/



            //int x1;
            //bool isparsed;
            //do
            //{
            //    Console.WriteLine("Enter the value of x1 : ");
            //    isparsed = int.TryParse(Console.ReadLine(), out x1);

            //} while (!isparsed);

            //Console.WriteLine(" Enter the value of y1 : ");
            //int y1 = Convert.ToInt32(Console.ReadLine());


            //Console.WriteLine("Enter the value of z1 : ");

            //int z1 = int.Parse(Console.ReadLine());



            //Point p1 = new Point(x1, y1, z1);

            //int x2;

            //do
            //{
            //    Console.WriteLine("Enter the value of x2 : ");
            //    isparsed = int.TryParse(Console.ReadLine(), out x2);

            //} while (!isparsed);

            //Console.WriteLine(" Enter the value of y2 : ");
            //int y2 = Convert.ToInt32(Console.ReadLine());


            //Console.WriteLine("Enter the value of z2 : ");

            //int z2 = int.Parse(Console.ReadLine());



            //Point p2 = new Point(x2, y2, z2);

            //if (p1 == p2) Console.WriteLine("it works "); //not working  
            //else Console.WriteLine("not working ");

            //Point[] points = new Point[3];
            //points[0] = p1;
            //points[1] = p2;
            //points[2] = new Point(5, 10, 15);

            //Array.Sort(points);
            //foreach (var point in points) Console.WriteLine(point);

            //p2=(Point)p1.Clone();
            //Console.WriteLine(p2);

            #endregion

            #region q2
            /*
                         Define Class Maths that has four methods:
            ●	Add()
            ●	Subtract()
            ●	Multiply()
            ●	Divide()
            Each of them takes two parameters. Call each method in Main ().
            NOTE : Modify the program so that you do not have to create an instance of class to call the four methods.
            */



            //Console.WriteLine("Enter two number to perform opreations ");
            //int first;
            //bool isparsed;
            //do
            //{
            //    Console.WriteLine("Enter first number :");
            //    isparsed= int.TryParse(Console.ReadLine(), out first);

            //} while (!isparsed);
            //int second;
            //do
            //{
            //    Console.WriteLine("Enter first number :");
            //    isparsed = int.TryParse(Console.ReadLine(), out second);

            //} while (!isparsed);

            //Console.WriteLine($"Sum of two number is :{Maths.add(first, second)}"); 
            //Console.WriteLine($"Subtract of two number is :{Maths.subtract(first, second)}");
            //Console.WriteLine($"Multiply of two number is :{Maths.multiply(first, second)}"); 
            //Console.WriteLine($"Divide of two number is :{Maths.divide(first, second)}"); 




            #endregion


            #region q3
            /*Third Project:
            You are tasked with designing a system for an e-commerce platform that calculates discounts for different types of users and products.
            This system should utilize abstraction and include the following parts:
            Part 1: Abstract Discount Class
            Create an abstract class Discount with:
            o	An abstract method CalculateDiscount(decimal price, int quantity) that returns the discount amount based on the original price and quantity.
            o	A Name property to store the type of discount.

            Part 2: Specific Discounts
            Implement the following concrete discount classes:
            o	PercentageDiscount:
            ▪	Accepts a percentage (e.g., 10%).
            ▪	Formula: Discount Amount=Price×Quantity×(Percentage/100)
            o	FlatDiscount:
            ▪	Accepts a fixed amount to be deducted (e.g., $50).
            ▪	Formula: Discount Amount=Flat Amount×min(Quantity,1)
            o	BuyOneGetOneDiscount:
            ▪	Applies a 50% discount if the quantity is greater than 1.
            ▪	Formula: Discount Amount=(Price/2)×(Quantity÷2)




            Part 3: Discount Applicability
            Create an abstract class User with:
            o	A Name property to store the user name.
            o	An abstract method GetDiscount() that returns a Discount object.
            Implement the following specific user types:
            o	RegularUser: Applies a PercentageDiscount of 5%.
            o	PremiumUser: Applies a FlatDiscount of $100.
            o	GuestUser: No discount is applied

            Part 4: Integration
            Write a program that:
            o	Ask  the user to input their type (Regular, Premium, or Guest).
            o	Allows the user to input product details (price and quantity).
            o	Calculates and displays the total discount and final price after applying the appropriate discount.



            */

            //Console.WriteLine("Enter your type( Regular, Premium, or Guest)");

            //string? UserType=Console.ReadLine();

            //decimal Price;
            //int Quantity;
            //bool isparsed;

            //do
            //{
            //    Console.WriteLine("Please enter price");
            //    isparsed=decimal.TryParse(Console.ReadLine(), out Price);

            //} while (!isparsed);

            //do
            //{
            //    Console.WriteLine("Please enter quantity");
            //    isparsed = int.TryParse(Console.ReadLine(), out Quantity);

            //} while (!isparsed);

            //User user;

            //if (UserType.ToLower()== "regular")
            //{
            //     user = new RegularUser {UserName ="Regular User" };
               


            
            //}else if (UserType.ToLower()== "premium") 
            //{
            //    user = new PremiumUser { UserName = "Premium User" };
            //}
            //else
            //{
            //    user = new GuestUser { UserName = "Guest User" };

            //}
            

            //Discount discount = user.GetDiscount();

            //decimal TotalDiscount = discount.CalculateDiscount(Price,Quantity);
            //decimal FinalPrice = (Price*Quantity) - TotalDiscount;

            //Console.WriteLine($"Hello : {user.UserName}");
            //Console.WriteLine($"Discount Type is : {discount.Name} ");
            //Console.WriteLine($"Discount Amount is :{TotalDiscount} ");
            //Console.WriteLine($"Final Price is : {FinalPrice}");












            #endregion



        }
    }
}
