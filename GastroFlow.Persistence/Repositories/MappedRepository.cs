using GastroFlow.Domain.Interfaces;

namespace GastroFlow.Persistence.Repositories;

// Domain nesneleri ile DTO nesneleri arasında köprü oluşturur.
// Servislerin JSON detaylarını bilmesine gerek kalmaz.
public class MappedRepository<TDomain, TDto> : IRepository<TDomain>
    where TDomain : class
    where TDto : class
{
    private readonly IRepository<TDto> _repository;

    // Domain nesnesini DTO'ya dönüştüren fonksiyon.
    private readonly Func<TDomain, TDto> _toDto;

    // DTO nesnesini Domain nesnesine dönüştüren fonksiyon.
    private readonly Func<TDto, TDomain> _toDomain;

    public MappedRepository(
        IRepository<TDto> repository,
        Func<TDomain, TDto> toDto,
        Func<TDto, TDomain> toDomain
    )
    {
        _repository = repository;
        _toDto = toDto;
        _toDomain = toDomain;
    }

    // Tüm kayıtları Domain nesnesi olarak döndürür.
    public IReadOnlyList<TDomain> GetAll()
    {
        return _repository.GetAll().Select(_toDomain).ToList().AsReadOnly();
    }

    // ID üzerinden kayıt getirir.
    public TDomain? GetById(int id)
    {
        var dto = _repository.GetById(id);

        return dto is null ? null : _toDomain(dto);
    }

    // Domain nesnesini DTO'ya dönüştürerek kaydeder.
    public void Add(TDomain entity)
    {
        _repository.Add(_toDto(entity));
    }

    // Mevcut kaydı günceller.
    public void Update(TDomain entity)
    {
        _repository.Update(_toDto(entity));
    }

    // Belirtilen kaydı siler.
    public void Delete(int id)
    {
        _repository.Delete(id);
    }
}
