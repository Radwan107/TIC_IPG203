using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

    namespace StudentManagement
    {
    // كلاس الطلاب
        public class Student : Person
        {
            private double _gpa;
            private string _level;

            public double GPA
            {
                get { return _gpa; }
                set
                {
                    if (value >= 0 && value <= 4)
                        _gpa = value;
                }
            }

            public string Level
            {
                get { return _level; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        _level = value;
                }
            }

            public Student(string name, int age, double gpa, string level)
                : base(name, age)
            {
                GPA = gpa;
                Level = level;
            }

            public override string GetRole()
            {
                return "Student";
            }
        }
    }


