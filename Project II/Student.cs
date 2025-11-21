public class Student : Person
{
    // Private fields - demonstrates encapsulation
    private int rollNumber;
    private char grade;

    public Student(string name, int rollNumber, char grade) : base(name)
    {
        this.rollNumber = rollNumber;
        this.grade = grade;
    }

    public int RollNumber
    {
        get { return rollNumber; }
        set
        {
            if (value > 0)
            {
                rollNumber = value;
            }
        }
    }

    public char Grade
    {
        get { return grade; }
        set
        {
            // Validate grade (A-F or a-f)
            char upperGrade = char.ToUpper(value);
            if (upperGrade >= 'A' && upperGrade <= 'F')
            {
                grade = upperGrade;
            }
        }
    }

    public override string GetInfo()
    {
        return $"Name: {name}, Roll Number: {rollNumber}, Grade: {grade}";
    }

    public string ToFileString()
    {
        return $"{name},{rollNumber},{grade}";
    }

    public static Student? FromFileString(string fileString)
    {
        try
        {
            string[] parts = fileString.Split(',');
            if (parts.Length == 3)
            {
                string name = parts[0].Trim();
                int rollNumber = int.Parse(parts[1].Trim());
                char grade = char.Parse(parts[2].Trim());
                return new Student(name, rollNumber, grade);
            }
        }
        catch
        {
            return null;
        }
        return null;
    }
}
