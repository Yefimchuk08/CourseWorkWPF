using System;
using System.Collections.Generic;
using System.Text;

namespace CourseWorkWPF
{
    public class Motorcycle : Vehicle
    {
        public string BikeType { get; set; }

        public int EngineCapacity { get; set; }

        public override string GetDetails()
        {
            return $"Motorcycle: {Brand} {Model}, {EngineCapacity}cc";
        }
    }
}