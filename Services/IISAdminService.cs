using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Forms;

namespace ClaykhoeEnt.Services
{
    public interface IAdminService
    {
        public Task<ApiResponse<UploadResponse>> UploadFileAsync(IBrowserFile file, string locationAlias = "Videos", Action<int>? progressCallback = null);
        public Task<ApiResponse<Dictionary<string, string>>> GetUploadLocationsAsync();   
    }

    public class IISAdminService : IAdminService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly ILogger<IISAdminService> _logger;
    
        public IISAdminService(HttpClient httpClient, IConfiguration config, ILogger<IISAdminService> logger)
        {
            _httpClient = httpClient;
            _config = config;
            _logger = logger;
            
            _httpClient.BaseAddress = new Uri(_config["ApiBaseUrl"]);
        }
    
        public async Task<ApiResponse<UploadResponse>> UploadFileAsync(
            IBrowserFile file, 
            string locationAlias = "Videos",
            Action<int>? progressCallback = null)
        {
            try
            {
                using var content = new MultipartFormDataContent();
                using var fileStream = file.OpenReadStream(maxAllowedSize: 100 * 1024 * 1024);
                
                // Create progress tracking stream
                var progressStream = new ProgressStream(fileStream, progressCallback);
                var streamContent = new StreamContent(progressStream);
                
                content.Add(streamContent, "file", file.Name);
                
                var response = await _httpClient.PostAsync(
                    $"/api/upload/simple", 
                    content);
                
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<UploadResponse>();
                    return ApiResponse<UploadResponse>.Success(result!);
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Upload failed: {Error}", error);
                    return ApiResponse<UploadResponse>.Error($"Upload failed: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Upload exception");
                return ApiResponse<UploadResponse>.Error($"Upload error: {ex.Message}");
            }
        }
    
        public async Task<ApiResponse<Dictionary<string, string>>> GetUploadLocationsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/upload/locations");
                
                if (response.IsSuccessStatusCode)
                {
                    var locations = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
                    return ApiResponse<Dictionary<string, string>>.Success(locations!);
                }
                
                return ApiResponse<Dictionary<string, string>>.Error("Failed to fetch locations");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get locations");
                return ApiResponse<Dictionary<string, string>>.Error(ex.Message);
            }
        }
    
        // Progress tracking stream
        private class ProgressStream : Stream
        {
            private readonly Stream _innerStream;
            private readonly Action<int>? _progressCallback;
            private long _bytesRead;
            private readonly long _totalBytes;
    
            public ProgressStream(Stream innerStream, Action<int>? progressCallback)
            {
                _innerStream = innerStream;
                _progressCallback = progressCallback;
                _totalBytes = innerStream.Length;
                _bytesRead = 0;
            }
    
            public override async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
            {
                int bytesRead = await _innerStream.ReadAsync(buffer, offset, count, cancellationToken);
                _bytesRead += bytesRead;
                
                if (_progressCallback != null && _totalBytes > 0)
                {
                    int progress = (int)((_bytesRead * 100) / _totalBytes);
                    _progressCallback(progress);
                }
                
                return bytesRead;
            }
    
            // Implement other Stream members...
            public override bool CanRead => _innerStream.CanRead;
            public override bool CanSeek => _innerStream.CanSeek;
            public override bool CanWrite => _innerStream.CanWrite;
            public override long Length => _innerStream.Length;
            public override long Position 
            { 
                get => _innerStream.Position; 
                set => _innerStream.Position = value; 
            }
            
            public override void Flush() => _innerStream.Flush();
            public override int Read(byte[] buffer, int offset, int count) => _innerStream.Read(buffer, offset, count);
            public override long Seek(long offset, SeekOrigin origin) => _innerStream.Seek(offset, origin);
            public override void SetLength(long value) => _innerStream.SetLength(value);
            public override void Write(byte[] buffer, int offset, int count) => _innerStream.Write(buffer, offset, count);
        }
    }
    
    // Response models
    public class ApiResponse<T>
    {
        public bool _Success { get; set; }
        public T? Data { get; set; }
        public string? _Error { get; set; }
    
        public static ApiResponse<T> Success(T data) => new() { _Success = true, Data = data };
        public static ApiResponse<T> Error(string error) => new() { _Success = false, _Error = error };
    }
    
    public class UploadResponse
    {
        public bool Success { get; set; }
        public string? FileId { get; set; }
        public string? Message { get; set; }
        public string? Path { get; set; }
    }
}