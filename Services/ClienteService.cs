using System.Collections.Generic;
using System.Threading.Tasks;
using POS_Refaccionaria.Models;

namespace POS_Refaccionaria.Services
{
    public class ClienteService
    {
        private readonly ApiService _apiService;

        public ClienteService()
        {
            _apiService = new ApiService();
        }

        public async Task<ApiResponse<List<Cliente>>> ObtenerClientesAsync()
        {
            return await _apiService.GetAsync<List<Cliente>>("/clientes");
        }

        public async Task<ApiResponse<Cliente>> ObtenerClienteAsync(int clienteId)
        {
            return await _apiService.GetAsync<Cliente>($"/clientes/{clienteId}");
        }

        public async Task<ApiResponse<dynamic>> CrearClienteAsync(Cliente cliente)
        {
            return await _apiService.PostAsync<dynamic>("/clientes", cliente);
        }

        public async Task<ApiResponse<dynamic>> ActualizarClienteAsync(int clienteId, Cliente cliente)
        {
            return await _apiService.PutAsync<dynamic>($"/clientes/{clienteId}", cliente);
        }

        // ✅ MÉTODO FALTANTE AGREGADO
        public async Task<ApiResponse<dynamic>> EliminarClienteAsync(int clienteId)
        {
            return await _apiService.DeleteAsync<dynamic>($"/clientes/{clienteId}");
        }

        public async Task<ApiResponse<dynamic>> ObtenerInfoCreditoAsync(int clienteId)
        {
            return await _apiService.GetAsync<dynamic>($"/clientes/{clienteId}/credito");
        }
    }
}