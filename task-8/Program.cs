public interface IEntity
{
    int Id { get; set; }
}

public class Student : IEntity
{
    private static int count = 0;
    public int Id { get; set; }
    public string name;
    public int age;
    public int grade;
    public Student()
    {
        Id = count;
        count += 1;
    }
}

public interface IRepository<T> where T : class, IEntity
{
    void Add(T entity);
    T GetById(int id);
    List<T> GetAll();
    void Update(T entity);

    void Delete(int id);
}

public class InMemoryRepository<T> : IRepository<T> where T : class, IEntity
{
    private readonly List<T> _data = new();
    public void Add(T entity)
    {
        _data.Add(entity);
    }
    public T GetById(int id)
    {
        return _data.FirstOrDefault(t => t.Id == id);
    }
    public List<T> GetAll()
    {
        return _data;
    }
    public void Update(T entity)
    {
        var d = _data.FirstOrDefault(t => t.Id == entity.Id);
        if (d != null)
        {
            _data.Remove(d);
        }
        _data.Add(entity);
    }

    public void Delete(int id)
    {
        var d = _data.FirstOrDefault(t => t.Id == id);
        if (d != null)
        {
            _data.Remove(d);
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Student s = new Student();
        s.name = "Sushan";
        s.age = 20;
        s.grade = 87;
        Console.WriteLine($"Student Id: {s.Id} and Student name is {s.name}");
        Student s1 = new Student();
        s1.name = "Ram";
        s1.age = 20;
        s1.grade = 87;
        Console.WriteLine($"Student Id: {s1.Id} and Student name is {s1.name}");
        var repo = new InMemoryRepository<Student>();
        repo.Add(s);
        repo.Add(s1);
        var x = repo.GetById(s.Id);
        Console.WriteLine(x.name);
        List<Student> y = repo.GetAll();
        System.Console.WriteLine(y[1].name);
        s1.name = "Shyam";
        repo.Update(s1);
        var z = repo.GetById(1);
        System.Console.WriteLine(z.name);
        repo.Delete(s.Id);
        System.Console.WriteLine(repo.GetById(0) == null);
    }
}