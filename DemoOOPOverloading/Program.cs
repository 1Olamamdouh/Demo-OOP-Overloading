using DemoOOPOverloading.Overloading;
using System.Xml.Schema;

namespace DemoOOPOverloading
{
    internal class Program
    {

        //static int SumTwoNumber(int x, int y)
        //{
        //    return x + y;
        //}


       // static int SumNumber(int x, int y)
       // {
       //     return x + y;
       // }
       // static int SumNumber(int x, int y, int z)
       // {
       //     return x + y + z;
       // }

       //static double SumNumber(double x, int y)
       // {
       //     return x + y;
       // }

       // static double SumNumber(double x, double y, double z)
       // {
       //     return (double)x + (double)y + (double)z;
       // }
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");

            //int a = 20;
            //int b = 20;
            //int result = SumTwoNumber(a, b);
            //Console.WriteLine(result);


            #region Overloading 

            //int a = 10;
            //int b = 10;
            //int c = 40;
            //int result01 = SumNumber(a, c); 
            //int result =  SumNumber(a, b, c);
            //Console.WriteLine(result01);
            //Console.WriteLine(result);

            //double a = 1;
            //double b = 2;
            //double c = 3;

            //double result = SumNumber(a, b, c);
            //Console.WriteLine(result);

            //double result = SumNumber(2.5, 1); // int + double
            //Console.WriteLine(result); // 3.5


            //OverloadingClass C1 = new OverloadingClass()
            //{

            //    Real = 10,
            //    Imaginary = 20


            //};


            #region BINARY OPERATORS

            //Binary Addition Operators  (+)

            //OverloadingClass C2 = new OverloadingClass()
            //{ Imaginary= 30, Real = 40 };
            //OverloadingClass C3 = new OverloadingClass()
            //{ Imaginary = 50, Real = 60 };
            //OverloadingClass c = C2 + C3;
            //Console.WriteLine(c); // Real: 100, Imaginary: 80


            //Binary Subtraction Operators (-)
            //OverloadingClass C2 = new OverloadingClass()
            //{ Imaginary = 30, Real = 40 };
            //OverloadingClass C3 = new OverloadingClass()
            //{ Imaginary = 50, Real = 60 };
            //OverloadingClass c = C3 - C2;
            //Console.WriteLine(c); // Real: 20, Imaginary: 20

            //Binary Multiplication Operators (*)
            //OverloadingClass C2 = new OverloadingClass()
            //{ Imaginary = 3, Real = 4 };
            //OverloadingClass C3 = new OverloadingClass()
            //{ Imaginary = 5, Real = 6 };
            //OverloadingClass c = C2 * C3;
            //Console.WriteLine(c); // Real: -18, Imaginary: 38





            #endregion

            #region unary operators 
            ///unary plus (+)
            //int x = 10;
            //int y = x;
            //Console.WriteLine(y); // 10

            ///unary minus 
            //int x = 5;
            //int y = -x;
            //Console.WriteLine(y);

            //Unary Increment (++)
            //int x = 5;
            //Console.WriteLine(++x); // 6
            //Console.WriteLine(x++);//6
            //Console.WriteLine(x); // 7


            //unary Decrement (--)
            //int x = 5;
            //Console.WriteLine(--x); // 4
            //Console.WriteLine(x--); // 4
            //Console.WriteLine(x); // 3

            //unary Logical Negation (!)
            // bool isTrue = true;
            // Console.WriteLine(!isTrue); // false
            //Console.WriteLine(!!isTrue); // true


            #endregion





            #region Relational Operator OverLoading
            //relational operator overloading  
            //OverloadingClass C2 = new OverloadingClass()
            //{ Imaginary = 30, Real = 40 };

            //OverloadingClass C3 = new OverloadingClass()
            //{ Imaginary = 50, Real = 60 };

            //if (C2 > C3)
            //    Console.WriteLine("C2 es mayor que C3");
            //else if (C2 < C3)
            //    Console.WriteLine("C3 es mayor que C2");
            //else
            //    Console.WriteLine("C2 es igual que C3");


            #endregion

            #region Casting Operator Overloading

            //1-IMPLICIT CASTING OPERATOR OVERLOADING
            //The transformation is done by the dynamic compiler.
            //It is used when switching from a small item to a large one.

            //int x = 5;
            //double y = x; // implicit casting from int to double
            //Console.WriteLine(y);



            //2-EXPLICIT CASTING OPERATOR OVERLOADING
            //The conversion is done manually.
            //It is used when switching from a large item to a small one.
            // It may cause data loss.

            //double a = 9.78;
            //int b = (int)a; // explicit casting from double to int
            //Console.WriteLine(b);


            #endregion



            #endregion


        }
    }
}
