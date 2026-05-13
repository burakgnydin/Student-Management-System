



using StudentManagmentSystem;

StudentAction studentAction = new();
StudentValidation studentValidation = new();

studentAction.AddStudent(new Student { FirstName = "Emre Can", LastName = "Ayar", Age = studentValidation.CheckAge(studentValidation.GetIntInput("emrecan")), Grades = [85, 50, 90, 100] });

studentAction.AddStudent(new Student { FirstName = "Ali", LastName = "Yılmaz", Age = 25, Grades = [10, 50, 35, 20] });

studentAction.AddStudent(new Student { FirstName = "Burak", LastName = "Günaydın", Age = 22, Grades = [100, 85, 41, 35] });

studentAction.PrintStudents();
studentAction.WarnLowGrades();




