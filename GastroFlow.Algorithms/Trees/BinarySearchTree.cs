using GastroFlow.Algorithms.Interfaces;
using GastroFlow.Algorithms.Models;

namespace GastroFlow.Algorithms.Trees;

// Binary Search Tree veri yapısının implementasyonu.
public class BinarySearchTree : IRecordStore
{
    // Ağacın başlangıç düğümü (Root).
    private BstNode? _root;

    // Ağaç içerisindeki toplam kayıt sayısı.
    public int Count { get; private set; }

    // INSERTION (Ekleme)
    // Ortalama: O(log n)
    // En kötü durum: O(n)
    public bool Insert(MenuRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);

        // Ağaç boşsa ilk düğüm root olur.
        if (_root is null)
        {
            _root = new BstNode(record);
            Count++;
            return true;
        }

        var current = _root;

        // Uygun konumu bulana kadar ağaçta ilerler.
        while (true)
        {
            // Aynı ID tekrar eklenemez.
            if (record.Id == current.Record.Id)
                return false;

            // Küçük ID sol tarafa eklenir.
            if (record.Id < current.Record.Id)
            {
                if (current.Left is null)
                {
                    current.Left = new BstNode(record);
                    Count++;
                    return true;
                }

                current = current.Left;
            }
            else
            {
                // Büyük ID sağ tarafa eklenir.
                if (current.Right is null)
                {
                    current.Right = new BstNode(record);
                    Count++;
                    return true;
                }

                current = current.Right;
            }
        }
    }

    // SEARCH (Arama)
    // ID üzerinden kayıt arar.
    public MenuRecord? Search(int id)
    {
        return FindNode(id)?.Record;
    }

    // Aranan ID'ye sahip düğümü bulur.
    private BstNode? FindNode(int id)
    {
        var current = _root;

        while (current is not null)
        {
            if (id == current.Record.Id)
                return current;

            // Küçükse sola, büyükse sağa ilerler.
            current = id < current.Record.Id ? current.Left : current.Right;
        }

        // Kayıt bulunamadı.
        return null;
    }

    // UPDATE (Güncelleme)
    // ID değişmeden kayıt bilgilerini günceller.
    public bool Update(MenuRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);

        var node = FindNode(record.Id);

        if (node is null)
            return false;

        node.Record = record;

        return true;
    }

    // DELETE (Silme)
    // Düğümü bulur ve ağaç bağlantılarını düzenler.
    public bool Delete(int id)
    {
        BstNode? parent = null;
        var current = _root;

        // Silinecek düğümü ve ebeveynini bulur.
        while (current is not null && current.Record.Id != id)
        {
            parent = current;

            current = id < current.Record.Id ? current.Left : current.Right;
        }

        // Silinecek kayıt bulunamadı.
        if (current is null)
            return false;

        // DURUM 1: Düğümün iki çocuğu varsa.
        if (current.Left is not null && current.Right is not null)
        {
            // Sağ alt ağacın en küçük düğümünü bulur.
            // Bu düğüme Inorder Successor denir.
            var successorParent = current;
            var successor = current.Right;

            while (successor.Left is not null)
            {
                successorParent = successor;
                successor = successor.Left;
            }

            // Silinecek düğümün kaydını successor ile değiştirir.
            current.Record = successor.Record;

            // Artık successor düğümü silinecektir.
            parent = successorParent;
            current = successor;
        }

        // DURUM 2: Tek çocuklu düğüm.
        // DURUM 3: Çocuğu olmayan yaprak düğüm.
        var replacement = current.Left ?? current.Right;

        // Silinen düğüm root ise root güncellenir.
        if (parent is null)
        {
            _root = replacement;
        }
        else if (parent.Left == current)
        {
            parent.Left = replacement;
        }
        else
        {
            parent.Right = replacement;
        }

        Count--;

        return true;
    }

    // INORDER TRAVERSAL (Sıralı dolaşma)
    // Sol -> Root -> Sağ sırasıyla düğümleri ziyaret eder.
    // Time Complexity: O(n)
    public IReadOnlyList<MenuRecord> GetAllOrdered()
    {
        var records = new List<MenuRecord>();

        // Stack kullanarak iterative traversal gerçekleştirir.
        var stack = new Stack<BstNode>();

        var current = _root;

        while (current is not null || stack.Count > 0)
        {
            // En soldaki düğüme kadar ilerler.
            while (current is not null)
            {
                stack.Push(current);
                current = current.Left;
            }

            current = stack.Pop();

            records.Add(current.Record);

            // Sağ alt ağaca geçer.
            current = current.Right;
        }

        return records.AsReadOnly();
    }
}
