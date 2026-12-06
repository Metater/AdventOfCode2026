using AdventOfCode2026;

Console.WriteLine("Hello, World!");



string[] lines = ReadAllLines("Input/D2/input.txt");
D2P2 part = new();
part.Run(lines);

static string[] ReadAllLines(string relativePath)
{
    string path = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\"));
    return File.ReadAllLines(Path.Combine(path, relativePath));
}