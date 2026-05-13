namespace StudentManagmentSystem
{
    public class Student
    {
        //Property => Özellik
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int Age { get; set; }
        public List<int> Grades { get; set; } = [];


    }
}
