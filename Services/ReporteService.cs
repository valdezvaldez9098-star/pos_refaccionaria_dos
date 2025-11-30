using System.Threading.Tasks;
using POS_Refaccionaria.Models;

namespace POS_Refaccionaria.Services
{
    public class ReporteService
    {
        private readonly ApiService _apiService;

        public ReporteService()
        {
            _apiService = new ApiService();
        }

        public async Task<ApiResponse<ReporteVentas>> ObtenerVentasPorPeriodoAsync(string fechaInicio, string fechaFin)
        {
            return await _apiService.GetAsync<ReporteVentas>($"/reportes/ventas/periodo?fecha_inicio={fechaInicio}&fecha_fin={fechaFin}");
        }

        public async Task<ApiResponse<dynamic>> ObtenerProductosMasVendidosAsync(string fechaInicio, string fechaFin, int limite = 10)
        {
            return await _apiService.GetAsync<dynamic>($"/reportes/productos/mas-vendidos?fecha_inicio={fechaInicio}&fecha_fin={fechaFin}&limite={limite}");
        }
    }

    public class ReporteVentas
    {
        public int TotalVentas { get; set; }
        public decimal TotalIngresos { get; set; }
        public decimal PromedioVenta { get; set; }
    }
}