using System.Text.Json.Serialization;

namespace MiPrimerAPI.DTOs;

public sealed record ExternalUserDto(
    int Id,
    string Email,
    [property: JsonPropertyName("first_name")] string FirstName,
    [property: JsonPropertyName("last_name")] string LastName,
    string Avatar
);

public sealed class ExternalUsersResponseDto
{
    public List<ExternalUserDto> Data { get; set; } = [];
}

