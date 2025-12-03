using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Student Marksheet ===\n");

     
        double english = ReadMarks("Enter English marks: ");
        double math = ReadMarks("Enter Math marks: ");
        double science = ReadMarks("Enter Science marks: ");
        double sst = ReadMarks("Enter sst marks: ");
        double urdu = ReadMarks("Enter Urdu marks: ");

      
        double obtainedMarks = english + math + science + sst + urdu;
        double totalMarks = 500; 
        double percentage = (obtainedMarks / totalMarks) * 100;
        string grade = GetGrade(percentage);
        string status = percentage >= 40 ? "Pass" : "Fail";

       
        Console.WriteLine("\n===== MARKSHEET RESULT =====");
        Console.WriteLine($"English  : {english}");
        Console.WriteLine($"Math     : {math}");
        Console.WriteLine($"Science  : {science}");
        Console.WriteLine($"Computer : {sst}");
        Console.WriteLine($"Urdu     : {urdu}");
        Console.WriteLine("----------------------------------");

        Console.WriteLine($"Obtained Marks : {obtainedMarks}");
        Console.WriteLine($"Total Marks    : {totalMarks}");
        Console.WriteLine($"Percentage     : {percentage}%");
        Console.WriteLine($"Grade          : {grade}");
        Console.WriteLine($"Status         : {status}");

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    static double ReadMarks(string subject)
    {
        while (true)
        {
            Console.Write(subject);
            string? input = Console.ReadLine();

            if (double.TryParse(input, out double marks) && marks >= 0 && marks <= 100)
                return marks;

            Console.WriteLine("Invalid marks! Enter a value between 0 and 100.\n");
        }
    }


    static string GetGrade(double percentage)
    {
        if (percentage >= 80) return "A+";
        if (percentage >= 70) return "A";
        if (percentage >= 60) return "B";
        if (percentage >= 50) return "C";
        if (percentage >= 40) return "D";
        return "F";
    }
}