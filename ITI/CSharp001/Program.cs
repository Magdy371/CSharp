using System;
namespace CSharp001;

class Program
{
    static void Main()
    {
        myWelcome();
        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.Black;
        myWelcome();
        byte b=5; //1byte-> 8bit there is no sign bit, so the range is 0 to 255
        sbyte sb=10; //1byte-> 8bit[1 bit for sign, 7 bit for value] -128 to 127
        short s=15; //2byte-> 16bit[1 bit for sign, 15 bit for value] -32768 to 32767
        ushort us=20; //2byte-> 16bit there is no sign bit, so the range is 0 to 65535
        int i=25; //4byte-> 32bit[1 bit for sign, 31 bit for value] -2147483648 to 2147483647
        uint ui=30; //4byte-> 32bit there is no sign bit, so the range is 0 to 4294967295
        long l=35; //8byte-> 64bit[1 bit for sign, 63 bit for value] -9223372036854775808 to 9223372036854775807
        ulong ul=40; //8byte-> 64bit there is no sign bit, so the range is 0 to 18446744073709551615
        Console.WriteLine($"b={b}, sb={sb}, s={s}, us={us}, i={i}, ui={ui}, l={l}, ul={ul}");

        float f=50.5f; //4byte-> 32bit[1 bit for sign, 8 bit for exponent, 23 bit for mantissa] -3.4028235E+38 to 3.4028235E+38
        double d=45.5; //8byte-> 64bit[1 bit for sign, 11 bit for exponent, 52 bit for mantissa] -1.7976931348623157E+308 to 1.7976931348623157E+308
        decimal dec=55.5m; //16byte-> 128bit[1 bit for sign, 96 bit for mantissa, 1 bit for exponent] -792281625142643375935439 its best for financial calculations
        Console.WriteLine($"d={d}, f={f}, dec={dec}");

        char c='A'; //2byte-> 16bit[1 bit for sign, 15 bit for value] -32768 to 32767
        string str="Hello World!"; //2byte-> 16bit[1 bit for sign, 15 bit for value] -32768 to 32767
        Console.WriteLine($"c={c}, str={str}");
        bool bl=true; //1byte-> 8bit[1 bit for sign, 7 bit for value] -128 to 127
        Console.WriteLine($"bl={bl}");

        //CTS: Common Type System is a set of rules that define how types are declared, used, and managed in the .NET framework. 
        //It ensures that objects written in different programming languages can interact with each other.
        //[Value Types, Reference Types, Pointer Types]
        //1- Value Types: These types hold data directly. They are stored in the stack memory. Examples include int, float, bool, char, etc.
        //2- Reference Types: These types store references to their data (objects), which are stored in the heap memory. Examples include string, arrays, class objects, etc.
        //3- Pointer Types: These types hold the memory address of another type. They are used in unsafe code blocks and are not commonly used in high-level programming. Examples include int*, char*, etc.
        Object obj=100; //4byte-> 32bit[1 bit for sign, 31 bit for value] -2147483648 to 2147483647
        Console.WriteLine($"obj={obj}");
        Object obj2="Hello World!"; //2byte-> 16bit[1 bit for sign, 15 bit for value] -32768 to 32767
        Console.WriteLine($"obj2={obj2}");

    }
    static void myWelcome()
    {
        Console.WriteLine("welcome!");
    }
}
