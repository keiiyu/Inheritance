using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    internal class Person
    {
        protected string name;
        protected int age;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public int Age
        {
            get { return age; } 
            set { age = value; }
        }
        public void DisplayPerson()
        {
            Console.WriteLine("Name     : " + name);
            Console.WriteLine("Age  : " + age);
        }
        public Person(string name, int age)
        {
            this.name = name;
            this.age = age;
        }
    }
}
