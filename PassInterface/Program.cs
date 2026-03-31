using System;

interface IPass
{
    bool Pass(int mark);
}

interface IDivision
{
    string Division(int average);
}

class Result : IPass, IDivision
{
    // Pass method implementation
    public bool Pass(int mark)
    {
        if (mark >= 50)
            return true;
        else
            return false;
    }

    // Division method implementation
    public string Division(int average)
    {
        if (average >= 60)
            return "First Division";
        else if (average >= 50)
            return "Second Division";
        else if (average >= 40)
            return "Third Division";
        else
            return "Fail";
    }
}

class Program
{
    static void Main(string[] args)
    {
        Result r = new Result();

        Console.Write("Enter marks: ");
        int marks = Convert.ToInt32(Console.ReadLine());

        bool isPass = r.Pass(marks);
        string division = r.Division(marks);

        Console.WriteLine("Pass Status: " + isPass);
        Console.WriteLine("Division: " + division);

        Console.ReadLine();
    }
}