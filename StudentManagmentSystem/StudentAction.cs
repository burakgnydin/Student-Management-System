namespace StudentManagmentSystem
{
    public class StudentAction
    {

        public List<Student> students = new();

        public void AddStudent(Student student)
        {
            students.Add(student);
        }

        public void RemoveStudent(Student student)
        {
            students.Remove(student);
        }

        public void PrintStudents()
        {
            foreach (var student in students)
            {
                Console.WriteLine($"Ad : {student.FirstName}\n" +
                                  $"Soyad:{student.LastName}\n" +
                                  $"Yaş : {student.Age}\n" +
                                  $"Not Ortalaması :{student.Grades.Average()} ");
            }
        }

        public void WarnLowGrades()
        {
            foreach (var student in students)
            {
                if (student.Grades.Average() < 50)
                {
                    Console.WriteLine($"{student.FirstName} {student.LastName} isimli öğrencinin not ortalaması 50'nin altında.");
                }
            }
        }
    }
}