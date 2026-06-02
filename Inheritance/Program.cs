using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person person = new Person("Mike", 20);
            person.DisplayPerson();
            Lecturer l = new Lecturer("Thomas", 35, "190302", "Math");
            l.DisplayLecturer();
            Student s = new Student("Sara", 19, "10506", "sara1234@amikom.ac.id");
            s.DisplayStudent();
            Console.ReadKey();
        }
    }
}
