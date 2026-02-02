using System.Security.Cryptography;
using System.Text;
using Microsoft.JSInterop;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Json;
using Microsoft.IdentityModel.Tokens;

namespace ClaykhoeEnt.Services
{
    public class SecureTokenStorage : IAsyncDisposable
    {
        private readonly IJSRuntime _js;
        private readonly HttpClient _http;
        private readonly ILogger<SecureTokenStorage> _logger;
        private string? _currentToken;
        private DateTime _tokenExpiry = DateTime.MinValue;
        private Timer? _refreshTimer;
        private readonly IConfiguration _config;

        public SecureTokenStorage(IJSRuntime js, HttpClient http, ILogger<SecureTokenStorage> logger, IConfiguration config)
        {
            _js = js;
            _http = http;
            _logger = logger;
            _config = config;
        }

        public async Task SaveTokensAsync(string accessToken, string? refreshToken = null)
        {
            // Validate token structure
            if (!IsValidJwt(accessToken))
                throw new ArgumentException("Invalid JWT token");

            // Parse expiry
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(accessToken);
            _tokenExpiry = jwt.ValidTo;

            // Store in memory
            _currentToken = accessToken;

            // Store in sessionStorage (survives refresh, cleared on tab close)
            await _js.InvokeVoidAsync("sessionStorage.setItem", "jwt_access", accessToken);

            // Store refresh token separately (if provided)
            if (!string.IsNullOrEmpty(refreshToken))
            {
                await _js.InvokeVoidAsync("sessionStorage.setItem", "jwt_refresh", refreshToken);
            }

            // Setup auto-refresh 1 minute before expiry
            ScheduleTokenRefresh();

            _logger.LogInformation("Token stored, expires at {Expiry}", _tokenExpiry);
        }

        public async Task<string?> GetValidTokenAsync()
        {
            try
            {
                // Check memory first
                if (!string.IsNullOrEmpty(_currentToken) && DateTime.UtcNow < _tokenExpiry)
                    return _currentToken;

                // Load from sessionStorage
                var storedToken = await _js.InvokeAsync<string?>("sessionStorage.getItem", "jwt_access");

                if (string.IsNullOrEmpty(storedToken) || !IsValidJwt(storedToken))
                    return null;

                // Parse and validate expiry
                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(storedToken);

                if (DateTime.UtcNow >= jwt.ValidTo)
                {
                    // Token expired, try refresh
                    var refreshed = await TryRefreshTokenAsync();
                    if (refreshed)
                        return _currentToken;

                    // Clear invalid token
                    await ClearTokensAsync();
                    return null;
                }

                // Valid token found
                _currentToken = storedToken;
                _tokenExpiry = jwt.ValidTo;
                ScheduleTokenRefresh();

                return _currentToken;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to get valid token");
                return null;
            }
        }

        private async Task<bool> TryRefreshTokenAsync()
        {
            try
            {
                var refreshToken = await _js.InvokeAsync<string?>("sessionStorage.getItem", "jwt_refresh");
                if (string.IsNullOrEmpty(refreshToken))
                    return false;

                // Call your refresh endpoint
                var response = await _http.PostAsJsonAsync("/api/protected", new { refreshToken });

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<RefreshResult>();
                    await SaveTokensAsync(result!.AccessToken, result.RefreshToken);
                    return true;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Token refresh failed");
            }

            return false;
        }

        private void ScheduleTokenRefresh()
        {
            _refreshTimer?.Dispose();

            var timeUntilRefresh = _tokenExpiry - DateTime.UtcNow - TimeSpan.FromMinutes(1);
            if (timeUntilRefresh > TimeSpan.Zero)
            {
                _refreshTimer = new Timer(
                    async _ => await TryRefreshTokenAsync(),
                    null,
                    timeUntilRefresh,
                    Timeout.InfiniteTimeSpan
                );
            }
        }

        public async Task ClearTokensAsync()
        {
            _currentToken = null;
            _tokenExpiry = DateTime.MinValue;
            _refreshTimer?.Dispose();

            await _js.InvokeVoidAsync("sessionStorage.removeItem", "jwt_access");
            await _js.InvokeVoidAsync("sessionStorage.removeItem", "jwt_refresh");

            _logger.LogInformation("All tokens cleared");
        }

        private bool IsValidJwt(string token)
        {
            if (string.IsNullOrEmpty(token))// || !token.Contains('.')) 
            {
                Console.WriteLine("Token is null");
                return false;
            }

            try
            {
                var handler = new JwtSecurityTokenHandler();
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Login:SecretKey"]));
                var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature);
                var tokenValidationParams = new TokenValidationParameters();
                tokenValidationParams.IssuerSigningKey = key;
                tokenValidationParams.ValidAudience = "aud";
                tokenValidationParams.ValidIssuer = "iss";
                tokenValidationParams.ValidateAudience = false;
                tokenValidationParams.ValidateIssuer = false;

                var vToken = handler.ValidateToken(token: token, validationParameters: tokenValidationParams, validatedToken: out var validatedToken);
                Console.WriteLine("Is Authenticated: " + vToken.Identity.IsAuthenticated);
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return false;
            }
        }

        public async ValueTask DisposeAsync()
        {
            _refreshTimer?.Dispose();
            await ClearTokensAsync();
        }

        private record RefreshResult(string AccessToken, string RefreshToken);
    }
}