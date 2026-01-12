using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopsExample_studentgrade_calulation
{
    internal class student
    {
        public void getstudentinfo(int sid, string sname)
        {
            Console.WriteLine("student id is:" + sid);
            Console.WriteLine("student name is:" + sname);
        }
        public void getresults(int m1, int m2, int m3)
        {
            int totmarks = m1 + m2 + m3;
            int avg = totmarks / 3;
            if (m1 < 35 || m2 < 35 || m3 < 35)
            {
                Console.WriteLine("result is fail");
            }
            else if (avg >= 60)
            {
                Console.WriteLine("first class");
            }
            else if (avg >= 50)
            {
                Console.WriteLine("second class");
            }
            else
            {
                Console.WriteLine("third class");

            }
        }
    }
}