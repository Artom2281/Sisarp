/*using System;
class Program
{

      static void Main()
      {
          Book b1 = new Book("Кладбище домашних животных", "Стивен Кинг", 1986);
      Console.WriteLine(b1.Title + " " + b1.Author + " " + b1.Year);

      }

  }
class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }
    public Book(string title, string author, int year)
    {

        this.Title = title;
        this.Author = author;
        this.Year = year;
    }
} 
  */
//счёт в банке
/* class Program
    {
     static void Main()
     {
     BankAccount account = new BankAccount(1000);
     account.Deposit(500);
         account.Withdraw(200);
     }
 }
class BankAccount
{
 private double Balance;
 public BankAccount(double balance)
 {
     this.Balance = balance;
 }
 public void Deposit(double amount)
 {
     Balance = Balance + amount;
     Console.WriteLine("Ваш баланс: " + Balance);
 }
 public void Withdraw(double amount)
 {
     if (amount > Balance)
     {
         Console.WriteLine("Недостаточно средств");
     }
     else
     {
         Balance = Balance - amount;
         Console.WriteLine("Ваш баланс: " + Balance);
     }
 }

}*/
//


/*using System;
using System.Dynamic;
class Program
{

      static void Main()
      {
          Book b1 = new Book("мир и дружба животных", "Маквен Cонг", 18886);
          b1.GetInfo();
      }

  }
  class Book
  {
      public string Title { get; set; }
      public string Author { get; set; }
      public int Year { get; set; }
      public Book (string title, string author, int year)
      {

        this.Title = title;
        this.Author = author;
        this.Year = year;
      }
      public void GetInfo(){
      Console.WriteLine(Title + " " + Author + " " + Year + " " );
      }
  }*/

//2
// class Program
// {
//     static void Main()
//     {
//         calkulation pir = new calkulation
//     }


// }

// public class calkulation
// {
//     public int Height { get; set; }
//     public int Width { get; set; }
//     public calkulation(int height, int width)
//     {
//         this.Width = width;
//         this.Height = height;
//     }
//     public int Area()
//     {
//         return Height * Width;
//     }
// }

//студенты и группа
/*using System;
using System.Text.RegularExpressions;
class Program
{
    static void Main()
    {
        Student s1 = new Student("A");
        Student s2 = new Student("R");
        Student s3 = new Student("T");
        Student s4 = new Student("E");
        Student s5 = new Student("M");
        Group iss32 = new Group();
        iss32.AddStudent(s1);
        iss32.AddStudent(s2);
        iss32.AddStudent(s3);
        iss32.AddStudent(s4);
        iss32.AddStudent(s5);
        iss32.PrintAllStudent();
    }
}
class Student
{
    public string Name { get; set;}
    private static int ID = 0;
    public int PublicID { get; }
    public Student(string Name)
    {
        this.Name = Name;
        PublicID = ID;
        ID++;
    }
}
class Group
{
    private List<Student> students = new List<Student>();
    public void PrintAllStudent()
    {
        foreach (var i in students)
            Console.WriteLine($"{i.PublicID}, {i.Name}");
    }
    public void AddStudent(Student x)
    {
        students.Add(x);
    }
}*/

//игральный кубик
/*using System;
class Program
{
    static void Main()
    {
        Dice d = new Dice();
        Console.WriteLine(d.Roll());
        Console.WriteLine(d.Roll(6));
    }
}
class Dice
{
    private static Random rand = new Random();
    public int Roll()
    {
        return rand.Next(1, 6);
    }
    public int Roll(int x)
    {
        return (x > 1) ? rand.Next(1, x) : 0;
    }
}*/
/*using System;
using System.Collections.Concurrent;
class Program
{
    static void Main()
    {
        Book b1 = new Book("Книга", "Автор", 1971);
        Book b2 = new Book("Книги", "Автора", 1981);
        Book b3 = new Book("Книггры", "Авторы", 1991);
        b1.GetInfo();
        b2.GetInfo();
        b3.GetInfo();
        //Console.WriteLine();
        Library lib = new Library();
        lib.AddBook(b1);
        lib.AddBook(b2);
        lib.AddBook(b3);
        lib.FindBooksByAuthor("Автор");
       // Console.WriteLine();
        lib.RemoveBook("Книги");
        lib.FindBooksByAuthor("Автора");

    }
}
class Book
{
    public string Name { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }
    public Book(string Name, string Author, int Year)
    {
        this.Name = Name;
        this.Author = Author;
        this.Year = Year;
    }
    public void GetInfo()
    {
        Console.WriteLine($"{Name}, {Author}, {Year}");
    }
}
class Library
{
    List<Book> books = new List<Book>();
    public void AddBook(Book b)
    {
        books.Add(b);
    }
    public void RemoveBook(string name)
    {
        books.RemoveAll(b => b.Name == name);
    }
    public void FindBooksByAuthor(string author)
    {
        foreach(var i in books)
        {
            if(i.Author == author)
            {
                i.GetInfo();
            }
        }
    }
}
*/
//01.11.25
/*using System;
using System.Security.Cryptography.X509Certificates;
class Program
{
    static void Main()
    {
        Orddertlem o1 = new Orddertlem("Товар1", 2000);
        Orddertlem o2 = new Orddertlem("Товар2", 3000);
        Orddertlem o3 = new Orddertlem("Товар3", 4000);
        Orddertlem o4 = new Orddertlem("Товар4", 5000);
        Orddertlem o5 = new Orddertlem("Товар5", 6000);
        Order order = new Order();
        order.AddOrder(o1);
        order.AddOrder(o2, o2, o3, o4);
        order.PrintAllOrd();
        Console.WriteLine(order.TotalAmount());
    }
}
class Orddertlem
{
    public string ProductName { get; set;}
    public int Price { get; set;}
    public Orddertlem(string ProductName, int Price)
    {
        this.ProductName = ProductName;
        this.Price = Price;
    }
}
class order
{
    private static int ID = 0;
    private int OrderID { get; }
    public List<Orddertlem> Zakaz { get; set;} = new List<Orddertlem>();
    public int TotalAmount()
    {
        int x = 0;
        foreach (var i in Zakaz)
        {
            x += i.Price;
        }
        return x;
    }
    public void AddOrder(Orddertlem x)
    {
        Zakaz.Add(x);
    }
    public void AddOrder(params Orddertlem, orders)
    {
        Zakaz.AddRange(orders);
    }
    public void PrintAllOrd()
    {
        int x = 0;
        foreach (var i in Zakaz)
        {
            Console.WriteLine($"{i.ProductName}, {i.Price}, {x}");
            x++;
        }
    }
}
*/

/*using System;
class Program
{
    static void Main()
    {
        File.WriteAllText("название.txt", "АБОБО");
        int x = File.ReadAllLines("название.txt").Length;
        Console.WriteLine($"строк в файле: {x}");

        String p = "D:/Студенты/sisarp/papko";
        if (!Directory.Exists(p)) Directory.CreateDirectory(p);
        else Console.WriteLine($"папка {p} уже есть");

        File.WriteAllText($(p)/1.txt)
    }
}
*/
using System;
using System.Reflection;
public class Program 
{
    static void Main(string[] args)
    {
        var calc = new Calculator();
        AssertEqual(8, calc.add(5, 3), "add test");
        AssertEqual(6, calc.Subtract(10, 4), "Subtract test");
        AssertEqual(42, calc.Multiply(6, 7), "Mtest");
        AssertEqual(4, calc.Divide(0, 5), "Dividetest");
    }
    public static void AssertEqual(int expcected, int actual,string testName)
    {
        if (expcected == actual)
        Console.WriteLine($"{testName}: PASSED");
        else
        Console.WriteLine($"{testName}: FAILED (expected {expcected}, got {actual})");
    }
    
}

 public class Calculator
{
    public int add(int a, int b) => a + b;
    public int Subtract (int a, int b) => a - b;
    public int Multiply (int a, int b) => a * b;
    public int Divide (int a, int b) => a/b;
}