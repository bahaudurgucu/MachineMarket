using System;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MachineMarket.MVC.Services;

public class ApiClient
{
    private readonly HttpClient _http;
    private readonly IHttpContextAccessor _accessor;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public ApiClient(HttpClient http, IHttpContextAccessor accessor)
    {
        _http = http;
        _accessor = accessor;
    }

    public Task<ApiResult<T>> GetAsync<T>(string url)
        => SendAsync<T>(HttpMethod.Get, url);

    public Task<ApiResult<T>> PostAsync<T>(string url, object? body = null)
        => SendAsync<T>(HttpMethod.Post, url, body);

    public Task<ApiResult<T>> PutAsync<T>(string url, object? body = null)
        => SendAsync<T>(HttpMethod.Put, url, body);

    public Task<ApiResult<T>> DeleteAsync<T>(string url)
        => SendAsync<T>(HttpMethod.Delete, url);



    public async Task<ApiResult<string>> UploadProductImageAsync(IFormFile file)
    {
        using var content = new MultipartFormDataContent();
        using var stream = file.OpenReadStream();

        var fileContent = new StreamContent(stream);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

        content.Add(fileContent, "file", file.FileName);

        var request = new HttpRequestMessage(HttpMethod.Post, "api/uploads/product-image")
        {
            Content = content
        };

        var result = await SendRequestAsync<UploadResponse>(request);

        return result.Success
            ? ApiResult<string>.Ok(result.Data?.Url)
            : ApiResult<string>.Fail(result.Error ?? "Resim yüklenemedi.");
    }

    private record UploadResponse(string Url);

    private Task<ApiResult<T>> SendAsync<T>(HttpMethod method, string url, object? body = null)
    {
        var request = new HttpRequestMessage(method, url);

        if (body != null)
            request.Content = JsonContent.Create(body, options: JsonOptions);

        return SendRequestAsync<T>(request);
    }

    private async Task<ApiResult<T>> SendRequestAsync<T>(HttpRequestMessage request)
    {
        var token = _accessor.HttpContext?.User.FindFirst("access_token")?.Value;
        if (token != null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        HttpResponseMessage response;
        try
        {
            response = await _http.SendAsync(request);
        }
        catch (HttpRequestException)
        {
            return ApiResult<T>.Fail("Sunucuya ulaşılamadı. Lütfen daha sonra tekrar deneyin.");
        }

        if (!response.IsSuccessStatusCode)
            return ApiResult<T>.Fail(await ReadErrorAsync(response));

        if (response.StatusCode == HttpStatusCode.NoContent || response.Content.Headers.ContentLength == 0)
            return ApiResult<T>.Ok(default);

        var data = await response.Content.ReadFromJsonAsync<T>(JsonOptions);
        return ApiResult<T>.Ok(data);
    }

    private static async Task<string> ReadErrorAsync(HttpResponseMessage response)
    {
        if (response.StatusCode == HttpStatusCode.Unauthorized)
            return "Giriş yapmanız gerekiyor.";
        if (response.StatusCode == HttpStatusCode.Forbidden)
            return "Bu işlem için yetkiniz yok.";

        var text = (await response.Content.ReadAsStringAsync()).Trim().Trim('"');

        if (string.IsNullOrWhiteSpace(text) || text.StartsWith('{'))
            return "Girilen bilgiler geçersiz.";

        return text;
    }
}
