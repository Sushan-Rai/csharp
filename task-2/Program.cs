class People{

public class Person
{
    public string Name;
    public int Age;
    public void Introduce()
    {
        Console.WriteLine($"Hello {this.Name}");
    }
}

static void Main(string[] args)
    {
        Person p1 = new Person();
        p1.Name = "Sushan";
        p1.Age = 21;
        p1.Introduce();
        Person p2 = new Person();
        p2.Name = "Ram";
        p2.Age = 21;
        p2.Introduce();
    }

}