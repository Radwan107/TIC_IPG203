using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 
namespace StudentManagement
{
    // فئة لإدارة الأشخاص وإظهار تعدد الأشكال
    public class PersonManager
    {
        public static int TotalPersons { get; private set; } = 0;

        private List<Person> _people = new List<Person>();

        public void AddPerson(Person p)
        {
            if (p != null)
            {
                _people.Add(p);
                TotalPersons++; // عداد ساكن
            }
        }

        public void ShowAll()
        {
            Console.WriteLine("\n--- All Persons ---");

            foreach (var p in _people)
            {
                // هون يظهر تعدد الأشكال
                p.DisplayInfo();
            }
        }

        public List<Person> GetAll()
        {
            return _people;
        }


       

    }
}
