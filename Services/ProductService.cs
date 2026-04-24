using MiPrimerAPI.DTOs;
using MiPrimerAPI.Models;
using MiPrimerAPI.Repositories;

namespace MiPrimerAPI.Services;

public class ProductService
{
    private readonly IProductRepository _repo;

    public ProductService(IProductRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<ProductDto>> GetAllProductsAsync(CancellationToken cancellationToken = default)
    {
        var products = await _repo.GetAllAsync(cancellationToken);
        return products.Select(ToDto).ToList();
    }

    public async Task<ProductDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _repo.GetByIdAsync(id, cancellationToken);
        return product is null ? null : ToDto(product);
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto input, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(input.Name))
            throw new ArgumentException("El nombre es obligatorio.", nameof(input));
        if (input.Price < 0)
            throw new ArgumentException("El precio no puede ser negativo.", nameof(input));

        var entity = new Product { Name = input.Name.Trim(), Price = input.Price };
        var created = await _repo.AddAsync(entity, cancellationToken);
        return ToDto(created);
    }

    public async Task<bool> UpdateAsync(int id, UpdateProductDto input, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(input.Name))
            throw new ArgumentException("El nombre es obligatorio.", nameof(input));
        if (input.Price < 0)
            throw new ArgumentException("El precio no puede ser negativo.", nameof(input));

        var entity = new Product { Id = id, Name = input.Name.Trim(), Price = input.Price };
        return await _repo.UpdateAsync(entity, cancellationToken);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        _repo.DeleteAsync(id, cancellationToken);

    private static ProductDto ToDto(Product p) => new(p.Id, p.Name, p.Price);
}

