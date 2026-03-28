

Dictionary<string, int> students = new Dictionary<string, int>();

while (true)
{
    Console.Clear();
    Console.WriteLine("MAIN MENU");
    Console.WriteLine("1. Manage Student Scores");
    Console.WriteLine("2. View Records");
    Console.WriteLine("3. Class Report");
    Console.WriteLine("4. Exit");

    Console.Write("Select option: ");
    string input = Console.ReadLine();

    if (!int.TryParse(input, out int choice))
    {
        Console.WriteLine("Invalid input!");
        Console.ReadKey();
        continue;
    }

    switch (choice)
    {
        case 1:
            // MANAGE SCORES
            while (true)
            {
                Console.Clear();
                Console.WriteLine("MANAGE STUDENT SCORES");
                Console.WriteLine("1. Add or Update Student");
                Console.WriteLine("2. Remove Student");
                Console.WriteLine("3. Return");

                Console.Write("Select option: ");
                input = Console.ReadLine();

                if (!int.TryParse(input, out int subChoice))
                {
                    Console.WriteLine("Invalid input!");
                    Console.ReadKey();
                    continue;
                }

                if (subChoice == 1)
                {
                    Console.Write("Enter student name: ");
                    string name = Console.ReadLine();

                    Console.Write("Enter score (0-100): ");
                    input = Console.ReadLine();

                    if (!int.TryParse(input, out int score) || score < 0 || score > 100)
                    {
                        Console.WriteLine("Invalid score!");
                    }
                    else
                    {
                        students[name] = score;
                        Console.WriteLine("Record saved successfully!");
                    }

                    Console.ReadKey();
                }
                else if (subChoice == 2)
                {
                    Console.Write("Enter student name: ");
                    string name = Console.ReadLine();

                    if (students.Remove(name))
                        Console.WriteLine("Student removed.");
                    else
                        Console.WriteLine("Student not found.");

                    Console.ReadKey();
                }
                else if (subChoice == 3)
                {
                    break;
                }
            }
            break;

        case 2:
            // VIEW RECORDS
            while (true)
            {
                Console.Clear();
                Console.WriteLine("VIEW RECORDS");
                Console.WriteLine("1. View All");
                Console.WriteLine("2. Search Student");
                Console.WriteLine("3. Return");

                Console.Write("Select option: ");
                input = Console.ReadLine();

                if (!int.TryParse(input, out int subChoice))
                {
                    Console.WriteLine("Invalid input!");
                    Console.ReadKey();
                    continue;
                }

                if (subChoice == 1)
                {
                    if (students.Count == 0)
                    {
                        Console.WriteLine("No records found.");
                    }
                    else
                    {
                        foreach (var s in students)
                        {
                            string grade;

                            if (s.Value >= 70) grade = "A";
                            else if (s.Value >= 60) grade = "B";
                            else if (s.Value >= 50) grade = "C";
                            else if (s.Value >= 45) grade = "D";
                            else if (s.Value >= 40) grade = "E";
                            else grade = "F";

                            Console.WriteLine($"{s.Key} - {s.Value} - Grade: {grade}");
                        }
                    }

                    Console.ReadKey();
                }
                else if (subChoice == 2)
                {
                    Console.Write("Enter student name: ");
                    string name = Console.ReadLine();

                    if (students.ContainsKey(name))
                    {
                        int score = students[name];
                        string grade;

                        if (score >= 70) grade = "A";
                        else if (score >= 60) grade = "B";
                        else if (score >= 50) grade = "C";
                        else if (score >= 45) grade = "D";
                        else if (score >= 40) grade = "E";
                        else grade = "F";

                        Console.WriteLine($"{name} - {score} - Grade: {grade}");
                    }
                    else
                    {
                        Console.WriteLine("Student not found.");
                    }

                    Console.ReadKey();
                }
                else if (subChoice == 3)
                {
                    break;
                }
            }
            break;

        case 3:
            // CLASS REPORT
            Console.Clear();

            if (students.Count == 0)
            {
                Console.WriteLine("No data available.");
            }
            else
            {
                int total = students.Values.Sum();
                int highest = students.Values.Max();
                int lowest = students.Values.Min();
                double average = (double)total / students.Count;

                Console.WriteLine($"Total Students: {students.Count}");
                Console.WriteLine($"Average Score: {average:F2}");
                Console.WriteLine($"Highest Score: {highest}");
                Console.WriteLine($"Lowest Score: {lowest}");
            }

            Console.ReadKey();
            break;

        case 4:
            return;

        default:
            Console.WriteLine("Invalid option!");
            Console.ReadKey();
            break;
    }
}