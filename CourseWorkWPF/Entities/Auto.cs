using System;
using System.Collections.Generic;
using System.Text;

namespace CourseWorkWPF
{
    public class Auto : Vehicle
    {
        public string CarType { get; set; }

        public int Doors { get; set; }

        public override string GetDetails()
        {
            return $"Car: {Brand} {Model}, Type: {CarType}, Doors: {Doors}";
        }
    }
}