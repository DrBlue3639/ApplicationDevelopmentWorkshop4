using System.ComponentModel.Design.Serialization;

public class Program
{
    public static void Main(string[] args)
    {
        Student s1 = new Student();
        Student s2 = new Student();

        s1.name = "Mandip";
        s1.age = 20;
        s1.email = "Mandip@gmail.com";
        
        s2.name = "Vanja";
        s2.age = 21;
        s2.email = "Vanja@gmail.com";

        Student.CollageName = "INFORMATICS COLLAGE POKHARA";

        Console.WriteLine("Student Name: "+ s1.name);
        Console.WriteLine("Student Age: "+ s1.age);
        Console.WriteLine("Student Email: "+ s1.email);

        Console.WriteLine("Student Name: "+ s2.name);
        Console.WriteLine("Student Age: "+ s2.age);
        Console.WriteLine("Student Email: "+ s2.email);

        Console.WriteLine("Collage Name: "+ Student.CollageName);
        Console.WriteLine("\n\n\n");

        Calculator cal = new Calculator();
        int sum = cal.Add(10,33);
        Console.WriteLine("the sum is: " + sum);

        int product = cal.Multiply(5,5);
        Console.WriteLine("The product is: " + product);

        int product2 = cal.Multiply(20);
        Console.WriteLine("The product is: " + product2);

        Console.WriteLine("\n\n\n");




        ParameterDemo pd = new ParameterDemo();
        int number = 20;
        int increase = pd.Increase(ref number);
        Console.WriteLine("increse number:" + increase);

        string fullname;
        pd.GetFullName(out fullname);

        Console.WriteLine("your full name: " + fullname);

        int allSum = pd.SumAll(10,20,30);
        Console.WriteLine(allSum);
    }
}