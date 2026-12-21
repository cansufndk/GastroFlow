using GastroFlow.Domain.Models;

namespace GastroFlow.Persistence.DTOs;

// Kategori verilerinin JSON formatında saklanmasını sağlar.
public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Domain nesnesini DTO nesnesine dönüştürür.
    public static CategoryDto FromDomain(Category category)
    {
        return new CategoryDto { Id = category.Id, Name = category.Name };
    }

    // JSON'dan gelen DTO nesnesini Domain nesnesine dönüştürür.
    public Category ToDomain()
    {
        return new Category(Id, Name);
    }
}
