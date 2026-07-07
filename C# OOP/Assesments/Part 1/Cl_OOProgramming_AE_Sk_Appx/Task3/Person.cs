using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Task3
{
    public abstract class Person

    {
        
        protected string _name;
        public Person() { }

        public Person(string name)
        {
            //TODO: 1, initialise _name field
            _name = name;
        }

        public abstract void PrintDetails();

        public class Student : Person
        {
            private string[] _subjects;

            //TODO 2, add constructor to student class

            public Student(string name, string[] subjects) : base(name)
            {
                _subjects = subjects;

            }
            public override void PrintDetails()

            {

                //  TODO: 3, print details to console

                Console.WriteLine($"Hi my name is {_name}, and i am studying {string.Join(", ", _subjects)}.");
            }

            public class Teacher : Person

            {

                private string _faculty;

                //TODO: 4, add constructor

                public Teacher(string name, string faculty) : base(name)

                {

                    _faculty = faculty;

                }

                public override void PrintDetails()

                {

                    //TODO: 5, print details to console

                    Console.WriteLine($"Hi my name is {_name} and I teach in the {_faculty} faculty.");

                }

            }


        }
    }
}
