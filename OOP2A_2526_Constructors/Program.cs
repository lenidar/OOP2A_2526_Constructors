using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP2A_2526_Constructors
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student Ivan = new Student();
            Student Luis = new Student("Cawa", "Luis", 20, 'm');

            Console.WriteLine(Luis.GetID());
            Console.WriteLine(Luis.GetFullName());
            Console.WriteLine(Luis.GetGender());

            Ivan = new Student(779952, "Ivan", "Gaspar", 20, 'M');
            Console.WriteLine(Ivan.GetID());
            Console.WriteLine(Ivan.GetFullName());
            Console.WriteLine(Ivan.GetGender());
        }
    }
}
