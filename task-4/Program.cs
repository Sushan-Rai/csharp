using System.Linq;

class Program{

    public class Student
    {
        public char Name;
        public int Age;
        public int Grade;
    }

    static void Main(string[] args)
    {
        List<Student> ls = new List<Student>();
        int x = 65;
        for(int i=0; i<10; i++)
        {
            Student s = new Student();
            char Name = (char)(x+i);
            s.Name = Name;
            s.Age = i*2;
            s.Grade = i*10;
            ls.Add(s);
        }
        Console.WriteLine("Students who passed the Test");
        var lst = ls.Where(t => t.Grade >= 35).ToList();
        lst.ForEach(t =>
        {
            Console.WriteLine(t.Name);
        });
        Console.WriteLine("Students Grades in Ascending order");
        var lst1 = ls.OrderByDescending(t => t.Grade).ToList();
        lst1.ForEach(t =>
        {
            Console.WriteLine(t.Name + " " + t.Grade);
        });
    }
}