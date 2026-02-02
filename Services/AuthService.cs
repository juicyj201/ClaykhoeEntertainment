using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ClaykhoeEnt.Services
{
    // Minimal AuthService.cs
    public class AuthService
    {
        private readonly HttpClient _http;
        private string? _token;
        
        public AuthService(HttpClient http) => _http = http;
        
        public async Task<bool> Login(string username, string password, SecureTokenStorage tokenStorage)
        {
            var response = await _http.PostAsJsonAsync("/api/login", new { username, password });
            
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<LoginResult>();
                _token = result?.Token;
                await tokenStorage.SaveTokensAsync(_token);
                return _token != null;
            }
            
            return false;
        }
        
        public void Logout() => _token = null;
        
        public string? GetToken() => _token;
        
        // Create authenticated request
        public HttpRequestMessage CreateRequest(HttpMethod method, string uri)
        {
            var request = new HttpRequestMessage(method, uri);
            if (!string.IsNullOrEmpty(_token))
                request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);
            return request;
        }
    }
    
    public record LoginResult(string Token);
}