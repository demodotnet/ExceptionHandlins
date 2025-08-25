using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionHandlins
{
    /*
     * What is Abstraction:
     * Hiding the unwanted data is called as Abstraction 
     * Abstraction of two types
     * 1)Data Abstraction
     * 2)Method Abstraction
     * 
     * Data Abstraction: Hiding the unwanted data is nothing but data abstraction
     * 
     * Method Abstraction:
     * Hiding unwanted method is called as method abstraction.
     */
    class Employee
    {
        int eno;
        string ename;
        string designation;
        double esal;
        internal Employee(int eno, string ename, string designation, double esal)
        {
            this.eno = eno;
            this.ename = ename;
            this.designation = designation;
            this.esal = esal;
        }
        internal  void Display()
        {
            Console.WriteLine("Emp num is " + eno);
            Console.WriteLine("Emp name is" + ename);
            Console.WriteLine("Emp designation is "+designation);
            Console.WriteLine("Emp sal is "+esal);
        }
        internal void Hike()
        {
            double incsal = esal * 10 / 100;
            esal = incsal + esal;
            Console.WriteLine("Employee number is " + eno + "Employee name is " + ename + "upadated salary is" + esal);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp = new Employee(111, "Jonathan", "Software Engineer", 25000);
            emp.Display();
          //  emp.Hike();

        }
    }
}
