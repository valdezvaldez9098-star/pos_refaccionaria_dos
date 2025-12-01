using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using POS_Refaccionaria.Models;

namespace POS_Refaccionaria.Services
{
    public class ProveedorService
    {
        private readonly ApiService _apiService;

        public ProveedorService()
        {
            _apiService = new ApiService();
        }

        public async Task<ApiResponse<List<Proveedor>>> ObtenerProveedoresAsync(string? busqueda = null)
        {
            var endpoint = "/proveedores";
            if (!string.IsNullOrEmpty(busqueda))
                endpoint += $"?busqueda={busqueda}";

            return await _apiService.GetAsync<List<Proveedor>>(endpoint);
        }

        public async Task<ApiResponse<Proveedor>> ObtenerProveedorAsync(int proveedorId)
        {
            return await _apiService.GetAsync<Proveedor>($"/proveedores/{proveedorId}");
        }

        public async Task<ApiResponse<dynamic>> CrearProveedorAsync(Proveedor proveedor)
        {
            var data = new
            {
                nombre = proveedor.Nombre,
                rfc = proveedor.Rfc,
                telefono = proveedor.Telefono,
                correo_electronico = proveedor.CorreoElectronico,
                calle = proveedor.Calle,
                colonia = proveedor.Colonia,
                ciudad = proveedor.Ciudad,
                estado = proveedor.Estado,
                codigo_postal = proveedor.CodigoPostal,
                fk_proveedor_cateogoria = proveedor.FkProveedorCategoria
            };

            return await _apiService.PostAsync<dynamic>("/proveedores", data);
        }

        public async Task<ApiResponse<dynamic>> ActualizarProveedorAsync(int proveedorId, Proveedor proveedor)
        {
            var data = new
            {
                nombre = proveedor.Nombre,
                rfc = proveedor.Rfc,
                fk_proveedor_cateogoria = proveedor.FkProveedorCategoria
            };

            return await _apiService.PutAsync<dynamic>($"/proveedores/{proveedorId}", data);
        }

        public async Task<ApiResponse<dynamic>> EliminarProveedorAsync(int proveedorId)
        {
            return await _apiService.DeleteAsync<dynamic>($"/proveedores/{proveedorId}");
        }

        public async Task<List<CategoriaProveedor>> ObtenerCategoriasProveedorAsync()
        {
            try
            {
                var response = await _apiService.GetAsync<List<CategoriaProveedor>>("/proveedores/categorias");

                if (response.Success && response.Data != null && response.Data.Count > 0)
                {
                    return response.Data;
                }
            }
            catch (Exception)
            {
                // Si hay error, continuar con datos por defecto
            }

            // Retornar datos por defecto si la API falla
            return GetCategoriasPorDefecto();
        }

        private static List<CategoriaProveedor> GetCategoriasPorDefecto()
        {
            return new()
            {
                new() { IdProveedorCategoria = 1, Nombre = "General" },
                new() { IdProveedorCategoria = 2, Nombre = "Fabricante" },
                new() { IdProveedorCategoria = 3, Nombre = "Distribuidor" },
                new() { IdProveedorCategoria = 4, Nombre = "Mayorista" },
                new() { IdProveedorCategoria = 5, Nombre = "Importador" }
            };
        }
    }
}