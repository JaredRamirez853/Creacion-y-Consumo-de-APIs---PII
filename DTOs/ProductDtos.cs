namespace MiPrimerAPI.DTOs;

public sealed record ProductDto(int Id, string Name, decimal Price);

public sealed record CreateProductDto(string Name, decimal Price);

public sealed record UpdateProductDto(string Name, decimal Price);

