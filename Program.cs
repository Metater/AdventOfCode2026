using AdventOfCode2026;

Console.WriteLine("Hello, World!");



string[] lines = ReadAllLines("Input/D1/input.txt");
D1P2 part = new();
part.Run(lines);

static string[] ReadAllLines(string relativePath)
{
    string path = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\"));
    return File.ReadAllLines(Path.Combine(path, relativePath));
}