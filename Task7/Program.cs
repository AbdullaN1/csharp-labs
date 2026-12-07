using System;

struct STUDENT
{
    public string FullName;
    public int GroupNumber;
    public int[] Grades;
}

class Program
{
    static void Main()
    {
        STUDENT[] students = new STUDENT[5];
        Console.WriteLine("STUDENT құрылымы дайын.");
    }
}