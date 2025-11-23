using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktik15_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Robot robot = new Robot("Пулька");

            robot.Work();
            robot.Work();
            robot.Charger();
            robot.Work();
        }
    }
}
