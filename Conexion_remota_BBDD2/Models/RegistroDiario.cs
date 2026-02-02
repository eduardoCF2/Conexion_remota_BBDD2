using System.Text.Json.Serialization; // Importante: Usamos System.Text.Json

namespace Conexion_remota_BBDD2.Models
{
    public class RegistroDiario
    {
        // En Supabase la columna se llamará 'id'
        [JsonPropertyName("id")]
        public int Id { get; set; }

        // En Supabase la columna se llamará 'fecha'
        [JsonPropertyName("fecha")]
        public DateTime Fecha { get; set; }

        [JsonPropertyName("nota")]
        public string Nota { get; set; }

        [JsonPropertyName("nivel_actividad")]
        public int NivelActividad { get; set; }

        [JsonPropertyName("nivel_energia")]
        public int NivelEnergia { get; set; }
    }
}