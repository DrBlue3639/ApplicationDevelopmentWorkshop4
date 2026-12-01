using System.ComponentModel.Design.Serialization;
using System.Runtime.ExceptionServices;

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

        Console.WriteLine("\n\n\n");



        Player player1 = new Player();
        Player player2 = new Player("Vanja", 60, 42000);

        Console.WriteLine(player1.playerName);
        Console.WriteLine(player1.level);
        Console.WriteLine(player1.health);

        Console.WriteLine("\n");

        Console.WriteLine(player2.playerName);
        Console.WriteLine(player2.level);
        Console.WriteLine(player2.health);

        Console.Write("Enter a day: ");
        string day = Console.ReadLine();

        if (day == "Friday" || day == "Saturday")
        {
            Console.WriteLine("it is: " + DayType.Weekend);
        }
        else
        {
            Console.WriteLine("it is: " + DayType.Weekday);
        }

        Console.WriteLine("first book");
        Console.WriteLine("book1");

        Book book1 = new Book ("atomic Habits", "vanja", 650);

        Book book2 = book1 with
        {
            title = "Harry Potter",
            price = 2000
        };

        Console.WriteLine("first book");
        Console.WriteLine(book1);

        var (title, author, price) = book2;

        Console.WriteLine("Second Book:");
        Console.WriteLine("Title: " + title);
        Console.WriteLine("Author: " + author);
        Console.WriteLine("Price: " + price);
        

    }
}