class Program
{
    // Static field - demonstrates different variable types
    private static StudentManager? studentManager;

    static void Main(string[] args)
    {
        // Initialize student manager
        studentManager = new StudentManager();

        // Display welcome message
        Console.WriteLine("========================================");
        Console.WriteLine("   Student Management System");
        Console.WriteLine("========================================\n");

        // Main program loop - demonstrates loop operator
        bool continueProgram = true;
        while (continueProgram)
        {
            DisplayMenu();
            string? choice = Console.ReadLine();

            // Switch statement - demonstrates conditional operator
            switch (choice ?? "")
            {
                case "1":
                    AddNewStudent();
                    break;
                case "2":
                    ViewAllStudents();
                    break;
                case "3":
                    SearchStudentByNumber();
                    break;
                case "4":
                    UpdateStudentGrade();
                    break;
                case "5":
                    continueProgram = false;
                    Console.WriteLine("\nThank you for using Student Management System!");
                    Console.WriteLine("Press any key to exit...");
                    Console.ReadKey();
                    break;
                default:
                    Console.WriteLine("\nInvalid choice! Please select a valid option (1-5).");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                    break;
            }

            Console.Clear();
        }
    }

    static void DisplayMenu()
    {
        Console.WriteLine("\n--- Main Menu ---");
        Console.WriteLine("1. Add New Student");
        Console.WriteLine("2. View All Students");
        Console.WriteLine("3. Search for Student by Number");
        Console.WriteLine("4. Update Student Grade");
        Console.WriteLine("5. Exit");
        Console.Write("\nEnter your choice (1-5): ");
    }

    static void AddNewStudent()
    {
        Console.WriteLine("\n--- Add New Student ---\n");

        // String variable
        string name = GetValidatedName();

        // Integer variable
        int rollNumber = GetValidatedRollNumber();

        // Check if roll number already exists
        if (studentManager.SearchByRollNumber(rollNumber) != null)
        {
            Console.WriteLine($"\nError: Student with roll number {rollNumber} already exists!");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            return;
        }

        // Character variable
        char grade = GetValidatedGrade();

        // Create new student object
        Student newStudent = new Student(name, rollNumber, grade);

        // Add student to manager
        if (studentManager.AddStudent(newStudent))
        {
            Console.WriteLine("\nStudent added successfully!");
        }
        else
        {
            Console.WriteLine("\nError: Failed to add student!");
        }

        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    static void ViewAllStudents()
    {
        Console.WriteLine("\n--- View All Students ---\n");

        // Get all students as array - demonstrates array usage
        Student[] students = studentManager.GetAllStudents();

        // Conditional check - demonstrates conditional operator
        if (students.Length == 0)
        {
            Console.WriteLine("No students found in the system.");
        }
        else
        {
            Console.WriteLine($"Total Students: {students.Length}\n");
            Console.WriteLine("----------------------------------------");

            // Loop through array - demonstrates loop operator
            for (int i = 0; i < students.Length; i++)
            {
                // Demonstrates polymorphism - calling overridden GetInfo method
                Console.WriteLine($"Student {i + 1}: {students[i].GetInfo()}");
            }

            Console.WriteLine("----------------------------------------");
        }

        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    static void SearchStudentByNumber()
    {
        Console.WriteLine("\n--- Search for Student by Number ---\n");

        int rollNumber = GetValidatedRollNumber();

        // Search for student
        Student student = studentManager.SearchByRollNumber(rollNumber);

        // Conditional check - demonstrates conditional operator
        if (student != null)
        {
            Console.WriteLine("\nStudent Found:");
            Console.WriteLine("----------------------------------------");
            // Demonstrates polymorphism
            Console.WriteLine(student.GetInfo());
            Console.WriteLine("----------------------------------------");
        }
        else
        {
            Console.WriteLine($"\nNo student found with roll number {rollNumber}.");
        }

        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    static void UpdateStudentGrade()
    {
        Console.WriteLine("\n--- Update Student Grade ---\n");

        int rollNumber = GetValidatedRollNumber();

        // Check if student exists
        Student student = studentManager.SearchByRollNumber(rollNumber);
        if (student == null)
        {
            Console.WriteLine($"\nNo student found with roll number {rollNumber}.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            return;
        }

        // Display current grade
        Console.WriteLine($"\nCurrent Student Information:");
        Console.WriteLine(student.GetInfo());

        // Get new grade
        char newGrade = GetValidatedGrade();

        // Update grade
        if (studentManager.UpdateStudentGrade(rollNumber, newGrade))
        {
            Console.WriteLine("\nStudent grade updated successfully!");
            Console.WriteLine($"Updated Information: {student.GetInfo()}");
        }
        else
        {
            Console.WriteLine("\nError: Failed to update student grade!");
        }

        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    static string GetValidatedName()
    {
        string name;
        // Loop until valid input - demonstrates loop operator
        while (true)
        {
            Console.Write("Enter student name: ");
            name = Console.ReadLine() ?? "";

            // Conditional check - demonstrates conditional operator
            if (!string.IsNullOrWhiteSpace(name))
            {
                // Additional validation - name should contain only letters and spaces
                if (name.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Error: Name should contain only letters and spaces. Please try again.");
                }
            }
            else
            {
                Console.WriteLine("Error: Name cannot be empty. Please try again.");
            }
        }
        return name.Trim();
    }

    static int GetValidatedRollNumber()
    {
        int rollNumber;
        // Loop until valid input - demonstrates loop operator
        while (true)
        {
            Console.Write("Enter roll number: ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Error: Input cannot be empty. Please try again.");
                continue;
            }

            // Try to parse input - demonstrates exception handling
            try
            {
                rollNumber = int.Parse(input!);

                // Conditional check - demonstrates conditional operator
                if (rollNumber > 0)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Error: Roll number must be a positive integer. Please try again.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Invalid format. Please enter a valid number.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Error: Number is too large. Please enter a smaller number.");
            }
        }
        return rollNumber;
    }

    static char GetValidatedGrade()
    {
        char grade;
        // Loop until valid input - demonstrates loop operator
        while (true)
        {
            Console.Write("Enter grade (A-F): ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Error: Input cannot be empty. Please try again.");
                continue;
            }

            // Conditional check - demonstrates conditional operator
            if (!string.IsNullOrWhiteSpace(input) && input.Length == 1)
            {
                grade = char.ToUpper(input[0]);

                // Validate grade range
                if (grade >= 'A' && grade <= 'F')
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Error: Grade must be between A and F. Please try again.");
                }
            }
            else
            {
                Console.WriteLine("Error: Please enter a single character (A-F).");
            }
        }
        return grade;
    }
}
