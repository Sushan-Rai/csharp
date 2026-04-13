using System;
using System.Reflection;
using System.Linq;

[AttributeUsage(AttributeTargets.Method)]
public class RunnableAttribute : Attribute
{
    public string Description { get; }
    public RunnableAttribute(string description = "Executing task...")
    {
        Description = description;
    }
}

public class MathOperations
{
    [Runnable("Performing a basic addition test")]
    public void Add() => Console.WriteLine($"Result: 10 + 5 = {10 + 5}");

    public void SecretMethod() => Console.WriteLine("I should not run!");
}

public class GreetingOperations
{
    [Runnable("Sending a warm welcome")]
    public void SayHello() => Console.WriteLine("Hello from the Reflection Engine!");
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- Starting Auto-Discovery Scan ---\n");

        var assembly = Assembly.GetExecutingAssembly();

        var types = assembly.GetTypes();

        foreach (var type in types)
        {
            var methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Public);

            foreach (var method in methods)
            {
                var attribute = method.GetCustomAttribute<RunnableAttribute>();

                if (attribute != null)
                {
                    Console.WriteLine($"[FOUND] Method: {method.Name} in Class: {type.Name}");
                    Console.WriteLine($"[DESC]  {attribute.Description}");

                    try
                    {
                        var instance = Activator.CreateInstance(type);
                        method.Invoke(instance, null);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[ERROR] Could not run method: {ex.Message}");
                    }

                    Console.WriteLine(new string('-', 40));
                }
            }
        }

        Console.WriteLine("\n--- Scan Complete ---");
    }
}