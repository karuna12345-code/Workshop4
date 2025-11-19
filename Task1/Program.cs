namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student1 = new Student();
            student1.name="Karuna";
            student1.age = 20;
            student1.course = "java";


            Student student2 = new Student();
            student2.name="Baruna";
            student2.age = 16;
            student2.course = "python";

            Console.WriteLine("Student1 Details");
            Console.WriteLine($"Name:{student1.name},age:{student1.age}, course:{student1.course}");

            Console.WriteLine("Student2 Details");
            Console.WriteLine($"Name:{student2.name}, age:{student2.age}, course:{student2.course}");
            


        }
    }
}
