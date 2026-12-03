using System.Text;
using Microsoft.Extensions.Primitives;

namespace CSharp002;

class Program
{
    static void Main()
    {
        //Can accept value or null
        Nullable<int> age = 60;
        Console.WriteLine($"Age:{age}");

        short? s1 = null;
        short s2 = 20;
        //s1 = s2; //will not cause error
        //s2 = s1; // Will cause an error as it is not featured Nullable
        //Handle Exception
        // if(s1 != null)
        // {
        //     s2 = (short)s1;
        // }
        // else
        // {
        //     s2 = 0;
        // }//We can use internal operator
        s2 = s1 !=null ? (short)s1 : (short)0;
        Console.WriteLine(s2);
        s1 = 960;
        //HasValue() is for nullable types
        s2 = s1.HasValue ? s1.Value: (short)0;
        Console.WriteLine(s2);
        int x = 10, y = 20, z = 0;
        z = x > y ? x : y;
        Console.WriteLine($"z: {z}");

        //Object is a reference type
        Object o = "Mag";
        Console.WriteLine($"Object Type: {o.GetType()}");
        o = 45.66577f;
        Console.WriteLine($"Object Type: {o.GetType()}");
        o = 45.66577m;
        Console.WriteLine($"Object Type: {o.GetType()}");
        o = 45.66577;
        Console.WriteLine($"Object Type: {o.GetType()}");
        stringBuilder();
    }

    static void stringBuilder()
    {
        StringBuilder sb = new StringBuilder("Hello");
        sb.Append(" Magdy Mohamed Elshrief");
        Console.WriteLine(sb.ToString());
        sb.AppendLine(); // Adds a newline
        sb.AppendFormat("Year: {0}", 2026);
        sb.Replace("Magdy","Ahmed");
        Console.WriteLine(sb.ToString());
    }
    static void Casting()
    {
        Int32 x= 10;
        Int16 y = 16;
        Int16 z = 50;
        //implicit conversion (casting)
        x = y;
        Console.WriteLine($"X:{x}");
        //We cannot say y = x;
        //y = x; need explicit casting
        x = 32768;
        checked // will cause exception as there is data loss [Overflow Exception]
        {
            //y = (Int16)x;
            //if there is several check and i need to exclude one 
            unchecked
            {
                z = (Int16)x;//Will not be checked
            }
        }
        Console.WriteLine($"Y:{y}");
        //For Casting and Check we can use Convert
        x = 32767;
        Int16 r = Convert.ToInt16(x);
        Console.WriteLine($"r:{r}");
        //Best to convert string to any datatype we use Parse
        string num = "32767";
        y = short.Parse(num);
        Console.WriteLine($"Parsed string to Y: {y}");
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
