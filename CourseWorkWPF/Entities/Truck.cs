using System;
using System.Collections.Generic;
using System.Text;

namespace CourseWorkWPF
{
    public class Truck : Vehicle
    {
        public int LoadCapacity { get; set; }

        public int Axles { get; set; }

        public override string GetDetails()
        {
            return $"Truck: {Brand} {Model}, Axles: {Axles}";
        }
    }
}