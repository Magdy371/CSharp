using Microsoft.Extensions.Primitives;

namespace CSharp002;

class Program
{
    static void Main()
    {
        
    }
    static void ReadLine()
    {
        Console.Write("Enter Your age : ");
        int age = int.Parse(Console.ReadLine() ?? throw new InvalidOperationException("No age was entered."));
        Console.WriteLine($"Your age is: {age}");
        char first = 'a';
        char second = 'A';
        int x = first;
        int y = second;
        Console.WriteLine($"Lower Case ASCII: {x}, Upper Case ASCII: {y}");
        
    }
    static void WriteData()
    {
        int x = 1000, y=200; 
        decimal salary = 22234.45554m;
        Console.WriteLine($"Salary:{salary:f5} \t x:{x} \t y:{y}");
        string filePath = @"\newFolder\new\tags"; //we needed to add "@"to ignore scape characters [verbatim string]
        Console.WriteLine($"filePathe: {filePath}");
    }
    static void StringType()
    {
        //String is a reference type but act as a value equality
        string s1 = "Mag";
        string s2 = "Men";//String is immutable type
        Console.WriteLine(s2[0]);
        //s2[0]="y"; this will cause an error as string is immutable
        Console.WriteLine($"s1:{s1}, s2{s2}");
        s1 = s2;
        Console.WriteLine("==After Equality===");
        Console.WriteLine($"s1:{s1}, s2{s2}");
        s1 = "Rag";
        Console.WriteLine($"After Update s1 reference s2 still as it is as String acts like a value equality");
        Console.WriteLine($"s1:{s1}, s2{s2}");   
    }
    static void difBetweenValAndRefTypes(string[] args)
    {

        #region Value Types
        int a = 10; //stack
        Console.WriteLine($"a={a}");
        int y = a; //copy value
        Console.WriteLine($"y={y}");
        a = y;
        Console.WriteLine($"a={a}");
        Console.WriteLine(default(int));
        Console.WriteLine(default(float));
        #endregion

        #region Reference Types
        int[] arr1 = {10, 20, 30, 40, 50};
        for (int i = 0; i < arr1.Length; i++)
        {
            Console.WriteLine($"indexArr1->{i} = {arr1[i]}");
        }
        int[] arr2 = {5,6};
        for(int i=0; i < arr2.Length; i++)
        {
            Console.WriteLine($"indexArr2->{i} = {arr2[i]}");
        }
        arr1 = arr2;
        Console.WriteLine("After Equality");
        for (int i = 0; i < arr1.Length; i++)
        {
            Console.WriteLine($"index->{i} = {arr1[i]}");
        }
        arr1[1] = 455;
        Console.WriteLine("===Array 2 after updating arr 1 second index that has same reference===");
        for(int i=0; i < arr2.Length; i++)
        {
            Console.WriteLine($"index->{i} = {arr2[i]}");
        }
        #endregion
    }
}
