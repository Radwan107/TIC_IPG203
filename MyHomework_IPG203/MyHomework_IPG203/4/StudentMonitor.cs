using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 

namespace StudentManagement
{
    // تفويض للتبليغ عن طالب معدله منخفض
    public delegate void LowGPAHandler(Student s);

    public class StudentMonitor
    {
        // هاد الحدث بيشتغل لما يكون الطالب معدلو منخفض
        public event LowGPAHandler OnLowGPA;

         public void CheckStudents(List<Person> people)
        {
            foreach (var p in people)
            {
                if (p is Student st)
                {
                    if (st.GPA < 2.0)
                    {
                        // هون ل اطلاق  لحدث
                        OnLowGPA?.Invoke(st);
                    }
                }
            }
        }
    }
}

