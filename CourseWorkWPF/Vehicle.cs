using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using CourseWorkWPF.Entities;

namespace CourseWorkWPF
{
    public class Vehicle : AbstractVehicle
    {
        public double Price { get; set; }

        public string Country { get; set; }
        public string EngineType { get; set; }
        public string Transmission { get; set; }

        // 🔥 ENUM тип транспорту (дуже важливо для фільтрів і UI)
        public VehicleType Type { get; set; }

        public string UrlImagesJson { get; set; }

        [NotMapped]
        public List<string> UrlImages
        {
            get
            {
                if (string.IsNullOrEmpty(UrlImagesJson))
                    return new List<string>();

                return JsonSerializer.Deserialize<List<string>>(UrlImagesJson) ?? new List<string>();
            }
            set
            {
                UrlImagesJson = JsonSerializer.Serialize(value);
            }
        }

        public override string GetDetails()
        {
            return $"{Brand} {Model} ({Year}) - {Price}$ [{Type}]";
        }
    }
}