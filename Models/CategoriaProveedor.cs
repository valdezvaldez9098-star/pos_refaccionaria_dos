using System.Text.Json.Serialization;

namespace POS_Refaccionaria.Models
{
    public class CategoriaProveedor
    {
        [JsonPropertyName("id_proveedor_categoria")]
        public int IdProveedorCategoria { get; set; }

        [JsonPropertyName("nombre")]
        public string Nombre { get; set; } = string.Empty;
    }
}