using System.Text.Json;
using MiPrimerAPI.DTOs;

namespace MiPrimerAPI.Services;

public class ExternalApiService
{
    private readonly HttpClient _httpClient;

    public ExternalApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<ExternalUserDto>> GetUsersAsync(int page = 1, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync($"https://reqres.in/api/users?page={page}", cancellationToken);
        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException("Error al consumir la API externa de usuarios.");

        var json = await response.Content.ReadAsStringAsync(cancellationToken);

        var parsed = JsonSerializer.Deserialize<ExternalUsersResponseDto>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        return parsed?.Data ?? [];
    }
}

