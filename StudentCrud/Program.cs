using StudentCrud.Data;
using StudentCrud.Forms;

namespace StudentCrud;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        const string defaultStudentConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=Week4Students;Integrated Security=True;Encrypt=False;";
        const string studentConnectionStringVariable = "STUDENTCRUD_CONNECTION_STRING";
        string studentConnectionString = Environment.GetEnvironmentVariable(studentConnectionStringVariable)
            ?? defaultStudentConnectionString;

        const string defaultLoginConnectionString =
            @"Server=RAFAEL\SQLEXPRESS;Database=SchoolDB;Integrated Security=True;TrustServerCertificate=True;";
        const string loginConnectionStringVariable = "STUDENTCRUD_AUTH_CONNECTION_STRING";
        string loginConnectionString = Environment.GetEnvironmentVariable(loginConnectionStringVariable)
            ?? defaultLoginConnectionString;

        using var login = new LoginForm(new UserRepository(loginConnectionString));
        if (login.ShowDialog() == DialogResult.OK)
        {
            Application.Run(new StudentForm(new StudentRepository(studentConnectionString), login.LoggedInUsername));
        }
    }
}
