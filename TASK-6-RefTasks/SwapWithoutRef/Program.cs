using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwapWithoutRef
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TASK1();
            TASK2();
        }
        static void TASK2()
        {
            Console.WriteLine("TASK2");
            Person Otto = new Person("Otto" ,15);
            Person Maria = new Person("Maria", 24);

            Console.WriteLine($"Source: \n Person 1: {Otto.name} {Otto.age} \n Person 2: {Maria.name} {Maria.age} ");
            Otto.ResetPersonWithoutRef(Otto.name,  Otto.age);
            Console.WriteLine($"\n Person 1 is null (reset without a ref ): name: {Otto.name} age: {Otto.age}");
            Maria.ResetPersonWithRef(ref Maria.name,ref Maria.age);
            Console.WriteLine($"\n Person 2 is null (reset with ref ): name: {Maria.name} age: {Maria.age}");
            Otto.name = "Peter";
            Otto.age = 30;
            Console.WriteLine($"\n Changing without ref person 1: Name: {Otto.name} Age: {Otto.age} ");
        }
        static void TASK1()
        {
            Console.WriteLine("Task1");
            int x = 1;
            int y = 2;
            Console.WriteLine($"Before SwapWithoutRef \n X: {x} Y: {y}");
            SwapWithoutRef( x, y);
            Console.WriteLine($"After SwapWithoutRef \n X: {x} Y: {y}");
            Console.WriteLine($"Before SwapWithRef \n X: {x} Y: {y}");
            SwapWithRef(ref x,ref y);
            Console.WriteLine($"After SwapWithRef \n X: {x} Y: {y}");
        }
        static void SwapWithRef(ref int a,ref int b)
        {
            Console.WriteLine($"Inside SwapWithRef:\n A: {a} B: {b}");
            (a , b) = (b , a);
        }
        static void SwapWithoutRef(int a,int b)
        {
            Console.WriteLine($"Inside SwapWithoutRef:\n A: {a} B: {b}");
            (a, b) = (b, a);
        }
    }
}
