using System;

namespace websimulador.Model
{
    // Modelo que representa los datos enviados desde la app MAUI y guardados en Supabase.
    public class SensorData
    {
        public int Id { get; set; }
        public string? DeviceId { get; set; }
        public double? Temperature { get; set; }
        public double? Humidity { get; set; }
        public DateTime? CreatedAt { get; set; }
        // Añadir más propiedades según la tabla en Supabase si es necesario
    }
}
