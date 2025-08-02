using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    class Car:DMyrulls
    {

        private int Speed ;

        public int Carspeed {
            get
            {
                return Speed ;
            }
            set
            {
                if (value > 200)
                {

                    Console.WriteLine("!!!");
                    Speed = 0;

                }
                else
                {
                    Console.WriteLine("mashalla");
                    Speed = value;
                }
            }
        }

        public int speednums(int speednums)
        {
            throw new NotImplementedException();
        }
    }
}
