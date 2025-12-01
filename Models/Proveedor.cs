using System.Text.Json.Serialization;

namespace POS_Refaccionaria.Models
{
    public class Proveedor
    {
        [JsonPropertyName("id_proveedores")]
        public int IdProveedores { get; set; }

        [JsonPropertyName("nombre")]
        public string? Nombre { get; set; }

        [JsonPropertyName("rfc")]
        public string? Rfc { get; set; }

        [JsonPropertyName("telefono")]
        public string? Telefono { get; set; }

        [JsonPropertyName("correo_electronico")]
        public string? CorreoElectronico { get; set; }

        [JsonPropertyName("calle")]
        public string? Calle { get; set; }

        [JsonPropertyName("colonia")]
        public string? Colonia { get; set; }

        [JsonPropertyName("ciudad")]
        public string? Ciudad { get; set; }

        [JsonPropertyName("estado")]
        public string? Estado { get; set; }

        [JsonPropertyName("codigo_postal")]
        public string? CodigoPostal { get; set; }

        [JsonPropertyName("categoria_nombre")]
        public string? CategoriaNombre { get; set; }

        // Propiedades adicionales para crear/editar
        [JsonIgnore]
        public int FkProveedorCategoria { get; set; }

        public Proveedor()
        {
            Nombre = string.Empty;
            Rfc = string.Empty;
            Telefono = string.Empty;
            CorreoElectronico = string.Empty;
            Calle = string.Empty;
            Colonia = string.Empty;
            Ciudad = string.Empty;
            Estado = string.Empty;
            CodigoPostal = string.Empty;
            CategoriaNombre = string.Empty;
        }
    }
}