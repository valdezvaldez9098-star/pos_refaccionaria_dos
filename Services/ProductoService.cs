using System.Collections.Generic;
using System.Threading.Tasks;
using POS_Refaccionaria.Models;

namespace POS_Refaccionaria.Services
{
    public class ProductoService
    {
        private readonly ApiService _apiService;

        public ProductoService()
        {
            _apiService = new ApiService();
        }

        public async Task<ApiResponse<List<Producto>>> ObtenerProductosAsync(string? busqueda = null, int? categoriaId = null, int? marcaId = null)
        {
            var endpoint = "/productos";
            var parameters = new List<string>();

            if (!string.IsNullOrEmpty(busqueda))
                parameters.Add($"busqueda={busqueda}");
            if (categoriaId.HasValue)
                parameters.Add($"categoria_id={categoriaId}");
            if (marcaId.HasValue)
                parameters.Add($"marca_id={marcaId}");

            if (parameters.Count > 0)
                endpoint += "?" + string.Join("&", parameters);

            return await _apiService.GetAsync<List<Producto>>(endpoint);
        }

        public async Task<ApiResponse<Producto>> ObtenerProductoAsync(int productoId)
        {
            return await _apiService.GetAsync<Producto>($"/productos/{productoId}");
        }

        public async Task<ApiResponse<dynamic>> CrearProductoAsync(Producto producto)
        {
            var data = new
            {
                nombre = producto.Nombre,
                codigo_barras = producto.CodigoBarras,
                precio_compra = producto.PrecioCompra,
                precio_venta = producto.PrecioVenta,
                stock_minimo = producto.StockMinimo,
                stock_maximo = producto.StockMaximo,
                stock_actual = producto.StockActual,
                descripcion = producto.Descripcion,
                fk_marcas = producto.FkMarca,
                fk_categorias = producto.FkCategoria,
                fk_unidades_medida = producto.FkUnidadMedida
            };

            return await _apiService.PostAsync<dynamic>("/productos", data);
        }

        public async Task<ApiResponse<dynamic>> ActualizarProductoAsync(int productoId, Producto producto)
        {
            var data = new
            {
                nombre = producto.Nombre,
                codigo_barras = producto.CodigoBarras,
                precio_compra = producto.PrecioCompra,
                precio_venta = producto.PrecioVenta,
                stock_minimo = producto.StockMinimo,
                stock_maximo = producto.StockMaximo,
                stock_actual = producto.StockActual,
                descripcion = producto.Descripcion,
                fk_marcas = producto.FkMarca,
                fk_categorias = producto.FkCategoria,
                fk_unidades_medida = producto.FkUnidadMedida
            };

            return await _apiService.PutAsync<dynamic>($"/productos/{productoId}", data);
        }

        public async Task<ApiResponse<List<dynamic>>> ObtenerMarcasAsync()
        {
            return await _apiService.GetAsync<List<dynamic>>("/productos/marcas");
        }

        public async Task<ApiResponse<List<dynamic>>> ObtenerCategoriasAsync()
        {
            return await _apiService.GetAsync<List<dynamic>>("/productos/categorias");
        }

        public async Task<ApiResponse<List<dynamic>>> ObtenerUnidadesMedidaAsync()
        {
            return await _apiService.GetAsync<List<dynamic>>("/productos/unidades-medida");
        }

        public async Task<ApiResponse<List<dynamic>>> ObtenerProveedoresAsync()
        {
            return await _apiService.GetAsync<List<dynamic>>("/productos/proveedores");
        }
    }
}