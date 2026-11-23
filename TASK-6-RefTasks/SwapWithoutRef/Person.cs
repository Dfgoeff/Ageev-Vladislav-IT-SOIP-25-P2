using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwapWithoutRef
{
    internal class Person
    {
        public string name;
        public int age;

        public Person(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        public void ResetPersonWithoutRef(string Name, int? Age)
        {
            Console.WriteLine($"Inside ResetPersonWitoutRef: \n Name: {Name} Age: {Age}");
            Name = null;
            Age = null;
        }
        public void ResetPersonWithRef(ref string Name,ref int Age)
        {
            Console.WriteLine($"Inside ResetPersonWithRef: \n Name: {Name} Age: {Age}");
            Name = null;
            Age = Convert.ToInt32(null);
        }
    }
}
