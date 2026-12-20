namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name;
            int age;
            double salary;
            Console.WriteLine("Enter yout name : ");
            name = Console.ReadLine();
            Console.WriteLine("Enter your age :");
            age=Convert.ToInt16(Console.ReadLine());
            Console.WriteLine("Enter Your Salary :");
            salary = Convert.ToDouble(Console.ReadLine);
            Console.WriteLine("My Name is : " + name);
            Console.WriteLine("My age is :" + age);
            Console.WriteLine("My Salary is : " +  salary);
        }
    }
}
