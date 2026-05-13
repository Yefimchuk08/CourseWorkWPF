using System;
using System.Collections.Generic;
using System.Text;

namespace CourseWorkWPF
{
    public class Van : Vehicle
    {
        public int Seats { get; set; }

        public int LoadCapacity { get; set; }

        public override string GetDetails()
        {
            return $"Van: {Brand} {Model}, Seats: {Seats}";
        }
    }
}