namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create object
            ParameterDemo demo = new ParameterDemo();

            // 1. Calling Increase(ref)
            int value = 20;
            demo.Increase(ref value);
            Console.WriteLine("Value after Increase: " + value);

            // 2. Calling GetFullName(out)
            string myName;
            demo.GetFullName(out myName);
            Console.WriteLine("Full Name: " + myName);

            // 3. Calling SumAll(params)
            int total = demo.SumAll(5, 10, 15, 20);
            Console.WriteLine("Sum of all numbers: " + total);

            Console.ReadLine();
        }
    }
}
