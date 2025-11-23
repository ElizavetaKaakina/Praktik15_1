using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktik15_1
{
    internal class Robot : IWorker, ICharger
    {
        public string Name {  get; set; }
        public int Energy { get; set; }

        public Robot(string name) 
        { 
            Name = name;
            Energy = 100;
        }
        public void Work()
        {
            if(Energy > 0)
            {
                Energy = Math.Max(0, Energy - 20);
                Console.WriteLine($"{Name} работает. Энергия: {Energy}");
            }
            else
            {
                Console.WriteLine($"{Name} разряжен!");
            }
        }
        public void Charger()
        {
            Energy = Math.Min(100, Energy + 50);
            Console.WriteLine($"{Name} заряжается. Энергия: {Energy}");
        }
    }
}
