List<string> lst = new List<string>();
while (true)
{
    try{
        Console.WriteLine("Enter 1 to add a string, 2 to remove a string, 3 to display the strings and 4 to exit");
        int x = int.Parse(Console.ReadLine());
        if (x == 1)
        {
            Console.WriteLine("Enter a string to add");
            string line = Console.ReadLine();
            lst.Add(line.Trim().ToUpper());
        }
        else if(x == 2)
        {
            Console.WriteLine("Enter a string to remove");
            string line = Console.ReadLine();
            lst.Remove(line.Trim().ToUpper());
        }
        else if (x == 3)
        {
            lst.ForEach(t => Console.WriteLine(t));
        }
        else if (x == 4)
        {
            break;
        }
        else
        {
            Console.WriteLine("Please enter a number in the range 1-4");
        }
    }
    catch (FormatException)
    {
        Console.WriteLine("Please enter a number in the choices");
    }
}