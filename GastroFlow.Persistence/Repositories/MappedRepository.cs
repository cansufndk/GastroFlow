using GastroFlow.Domain.Interfaces;

namespace GastroFlow.Persistence.Repositories;

// Domain modelleri ile JSON DTO modelleri arasında dönüşüm yapar.
public class MappedRepository<TDomain, TDto> : IRepository<TDomain>
    where TDomain : class
    where TDto : class
{
    private readonly IRepository<TDto> _repository;
    private readonly Func<TDomain, TDto> _toDto;
    private readonly Func<TDto, TDomain> _toDomain;

    private readonly object _syncLock = new();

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

    // DTO verisini domain modeline dönüştürür.
    private TDomain MapToDomain(TDto dto)
    {
        try
        {
            return _toDomain(dto);
        }
        catch (Exception exception)
            when (exception is ArgumentException
                || exception is InvalidOperationException
                || exception is NullReferenceException
            )
        {
            throw new InvalidDataException("Stored data violates domain rules.", exception);
        }
    }

    // Bütün kayıtları domain modeline dönüştürür.
    public IReadOnlyList<TDomain> GetAll()
    {
        lock (_syncLock)
        {
            return _repository.GetAll().Select(MapToDomain).ToList().AsReadOnly();
        }
    }

    // ID üzerinden domain kaydını getirir.
    public TDomain? GetById(int id)
    {
        lock (_syncLock)
        {
            var dto = _repository.GetById(id);

            return dto is null ? null : MapToDomain(dto);
        }
    }

    // Yazma işleminden önce mevcut kayıtları doğrular.
    public void Add(TDomain entity)
    {
        lock (_syncLock)
        {
            GetAll();

            _repository.Add(_toDto(entity));
        }
    }

    public void Update(TDomain entity)
    {
        lock (_syncLock)
        {
            GetAll();

            _repository.Update(_toDto(entity));
        }
    }

    public void Delete(int id)
    {
        lock (_syncLock)
        {
            GetAll();

            _repository.Delete(id);
        }
    }
}
