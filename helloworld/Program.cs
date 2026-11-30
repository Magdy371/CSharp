namespace HelloWorld;

static class Program
{
    static void Main()
    {
        Console.WriteLine("Hello, World!");
        //String Operations
        const string name = "John";
        const string surname = "Doe";
        const string fullName = name + " " + surname;
        Console.WriteLine(fullName);
        //String Interpolation
        Console.WriteLine($"Hello, {name} {surname}!");
        //String Formatting
        Console.WriteLine("Hello, {0} {1}!", name, surname);
        //String Methods
        Console.WriteLine(name.Length);
        Console.WriteLine(name.ToUpper());
        Console.WriteLine(name.ToLower());
        Console.WriteLine(name.IndexOf('o'));
        Console.WriteLine(name.AsSpan(1, 2));
        Console.WriteLine(name.Replace("John", "Jane"));
        Console.WriteLine(name.Contains('o'));
        Console.WriteLine(name.StartsWith('J'));
        Console.WriteLine(name.EndsWith('n'));
        //String Comparison
        Console.WriteLine(name == surname);
        Console.WriteLine(name != surname);
        Console.WriteLine(name.CompareTo(surname));
        Console.WriteLine(name.CompareTo(name));
        Console.WriteLine(name.CompareTo("John"));
        Console.WriteLine(name.CompareTo("Jane"));
        Console.WriteLine(surname.CompareTo("John"));
        //Trim Operations
        Console.WriteLine(name.Trim());
        Console.WriteLine(name.TrimStart());
        Console.WriteLine(name.TrimEnd());
        //Split Operations
        Console.WriteLine(name.Split(' '));
        Console.WriteLine(name.Split(' ')[0]);
        Console.WriteLine(name.Split(' ')[1]);
        //Join Operations
        Console.WriteLine(string.Join(" ", name, surname));
    }
}
