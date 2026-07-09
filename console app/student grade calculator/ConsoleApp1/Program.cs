using System;
using System.Globalization;

class program
{
    static void Main(string[] args)
    {
        string name;
        int rollNo;
        double english, urdu, maths, science, chemistry;
        double total, percentages;
        String grades;

        Console.WriteLine("================================");
        Console.WriteLine("====STUDENT GRADE CALCULATOR====");
        Console.WriteLine("================================");

        Console.WriteLine("Enter Student Name:");
        name = Console.ReadLine();

        Console.WriteLine("Enter Roll Number:");
        rollNo = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Enter Marks Of English:");
        english = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Enter Marks Of Urdu:");
        urdu = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Enter Marks Of Maths:");
        maths = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Enter Marks Of Science:");
        science = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Enter Marks Of Chemistry:");
        chemistry = Convert.ToDouble(Console.ReadLine());

        total = english + urdu + maths + science + chemistry;
        percentages = (total / 500) * 100;

        {
            if (percentages >= 90)
            {
                grades = "A";

            }
            else if (percentages >= 80)
            {
                grades = "A";
            }
            else if (percentages >= 70)
            {
                grades = "B";
            }
            else if (percentages >= 60)
            {
                grades = "C";
            }
            else if (percentages >= 50)
            {
                grades = "D";
            }
            else
            {
                grades = "F";
            }

            Console.WriteLine("\n=====RESULTS=====");
            Console.WriteLine("Student Name: " + name);
            Console.WriteLine("Roll Number:  " + rollNo);
            Console.WriteLine("Total Marks:  " + total + "500");
            Console.WriteLine("percentages:  " + percentages + "%");
            Console.WriteLine("Grades: " + grades);

            Console.WriteLine("===============================");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();

        }

    }

}

    
