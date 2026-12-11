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

        for (int i = 0; i < students.Length; i++)
        {
            Console.WriteLine($"\n--- {i + 1}-студент туралы мәлімет ---");

            Console.Write("Аты-жөні: ");
            students[i].FullName = Console.ReadLine() ?? "";

            Console.Write("Топ нөмірі (санмен): ");
            while (!int.TryParse(Console.ReadLine(), out students[i].GroupNumber))
            {
                Console.Write("Қате! Топ нөмірін санмен енгізіңіз: ");
            }

            students[i].Grades = new int[5];
            for (int j = 0; j < 5; j++)
            {
                Console.Write($"{j + 1}-бағаны енгізіңіз (2-5): ");
                int grade;
                while (!int.TryParse(Console.ReadLine(), out grade) || grade < 2 || grade > 5)
                {
                    Console.Write("Қате! 2 мен 5 аралығындағы бүтін сан енгізіңіз: ");
                }
                students[i].Grades[j] = grade;
            }
        }

        Console.WriteLine("\n=====================================================================");
        Console.WriteLine($"| {"№",-3} | {"Аты-жөні",-25} | {"Топ",-8} | {"5 бағасы",-20} |");
        Console.WriteLine("=====================================================================");

        for (int i = 0; i < students.Length; i++)
        {
            string gradesList = string.Join(", ", students[i].Grades);
            Console.WriteLine($"| {i + 1,-3} | {students[i].FullName,-25} | {students[i].GroupNumber,-8} | {gradesList,-20} |");
        }

        Console.WriteLine("=====================================================================");

        // Топ нөмірі бойынша өсу ретімен көпіршікті сұрыптау (Bubble Sort)
        for (int i = 0; i < students.Length - 1; i++)
        {
            for (int j = 0; j < students.Length - i - 1; j++)
            {
                if (students[j].GroupNumber > students[j + 1].GroupNumber)
                {
                    STUDENT temp = students[j];
                    students[j] = students[j + 1];
                    students[j + 1] = temp;
                }
            }
        }

        Console.WriteLine("\nТоп нөмірі бойынша сұрыпталған кесте:");
        Console.WriteLine("=====================================================================");
        Console.WriteLine($"| {"№",-3} | {"Аты-жөні",-25} | {"Топ",-8} | {"5 бағасы",-20} |");
        Console.WriteLine("=====================================================================");

        for (int i = 0; i < students.Length; i++)
        {
            string gradesList = string.Join(", ", students[i].Grades);
            Console.WriteLine($"| {i + 1,-3} | {students[i].FullName,-25} | {students[i].GroupNumber,-8} | {gradesList,-20} |");
        }

        Console.WriteLine("=====================================================================");

        // Іздеу: орта баллы 4,0-ден жоғары студенттер
        Console.WriteLine("\nОрта баллы 4,0-ден жоғары студенттер:");
        bool found = false;

        for (int i = 0; i < students.Length; i++)
        {
            int sum = 0;
            for (int j = 0; j < students[i].Grades.Length; j++)
            {
                sum += students[i].Grades[j];
            }

            double average = (double)sum / students[i].Grades.Length;

            if (average > 4.0)
            {
                Console.WriteLine($"- {students[i].FullName} (Топ: {students[i].GroupNumber}) — орта балл: {average:F1}");
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("табылмады");
        }
    }
}