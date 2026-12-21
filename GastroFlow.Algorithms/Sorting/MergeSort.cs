using GastroFlow.Algorithms.Models;

namespace GastroFlow.Algorithms.Sorting;

// Merge Sort sıralama algoritmasının implementasyonu.
// Divide and Conquer (Böl ve Yönet) yaklaşımını kullanır.
public static class MergeSort
{
    // Kayıtları verilen karşılaştırma kuralına göre sıralar.
    public static IReadOnlyList<MenuRecord> Sort(
        IEnumerable<MenuRecord> records,
        Comparison<MenuRecord> comparison
    )
    {
        // Orijinal koleksiyonun değişmesini engeller.
        var array = records.ToArray();

        var temporary = new MenuRecord[array.Length];

        SortInternal(array, temporary, 0, array.Length - 1, comparison);

        return Array.AsReadOnly(array);
    }

    // Diziyi ID değerine göre sıralar.
    public static IReadOnlyList<MenuRecord> SortById(IEnumerable<MenuRecord> records)
    {
        return Sort(records, (a, b) => a.Id.CompareTo(b.Id));
    }

    // Diziyi fiyat değerine göre sıralar.
    public static IReadOnlyList<MenuRecord> SortByPrice(IEnumerable<MenuRecord> records)
    {
        return Sort(records, (a, b) => a.Price.CompareTo(b.Price));
    }

    // Diziyi recursive olarak iki parçaya böler.
    private static void SortInternal(
        MenuRecord[] array,
        MenuRecord[] temporary,
        int left,
        int right,
        Comparison<MenuRecord> comparison
    )
    {
        // Tek elemanlı veya boş diziler zaten sıralıdır.
        if (left >= right)
            return;

        int middle = left + (right - left) / 2;

        // Sol yarıyı sıralar.
        SortInternal(array, temporary, left, middle, comparison);

        // Sağ yarıyı sıralar.
        SortInternal(array, temporary, middle + 1, right, comparison);

        // İki sıralı parçayı birleştirir.
        Merge(array, temporary, left, middle, right, comparison);
    }

    // İki sıralı alt diziyi tek sıralı diziye dönüştürür.
    private static void Merge(
        MenuRecord[] array,
        MenuRecord[] temporary,
        int left,
        int middle,
        int right,
        Comparison<MenuRecord> comparison
    )
    {
        int i = left;
        int j = middle + 1;
        int k = left;

        // İki parçadaki elemanları karşılaştırır.
        while (i <= middle && j <= right)
        {
            if (comparison(array[i], array[j]) <= 0)
                temporary[k++] = array[i++];
            else
                temporary[k++] = array[j++];
        }

        // Sol tarafta kalan elemanları ekler.
        while (i <= middle)
            temporary[k++] = array[i++];

        // Sağ tarafta kalan elemanları ekler.
        while (j <= right)
            temporary[k++] = array[j++];

        // Sıralanan elemanları orijinal çalışma dizisine aktarır.
        for (int index = left; index <= right; index++)
            array[index] = temporary[index];
    }
}
