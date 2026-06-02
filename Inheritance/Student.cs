using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    internal class Student : Person
    {
        private string studentId;
        private string gmail;
        public string StudentId
        {
            get { return studentId; }
            set { studentId = value; }
        }
        public string Gmail
        {
            get { return gmail; }
            set { gmail = value; }
        }
        public void DisplayStudent()
        {
            DisplayPerson();
            Console.WriteLine("Student ID : " + studentId);
            Console.WriteLine("Gmail      : " + gmail);
        }
        public Student(string name, int age, string studentId, string gmail) : base(name, age)
        {
            this.studentId = studentId;
            this.gmail = gmail;
        }
    }
}
