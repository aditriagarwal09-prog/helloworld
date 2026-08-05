// .Net Framework Lab Assignment – 1

// 1. Write a C# program to input a student's Name, Roll Number, and Marks. Display the entered
// details in a formatted manner.


class Program
{
    static void Main()
    {
        string name;
        int rollNo;
        float marks;

        Console.Write("Enter Name: ");
        name = Console.ReadLine();

        Console.Write("Enter Roll Number: ");
        rollNo = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Marks: ");
        marks = Convert.ToSingle(Console.ReadLine());

        Console.WriteLine("\n----- Student Details -----");
        Console.WriteLine("Name       : " + name);
        Console.WriteLine("Roll No.   : " + rollNo);
        Console.WriteLine("Marks      : " + marks);
    }
}

// 2. Write a C# program to input two numbers and display their sum, difference, product,
// quotient, and remainder.

using System;

class Program
{
    static void Main()
    {
        int a, b;

        Console.Write("Enter First Number: ");
        a = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Second Number: ");
        b = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Sum = " + (a + b));
        Console.WriteLine("Difference = " + (a - b));
        Console.WriteLine("Product = " + (a * b));
        Console.WriteLine("Quotient = " + (a / b));
        Console.WriteLine("Remainder = " + (a % b));
    }
}

// 3. Write a C# program to input a number and determine whether it is positive, negative, or zero
// using an if-else statement.

using System;

class Program
{
    static void Main()
    {
        int num;

        Console.Write("Enter Number: ");
        num = Convert.ToInt32(Console.ReadLine());

        if (num > 0)
            Console.WriteLine("Positive Number");
        else if (num < 0)
            Console.WriteLine("Negative Number");
        else
            Console.WriteLine("Zero");
    }
}

// 4. Write a C# program to input a student's marks (0–100) and display the grade according to
// the following criteria: 91–100: O, 81–90: A+, 71–80: A, 61–70: B+, 51–60: B, below 50: Fail.

using System;

class Program
{
    static void Main()
    {
        int marks;

        Console.Write("Enter Marks: ");
        marks = Convert.ToInt32(Console.ReadLine());

        if (marks >= 91 && marks <= 100)
            Console.WriteLine("Grade: O");
        else if (marks >= 81)
            Console.WriteLine("Grade: A+");
        else if (marks >= 71)
            Console.WriteLine("Grade: A");
        else if (marks >= 61)
            Console.WriteLine("Grade: B+");
        else if (marks >= 51)
            Console.WriteLine("Grade: B");
        else
            Console.WriteLine("Fail");
    }
}

// 5. Write a C# program to create a simple calculator using a switch statement. The program
// should perform Addition, Subtraction, Multiplication, and Division based on the user's
// choice.

using System;

class Program
{
    static void Main()
    {
        int a, b, choice;

        Console.Write("Enter First Number: ");
        a = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Second Number: ");
        b = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("\n1. Addition");
        Console.WriteLine("2. Subtraction");
        Console.WriteLine("3. Multiplication");
        Console.WriteLine("4. Division");

        Console.Write("Enter Choice: ");
        choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
                Console.WriteLine("Result = " + (a + b));
                break;

            case 2:
                Console.WriteLine("Result = " + (a - b));
                break;

            case 3:
                Console.WriteLine("Result = " + (a * b));
                break;

            case 4:
                Console.WriteLine("Result = " + (a / b));
                break;

            default:
                Console.WriteLine("Invalid Choice");
                break;
        }
    }
}

// 6. Write a C# program to print all even and odd numbers between 1 and N, where N is entered
// by the user.

using System;

class Program
{
    static void Main()
    {
        int n;

        Console.Write("Enter N: ");
        n = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("\nEven Numbers:");

        for (int i = 1; i <= n; i++)
        {
            if (i % 2 == 0)
                Console.Write(i + " ");
        }

        Console.WriteLine("\n\nOdd Numbers:");

        for (int i = 1; i <= n; i++)
        {
            if (i % 2 != 0)
                Console.Write(i + " ");
        }
    }
}

// 7. Write a C# program to calculate the factorial of a given positive integer using a for loop.

using System;

class Program
{
    static void Main()
    {
        int n;
        long fact = 1;

        Console.Write("Enter Number: ");
        n = Convert.ToInt32(Console.ReadLine());

        for (int i = 1; i <= n; i++)
        {
            fact *= i;
        }

        Console.WriteLine("Factorial = " + fact);
    }
}

// 8. Write a C# program to check whether a given number is Prime or Not Prime.

using System;

class Program
{
    static void Main()
    {
        int n, count = 0;

        Console.Write("Enter Number: ");
        n = Convert.ToInt32(Console.ReadLine());

        for (int i = 1; i <= n; i++)
        {
            if (n % i == 0)
                count++;
        }

        if (count == 2)
            Console.WriteLine("Prime Number");
        else
            Console.WriteLine("Not Prime");
    }
}

// 9. Write a C# program to input an integer and determine whether it is a Palindrome Number. (A
// palindrome number remains the same when its digits are reversed.)

using System;

class Program
{
    static void Main()
    {
        int num, temp, rem, rev = 0;

        Console.Write("Enter Number: ");
        num = Convert.ToInt32(Console.ReadLine());

        temp = num;

        while (num > 0)
        {
            rem = num % 10;
            rev = rev * 10 + rem;
            num = num / 10;
        }

        if (temp == rev)
            Console.WriteLine("Palindrome Number");
        else
            Console.WriteLine("Not a Palindrome Number");
    }
}

// 10. Write a menu-driven C# program that repeatedly displays the following options until the user
// chooses Exit:
// • Check Even/Odd
// • Find Largest of Three Numbers
// • Calculate Factorial
// • Exit

using System;

class Program
{
    static void Main()
    {
        int choice;

        do
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1. Check Even/Odd");
            Console.WriteLine("2. Largest of Three Numbers");
            Console.WriteLine("3. Calculate Factorial");
            Console.WriteLine("4. Exit");

            Console.Write("Enter Choice: ");
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Enter Number: ");
                    int num = Convert.ToInt32(Console.ReadLine());

                    if (num % 2 == 0)
                        Console.WriteLine("Even Number");
                    else
                        Console.WriteLine("Odd Number");
                    break;

                case 2:
                    Console.Write("Enter First Number: ");
                    int a = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter Second Number: ");
                    int b = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter Third Number: ");
                    int c = Convert.ToInt32(Console.ReadLine());

                    int largest = a;

                    if (b > largest)
                        largest = b;

                    if (c > largest)
                        largest = c;

                    Console.WriteLine("Largest Number = " + largest);
                    break;

                case 3:
                    Console.Write("Enter Number: ");
                    int n = Convert.ToInt32(Console.ReadLine());

                    long fact = 1;

                    for (int i = 1; i <= n; i++)
                    {
                        fact *= i;
                    }

                    Console.WriteLine("Factorial = " + fact);
                    break;

                case 4:
                    Console.WriteLine("Program Exited.");
                    break;

                default:
                    Console.WriteLine("Invalid Choice");
                    break;
            }

        } while (choice != 4);
    }
}
