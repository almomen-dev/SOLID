namespace SOLID_Practice
{
    class Program
    {
        static void Main(string[] args)
        {
            var repo = new StudentRepository();
            var report = new StudentReport();
            var email = new EmailService();

            repo.AddStudent("Rahim");
            report.PrintReport("Rahim");
            email.SendEmail("rahim@example.com", "Welcome to the course!");
        }
    }

}
