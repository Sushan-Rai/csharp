Console.WriteLine("Enter a positive Number");
try{
int number = int.Parse(Console.ReadLine());
if(number < 0)
{
    Console.WriteLine("Please type a positive integer");
}
else
{
    int fact = 1;
    for(int i=1; i <= number; i++)
    {
        fact = fact * i;
    }
    Console.WriteLine(fact);
}
}
catch (FormatException) {
    Console.WriteLine("Input was not a valid number.");
}