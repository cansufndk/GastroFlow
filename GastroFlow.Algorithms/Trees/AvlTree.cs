using GastroFlow.Algorithms.Interfaces;
using GastroFlow.Algorithms.Models;

namespace GastroFlow.Algorithms.Trees;

// Kendini dengeleyen Binary Search Tree implementasyonu.
public class AvlTree : IRecordStore
{
    private AvlNode? _root;

    public int Count { get; private set; }

    // Ağacın toplam yüksekliğini döndürür.
    public int Height => GetHeight(_root);

    // Testlerde ve görselleştirmede kullanılacak root ID.
    public int? RootId => _root?.Record.Id;

    // Gerçekleştirilen rotasyonların sayısı.
    public int RotationCount { get; private set; }

    // Son dengeleme işleminin türü.
    public string LastRotation { get; private set; } = "None";

    // Düğüm yoksa yüksekliği 0 kabul edilir.
    private static int GetHeight(AvlNode? node)
    {
        return node?.Height ?? 0;
    }

    // Sol ve sağ alt ağaç arasındaki yükseklik farkı.
    private static int GetBalance(AvlNode? node)
    {
        if (node is null)
            return 0;

        return GetHeight(node.Left) - GetHeight(node.Right);
    }

    // Düğümün yüksekliğini yeniden hesaplar.
    private static void UpdateHeight(AvlNode node)
    {
        node.Height = 1 + Math.Max(GetHeight(node.Left), GetHeight(node.Right));
    }

    // RIGHT ROTATION (Sağa döndürme)
    // Sol tarafın fazla büyüdüğü durumlarda kullanılır.
    private AvlNode RotateRight(AvlNode y)
    {
        var x = y.Left!;
        var temporary = x.Right;

        // Düğüm bağlantılarını değiştirir.
        x.Right = y;
        y.Left = temporary;

        // Önce aşağıdaki, sonra yukarıdaki düğüm güncellenir.
        UpdateHeight(y);
        UpdateHeight(x);

        RotationCount++;

        return x;
    }

    // LEFT ROTATION (Sola döndürme)
    // Sağ tarafın fazla büyüdüğü durumlarda kullanılır.
    private AvlNode RotateLeft(AvlNode x)
    {
        var y = x.Right!;
        var temporary = y.Left;

        y.Left = x;
        x.Right = temporary;

        UpdateHeight(x);
        UpdateHeight(y);

        RotationCount++;

        return y;
    }

    // Ağacın dengesini kontrol eder.
    // Dengesizlik varsa uygun rotasyonu gerçekleştirir.
    private AvlNode Rebalance(AvlNode node)
    {
        UpdateHeight(node);

        int balance = GetBalance(node);

        // LL veya LR durumları.
        if (balance > 1)
        {
            // LR: Sol çocuğun sağ tarafı daha ağırdır.
            if (GetBalance(node.Left) < 0)
            {
                LastRotation = "LR";

                node.Left = RotateLeft(node.Left!);

                return RotateRight(node);
            }

            // LL: Tek sağ rotasyon yeterlidir.
            LastRotation = "LL";

            return RotateRight(node);
        }

        // RR veya RL durumları.
        if (balance < -1)
        {
            // RL: Sağ çocuğun sol tarafı daha ağırdır.
            if (GetBalance(node.Right) > 0)
            {
                LastRotation = "RL";

                node.Right = RotateRight(node.Right!);

                return RotateLeft(node);
            }

            // RR: Tek sol rotasyon yeterlidir.
            LastRotation = "RR";

            return RotateLeft(node);
        }

        // Ağaç zaten dengeliyse rotasyon yapılmaz.
        return node;
    }

    // INSERTION (Ekleme)
    // Time Complexity: O(log n)
    public bool Insert(MenuRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);

        LastRotation = "None";

        bool inserted = false;

        _root = InsertNode(_root, record, ref inserted);

        if (inserted)
            Count++;

        return inserted;
    }

    // Recursive olarak uygun ekleme konumunu bulur.
    private AvlNode InsertNode(AvlNode? node, MenuRecord record, ref bool inserted)
    {
        if (node is null)
        {
            inserted = true;

            return new AvlNode(record);
        }

        if (record.Id < node.Record.Id)
        {
            node.Left = InsertNode(node.Left, record, ref inserted);
        }
        else if (record.Id > node.Record.Id)
        {
            node.Right = InsertNode(node.Right, record, ref inserted);
        }
        else
        {
            // Aynı ID tekrar eklenemez.
            return node;
        }

        // Eklemeden sonra ağacı yeniden dengeler.
        return Rebalance(node);
    }

    // SEARCH (Arama)
    // Time Complexity: O(log n)
    public MenuRecord? Search(int id)
    {
        return FindNode(id)?.Record;
    }

    private AvlNode? FindNode(int id)
    {
        var current = _root;

        while (current is not null)
        {
            if (id == current.Record.Id)
                return current;

            current = id < current.Record.Id ? current.Left : current.Right;
        }

        return null;
    }

    // UPDATE (Güncelleme)
    // ID değişmediği için ağacın dengesi bozulmaz.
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
    // Silme sonrasında ağaç yeniden dengelenir.
    public bool Delete(int id)
    {
        LastRotation = "None";

        bool deleted = false;

        _root = DeleteNode(_root, id, ref deleted);

        if (deleted)
            Count--;

        return deleted;
    }

    private AvlNode? DeleteNode(AvlNode? node, int id, ref bool deleted)
    {
        if (node is null)
            return null;

        if (id < node.Record.Id)
        {
            node.Left = DeleteNode(node.Left, id, ref deleted);
        }
        else if (id > node.Record.Id)
        {
            node.Right = DeleteNode(node.Right, id, ref deleted);
        }
        else
        {
            deleted = true;

            // Çocuğu yoksa veya tek çocuğu varsa.
            if (node.Left is null)
                return node.Right;

            if (node.Right is null)
                return node.Left;

            // İki çocuklu düğüm için inorder successor bulunur.
            var successor = node.Right;

            while (successor.Left is not null)
                successor = successor.Left;

            node.Record = successor.Record;

            bool successorDeleted = false;

            node.Right = DeleteNode(node.Right, successor.Record.Id, ref successorDeleted);
        }

        // Silme sonrasında yükseklik ve denge kontrol edilir.
        return Rebalance(node);
    }

    // INORDER TRAVERSAL
    // Kayıtları küçük ID'den büyük ID'ye doğru listeler.
    public IReadOnlyList<MenuRecord> GetAllOrdered()
    {
        var records = new List<MenuRecord>();

        Traverse(_root, records);

        return records.AsReadOnly();
    }

    private static void Traverse(AvlNode? node, List<MenuRecord> records)
    {
        if (node is null)
            return;

        Traverse(node.Left, records);

        records.Add(node.Record);

        Traverse(node.Right, records);
    }

    // Ağacın bütün düğümlerinin AVL kurallarına
    // uygun olup olmadığını kontrol eder.
    public bool IsBalanced()
    {
        return ValidateBalance(_root) >= 0;
    }

    private static int ValidateBalance(AvlNode? node)
    {
        if (node is null)
            return 0;

        int left = ValidateBalance(node.Left);
        int right = ValidateBalance(node.Right);

        if (left < 0 || right < 0)
            return -1;

        // Yükseklik farkı en fazla 1 olmalıdır.
        if (Math.Abs(left - right) > 1)
            return -1;

        int actualHeight = 1 + Math.Max(left, right);

        // Saklanan yüksekliğin doğruluğunu da kontrol eder.
        if (node.Height != actualHeight)
            return -1;

        return actualHeight;
    }
}
