using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    internal class Lecturer : Person
    {
        private string lecturerId;
        private string matkul;
        public string LecturerId
        {
            get { return lecturerId; }
            set { lecturerId = value;}
        }
        public string Matkul
        {
            get { return matkul; }
            set { matkul = value;}
        }
        public void DisplayLecturer()
        {
            DisplayPerson();
            Console.WriteLine("Lecturer ID : " + lecturerId);
            Console.WriteLine("Matkul      :" + matkul);
        }
        public Lecturer(string name, int age, string lecturerId, string matkul) : base(name, age)
        {
            this.lecturerId = lecturerId;
            this.matkul = matkul;
        }
    }
}
