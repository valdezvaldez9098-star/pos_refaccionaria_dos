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

        public async Task<ApiResponse<List<Producto>>> ObtenerProductosAsync(string busqueda = null, int? categoriaId = null, int? marcaId = null)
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
            return await _apiService.PostAsync<dynamic>("/productos", producto);
        }
    }
}