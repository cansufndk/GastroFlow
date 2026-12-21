using GastroFlow.Algorithms.Models;

namespace GastroFlow.Algorithms.Interfaces;

// Farklı veri yapılarının aynı işlemleri
// gerçekleştirmesini sağlayan ortak interface.
public interface IRecordStore
{
    int Count { get; }

    bool Insert(MenuRecord record);

    MenuRecord? Search(int id);

    bool Update(MenuRecord record);

    bool Delete(int id);

    IReadOnlyList<MenuRecord> GetAllOrdered();
}
