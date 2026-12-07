using AdventOfCode2026;

Console.WriteLine("Hello, World!");



string[] lines = ReadAllLines("Input/D4/example.txt");
D4P1 part = new();
part.Run(lines);

static string[] ReadAllLines(string relativePath)
{
    string path = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\"));
    return File.ReadAllLines(Path.Combine(path, relativePath));
}