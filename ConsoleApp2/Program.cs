using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Car car = new Car();
            Console.WriteLine("please enter your car speed :");
            car.Carspeed = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"Speed is {car.Carspeed}");
            Console.ReadKey();

        }
    }
}
