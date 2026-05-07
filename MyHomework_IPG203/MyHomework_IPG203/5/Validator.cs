using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement
{
    
    public static class Validator
    {
        public static bool IsValidName(string name)
        {
            //  بتفحصا اذا فارغة
            bool isValid = !string.IsNullOrWhiteSpace(name);

            return  isValid;
        }

        public static bool IsValidAge(int age)
        {
            //  حدود العمر
            bool resultAge = age >= 0 && age <= 120;

            return resultAge;
        }

      
    }
}
