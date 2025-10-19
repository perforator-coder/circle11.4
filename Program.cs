using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace circle11._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Rad Input_class = new Rad();
            Console.Write("Введите радиус круга:");
            if (int.TryParse(Console.ReadLine(), out int input_rad) == false) {
                Console.WriteLine("Ошибка:Не корректный ввод.");
                return;
            }
            Input_class.Radius = input_rad;
            Input_class.Radis();
        }
    }
}
