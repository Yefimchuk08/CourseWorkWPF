using System.Collections.Generic;
using System.Text.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseWorkWPF
{
    public abstract class AbstractVehicle
    {
        public int Id { get; set; }

        public string Brand { get; set; } = "";
        public string Model { get; set; } = "";

        public int Year { get; set; }

        public double Price { get; set; }

        public int Mileage { get; set; }

        public string Description { get; set; } = "";

        public abstract string GetDetails();
    }
}