using System;
using System.Collections.Generic;
using System.Text;

namespace TopLevelStatements1
{
    internal class Reservoir
    {
        private double _volume;
        private string _material;
        private bool _isFull = false;

        Reservoir()
        {
            _volume = 0;
            _material = "None";
        }
        Reservoir(double volume)
        {
            _volume = volume;
            _material = "None";
        }
        Reservoir(double volume, string material)
        {
            _volume = volume;
            _material = material;
        }
        Reservoir(double volume, string material, bool isFull)
        {
            _volume = volume;
            _material = material;
            _isFull = isFull;
        }
        public void Fill()
        {
            if (!_isFull)
            {
                Console.WriteLine("Reservoir was filled");
                _isFull =true;
            }
            else
            {
                Console.WriteLine("Reservoir overfilled");
            }
        }
        public void Devastation()
        {
            Console.WriteLine("Reservoir is devastated now");
            _isFull = false;
        }
    }
}
