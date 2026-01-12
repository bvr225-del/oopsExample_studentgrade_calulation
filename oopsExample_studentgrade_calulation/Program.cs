using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopsExample_studentgrade_calulation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            student obj = new student();
            Console.WriteLine("enter student id:");
            int sid = int.Parse(Console.ReadLine());
            Console.WriteLine("enter stuent name:");
            string sname = Console.ReadLine();
            obj.getstudentinfo(sid, sname);
            Console.WriteLine("enter m1 marks:");
            int m1 = int.Parse(Console.ReadLine());
            Console.WriteLine("enter m2 marks:");
            int m2 = int.Parse(Console.ReadLine());
            Console.WriteLine("enter m3 marks:");
            int m3 = int.Parse(Console.ReadLine());
            obj.getresults(m1, m2, m3);
            Console.ReadLine();
        }
    }
}
