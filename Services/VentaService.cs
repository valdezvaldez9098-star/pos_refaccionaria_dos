using System.Collections.Generic;
using System.Threading.Tasks;
using POS_Refaccionaria.Models;

namespace POS_Refaccionaria.Services
{
    public class VentaService
    {
        private readonly ApiService _apiService;

        public VentaService()
        {
            _apiService = new ApiService();
        }

        public async Task<ApiResponse<List<Venta>>> ObtenerVentasAsync()
        {
            return await _apiService.GetAsync<List<Venta>>("/ventas");
        }

        public async Task<ApiResponse<dynamic>> ProcesarVentaAsync(VentaRequest ventaRequest)
        {
            return await _apiService.PostAsync<dynamic>("/ventas", ventaRequest);
        }

        public async Task<ApiResponse<dynamic>> ObtenerVentaAsync(int ventaId)
        {
            return await _apiService.GetAsync<dynamic>($"/ventas/{ventaId}");
        }

        public async Task<ApiResponse<List<dynamic>>> ObtenerMetodosPagoAsync()
        {
            return await _apiService.GetAsync<List<dynamic>>("/ventas/metodos-pago");
        }

        public async Task<ApiResponse<List<dynamic>>> ObtenerTiposVentaAsync()
        {
            return await _apiService.GetAsync<List<dynamic>>("/ventas/tipos-venta");
        }
    }
}