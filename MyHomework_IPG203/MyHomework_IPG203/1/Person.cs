using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace StudentManagement
{
    public abstract class Person : IPerson
    {
        private static int _nextId = 1;

        private int _id;
        private string _name;
        private int _age;

        public int Id
        {
            get { return _id; }    
        }

        public string Name
        {
            get { return _name; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _name = value;
            }
        }

        public int Age
        {
            get { return _age; }
            set
            {
                if (value >= 0)
                    _age = value;
            }
        }

        protected Person(string name, int age)
        {
            _id = _nextId;
            _nextId++;

            Name = name;
            Age = age;
        }

        public abstract string GetRole();

        // لعررض المعلومات
        public void DisplayInfo()
        {
            Console.WriteLine($"ID: {Id}, Name: {Name}, Age: {Age}, Role: {GetRole()}");
        }
    }
}
