using System.Threading.Tasks;
using POS_Refaccionaria.Models;

namespace POS_Refaccionaria.Services
{
    public class InventarioService
    {
        private readonly ApiService _apiService;

        public InventarioService()
        {
            _apiService = new ApiService();
        }

        public async Task<ApiResponse<dynamic>> ObtenerProductosStockBajoAsync()
        {
            return await _apiService.GetAsync<dynamic>("/inventario/stock-bajo");
        }

        public async Task<ApiResponse<dynamic>> ObtenerStockProductoAsync(string codigoProducto)
        {
            // En una implementación real, primero buscarías el ID del producto
            // Por ahora usamos un endpoint genérico
            return await _apiService.GetAsync<dynamic>($"/inventario/productos/1/stock");
        }

        public async Task<ApiResponse<dynamic>> AjustarStockAsync(string codigoProducto, int nuevoStock, string motivo)
        {
            var data = new
            {
                producto_id = 1, // En realidad deberías obtener el ID del producto
                empleado_id = 1, // ID del empleado actual
                nueva_cantidad = nuevoStock,
                motivo = motivo
            };

            return await _apiService.PostAsync<dynamic>("/inventario/ajustar", data);
        }
    }
}