using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace StudentManagement
{

    //كلاس المعلمين
    public class Teacher : Person
    {
        private string _subject;
        private int _experienceYears;

        public string Subject
        {
            get { return _subject; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _subject = value;
            }
        }

        public int ExperienceYears
        {
            get { return _experienceYears; }
            set
            {
                if (value >= 0)
                    _experienceYears = value;
            }
        }

        public Teacher(string name, int age, string subject, int years)
            : base(name, age)
        {
            Subject = subject;
            ExperienceYears = years;
        }

        public override string GetRole()
        {
            return "Teacher";
        }
    }
}
