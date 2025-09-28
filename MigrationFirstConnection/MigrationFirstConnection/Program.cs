// See https://aka.ms/new-console-template for more information
using Microsoft.EntityFrameworkCore;
using MigrationFirstConnection.DataContext;

Console.WriteLine("Hello, World!");
var connectionString = "server=localhost;port=3306;database=studentdetails;user=root;password=Mysql@12345;";
try
{
    var optionsBuilder = new DbContextOptionsBuilder<StudentDataContext>();
    optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));

    using (var context = new StudentDataContext(optionsBuilder.Options))
    {
        var students = context.students.ToList();
        foreach (var student in students)
        {
            Console.WriteLine($"ID: {student.id}, Name: {student.name}, Email: {student.email}");
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

Console.WriteLine("Press any key to exit...");
Console.ReadKey();

