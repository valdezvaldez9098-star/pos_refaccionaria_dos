using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace POS_Refaccionaria.Models
{
    public class ApiResponse<T>
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("data")]
        public T Data { get; set; }

        [JsonPropertyName("error")]
        public string Error { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }
    }

    public class LoginRequest
    {
        [JsonPropertyName("usuario")]
        public string Usuario { get; set; }

        [JsonPropertyName("password")]
        public string Password { get; set; }
    }

    public class Usuario
    {
        [JsonPropertyName("id_usuarios")]
        public int IdUsuarios { get; set; }

        [JsonPropertyName("nombre_completo")]
        public string NombreCompleto { get; set; }

        [JsonPropertyName("fk_usuario_tipo")]
        public int FkUsuarioTipo { get; set; }

        [JsonPropertyName("fk_empleado")]
        public int FkEmpleado { get; set; }

        [JsonPropertyName("activo")]
        public bool Activo { get; set; }

        [JsonPropertyName("telefono")]
        public string Telefono { get; set; }
    }

    public class Producto
    {
        [JsonPropertyName("id_productos")]
        public int IdProductos { get; set; }

        [JsonPropertyName("nombre")]
        public string? Nombre { get; set; }

        [JsonPropertyName("codigo_barras")]
        public string? CodigoBarras { get; set; }

        [JsonPropertyName("precio_venta")]
        public decimal PrecioVenta { get; set; }

        [JsonPropertyName("precio_compra")]
        public decimal PrecioCompra { get; set; }

        [JsonPropertyName("stock_actual")]
        public int StockActual { get; set; }

        [JsonPropertyName("stock_minimo")]
        public int StockMinimo { get; set; }

        [JsonPropertyName("stock_maximo")]
        public int StockMaximo { get; set; }

        [JsonPropertyName("descripcion")]
        public string? Descripcion { get; set; }

        [JsonPropertyName("marca_nombre")]
        public string? MarcaNombre { get; set; }

        [JsonPropertyName("categoria_nombre")]
        public string? CategoriaNombre { get; set; }

        [JsonPropertyName("unidad_medida")]
        public string? UnidadMedida { get; set; }

        [JsonPropertyName("proveedor_nombre")]
        public string? ProveedorNombre { get; set; }

        [JsonPropertyName("proveedor_id")]
        public int? ProveedorId { get; set; }

        // Propiedades adicionales para crear/editar
        [JsonIgnore]
        public int FkProveedor { get; set; }

        [JsonIgnore]
        public int FkMarca { get; set; }

        [JsonIgnore]
        public int FkCategoria { get; set; }

        [JsonIgnore]
        public int FkUnidadMedida { get; set; }

        // Constructor para inicializar propiedades
        public Producto()
        {
            Nombre = string.Empty;
            CodigoBarras = string.Empty;
            Descripcion = string.Empty;
            MarcaNombre = string.Empty;
            CategoriaNombre = string.Empty;
            UnidadMedida = string.Empty;
        }
    }

    public class Cliente
    {
        [JsonPropertyName("id_clientes")]
        public int IdClientes { get; set; }

        [JsonPropertyName("nombre")]
        public string Nombre { get; set; }

        [JsonPropertyName("rfc")]
        public string Rfc { get; set; }

        [JsonPropertyName("limite_credito")]
        public decimal LimiteCredito { get; set; }

        [JsonPropertyName("saldo_actual")]
        public decimal SaldoActual { get; set; }

        [JsonPropertyName("telefono")]
        public string Telefono { get; set; }

        [JsonPropertyName("correo_electronico")]
        public string CorreoElectronico { get; set; }

        [JsonPropertyName("calle")]
        public string Calle { get; set; }

        [JsonPropertyName("colonia")]
        public string Colonia { get; set; }

        [JsonPropertyName("ciudad")]
        public string Ciudad { get; set; }

        [JsonPropertyName("estado")]
        public string Estado { get; set; }

        [JsonPropertyName("codigo_postal")]
        public string CodigoPostal { get; set; }
    }

    public class Venta
    {
        [JsonPropertyName("id_ventas")]
        public int IdVentas { get; set; }

        [JsonPropertyName("folio")]
        public string Folio { get; set; }

        [JsonPropertyName("fecha_ventas")]
        public DateTime FechaVentas { get; set; }

        [JsonPropertyName("total_neto")]
        public decimal TotalNeto { get; set; }

        [JsonPropertyName("cliente_nombre")]
        public string ClienteNombre { get; set; }

        [JsonPropertyName("empleado_nombre")]
        public string EmpleadoNombre { get; set; }

        [JsonPropertyName("forma_pago")]
        public string FormaPago { get; set; }

        [JsonPropertyName("tipo_ventas")]
        public string TipoVentas { get; set; }
    }

    public class VentaItem
    {
        [JsonPropertyName("fk_productos")]
        public int FkProductos { get; set; }

        [JsonPropertyName("cantidad_productos")]
        public int CantidadProductos { get; set; }

        [JsonPropertyName("precio_unitario")]
        public decimal PrecioUnitario { get; set; }

        [JsonPropertyName("importe_total")]
        public decimal ImporteTotal { get; set; }

        // Propiedades adicionales para la UI
        public string ProductoNombre { get; set; }
        public string CodigoBarras { get; set; }
    }

    public class VentaRequest
    {
        [JsonPropertyName("sub_total")]
        public decimal SubTotal { get; set; }

        [JsonPropertyName("impuestos")]
        public decimal Impuestos { get; set; }

        [JsonPropertyName("total_neto")]
        public decimal TotalNeto { get; set; }

        [JsonPropertyName("descuentos")]
        public decimal Descuentos { get; set; }

        [JsonPropertyName("efectivo_recibido")]
        public decimal EfectivoRecibido { get; set; }

        [JsonPropertyName("cambio")]
        public decimal Cambio { get; set; }

        [JsonPropertyName("fk_ventas_tipo")]
        public int FkVentasTipo { get; set; } = 1;

        [JsonPropertyName("fk_cliente")]
        public int? FkCliente { get; set; }

        [JsonPropertyName("fk_empleados")]
        public int FkEmpleados { get; set; }

        [JsonPropertyName("fk_metodo_pago")]
        public int FkMetodoPago { get; set; } = 1;

        [JsonPropertyName("items")]
        public List<VentaItem> Items { get; set; } = new List<VentaItem>();
    }
}