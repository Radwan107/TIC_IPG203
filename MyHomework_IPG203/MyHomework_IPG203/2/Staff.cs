using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement
{


    public class Staff : Person
    {
        private string _department;

        public string Department
        {
            get { return _department; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _department = value;
            }
        }

        public Staff(string name, int age, string department)
            : base(name, age)
        {
            Department = department;
        }

        public override string GetRole()
        {
            return "Staff";
        }
    }
}
