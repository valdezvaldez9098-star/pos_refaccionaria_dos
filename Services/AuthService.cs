using System.Threading.Tasks;
using POS_Refaccionaria.Models;

namespace POS_Refaccionaria.Services
{
    public class AuthService
    {
        private readonly ApiService _apiService;
        private Usuario _currentUser;

        public AuthService()
        {
            _apiService = new ApiService();
        }

        public Usuario CurrentUser => _currentUser;
        public bool IsAuthenticated => _currentUser != null;

        public async Task<ApiResponse<Usuario>> LoginAsync(string usuario, string password)
        {
            var loginRequest = new LoginRequest
            {
                Usuario = usuario,
                Password = password
            };

            var response = await _apiService.PostAsync<Usuario>("/auth/login", loginRequest);

            if (response.Success)
            {
                _currentUser = response.Data;
            }

            return response;
        }

        public void Logout()
        {
            _currentUser = null;
        }
    }
}