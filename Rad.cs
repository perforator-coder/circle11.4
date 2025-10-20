using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace circle11._4
{
    internal class Rad
    {
        private double rad;
        private bool error;

        public Rad(int input_rad) { 
            Radius = input_rad
        }

        public double Radius {
            get { return rad; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Ошибка: радиус не может быть отрицательным.");
                    error = true;
                }
                else
                {
                    rad = Math.PI * (value * value);
                    error = false;
                }
            }
        }
        public double Radis() {
            if (error == false)
            {
                Console.WriteLine($"Площадь круга: {rad}");
                return rad;
            }
            else {
                return 0;
            }
        }
    }
}
