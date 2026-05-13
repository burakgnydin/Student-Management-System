namespace StudentManagmentSystem
{
    public class StudentValidation
    {
        public int GetIntInput(string prompt)
        {
            int result;

            while (true)
            {
                if (int.TryParse(prompt, out result)) return result;
                else throw new FormatException("Geçersiz giriş, lütfen bir sayı giriniz");
            }
        }

        public void CheckGrade(int grade)
        {
            if (grade < 0)
            {
                throw new Exception("Notlar 0'dan küçük olamaz.");
            }
        }

        public int CheckAge(int age)
        {
            if (age < 0)
            {
                throw new Exception("Yaş 0'dan küçük olamaz.");
            }
            else if (age > 120) throw new Exception("Yaş 120'den büyük olamaz.");

            return age;
        }
    }
}