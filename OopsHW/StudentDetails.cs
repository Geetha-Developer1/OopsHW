using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsHW
{
    class student
    {
        int sid;
        string sname;
        int sage;
        public student(int id,string name,int age)
        {
            sid = id;
            sname = name;
            if (age <= 60 && age >= 18)
                sage = age;
            else
                sage = 18;
        }
        public void display()
        {
            Console.WriteLine("Student ID:" + sid);
            Console.WriteLine("Student Name:" + sname);
            Console.WriteLine("Student Age:" + sage);
        }
    }
    internal class StudentDetails
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Student ID:");
            int id=int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Student Name:");
          string name = Console.ReadLine();
            Console.WriteLine("Enter Student Age:");
            int age = int.Parse(Console.ReadLine());
            student obj=new student(id,name,age);
            Console.WriteLine("-----------------------Entered Details:");
            obj.display();
        }
    }
}
