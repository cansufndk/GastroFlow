namespace GastroFlow.Domain.Interfaces;

// Generic Interface:
// Farklı veri tipleri için ortak CRUD işlemlerini tanımlar.
// T, kullanılacak nesnenin tipini temsil eder.
public interface IRepository<T>
    where T : class
{
    IReadOnlyList<T> GetAll();

    T? GetById(int id);

    void Add(T entity);

    void Update(T entity);

    void Delete(int id);
}
