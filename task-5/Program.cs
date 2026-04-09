string inputFile = @"E:\presidio-self-learning\Csharp\task-5\a.txt";
string outputFile = @"E:\presidio-self-learning\Csharp\task-5\b.txt";

try
{
    string[] lines = File.ReadAllLines(inputFile);

    int lineCount = lines.Length;
    int wordCount = 0;
    int charCount = 0;

    foreach (string line in lines)
    {
        string[] words = line.Split(' ');
        wordCount += words.Length;

        charCount += line.Length;
    }

    string result = $"Lines: {lineCount}\nWords: {wordCount}\nCharacters: {charCount}";
    Console.WriteLine(result);

    File.WriteAllText(outputFile, result);
}
catch (FileNotFoundException)
{
    Console.WriteLine("Error: Input file not found.");
}
catch (IOException ex)
{
    Console.WriteLine($"I/O Error: {ex.Message}");
}
