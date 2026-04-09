public class Counter
{
    public class Count : EventArgs
    {
        public string Message {get; set;}
    }
    public delegate void OnCountEventHandler(object source, Count cnt);

    public event OnCountEventHandler CountEvent;

    public void RaiseEvent(string message)
    {
        Console.WriteLine("Count Event recorded "+ message);
        CountEvent?.Invoke(this, new Count
        {
            Message = message
        });
    }
}

class Subscriber
{
    public void HelloWorldSender(object sender, Counter.Count e)
    {
        System.Console.WriteLine("Hello World " + e.Message);
    }

    public void MessageReceived(object sender, Counter.Count e)
    {
        System.Console.WriteLine("Received message" + e.Message);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Counter c = new Counter();
        Subscriber s = new Subscriber();

        c.CountEvent += s.MessageReceived;
        c.CountEvent += s.HelloWorldSender;
        int x = 20;
        for(int i = 0;i < 50; i++)
        {
            if (i == x)
            {
                c.RaiseEvent("Reached 20");
            }
        }
    }
}