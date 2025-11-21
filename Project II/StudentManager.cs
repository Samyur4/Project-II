public class StudentManager
{
    // Private field - demonstrates encapsulation
    private List<Student> students;
    private const string FilePath = "students.txt";

    public StudentManager()
    {
        students = new List<Student>();
        LoadStudentsFromFile();
    }

    public int StudentCount
    {
        get { return students.Count; }
    }

    public bool AddStudent(Student student)
    {
        // Check if roll number already exists
        if (students.Any(s => s.RollNumber == student.RollNumber))
        {
            return false;
        }

        students.Add(student);
        SaveStudentsToFile();
        return true;
    }

    public Student[] GetAllStudents()
    {
        return students.ToArray();
    }

    public Student? SearchByRollNumber(int rollNumber)
    {
        return students.FirstOrDefault(s => s.RollNumber == rollNumber);
    }

    public bool UpdateStudentGrade(int rollNumber, char newGrade)
    {
        Student student = SearchByRollNumber(rollNumber);
        if (student != null)
        {
            student.Grade = newGrade;
            SaveStudentsToFile();
            return true;
        }
        return false;
    }

    private void SaveStudentsToFile()
    {
        try
        {
            using (StreamWriter writer = new StreamWriter(FilePath))
            {
                foreach (Student student in students)
                {
                    writer.WriteLine(student.ToFileString());
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving to file: {ex.Message}");
        }
    }

    private void LoadStudentsFromFile()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                string[] lines = File.ReadAllLines(FilePath);
                foreach (string line in lines)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        Student student = Student.FromFileString(line);
                        if (student != null)
                        {
                            students.Add(student);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading from file: {ex.Message}");
        }
    }

    public void DeleteStudentFile()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                File.Delete(FilePath);
                students.Clear();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting file: {ex.Message}");
        }
    }
}
