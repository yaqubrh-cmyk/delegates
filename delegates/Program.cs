using Delegates;
using System.Security.Cryptography.X509Certificates;

namespace DelegatesTasks
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Student> students = new List<Student>();
            new Student { name = "Milan", age = 20, grade = 90 };
            new Student { name = "Nergiz", age = 19, grade = 95 };
            new Student { name = "Meleyke", age = 24, grade = 80 };
            new Student { name = "Anar", age = 18, grade = 70 };
            new Student { name = "Aytac", age = 17, grade = 85 };
            new Student { name = "Kamran", age = 22, grade = 60 };
            new Student { name = "Leyla", age = 21, grade = 75 };
            Predicate<Student> isAdult = student => student.age >= 20;
            Predicate<Student> hasPassed = student => student.grade >= 70;
            Predicate<Student> nameStartsWithA = t => t.name.StartsWith("A");
          Func<Student, string> getStudentInfo = student => $"Name: {student.name}, Age: {student.age}, Grade: {student.grade}";
            Action<List<Student>>  action = studentList =>
            {
                foreach (var student in studentList)
                {
                    Console.WriteLine(getStudentInfo(student));
                }
            };
            Console.WriteLine("Students with a grade higher than 70:");
            

            Console.WriteLine("Students younger than 20:");
            

            Console.WriteLine("Students whose names start with 'A':");
            
        }

    }
 
}
