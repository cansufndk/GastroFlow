using GastroFlow.Algorithms.Models;

namespace GastroFlow.Algorithms.Trees;

// Binary Search Tree içerisindeki bir düğümü temsil eder.
// Her düğüm bir kayıt ve iki çocuk düğüm içerebilir.
internal sealed class BstNode
{
    public MenuRecord Record { get; set; }

    // Mevcut ID'den küçük kayıtları tutar.
    public BstNode? Left { get; set; }

    // Mevcut ID'den büyük kayıtları tutar.
    public BstNode? Right { get; set; }

    public BstNode(MenuRecord record)
    {
        Record = record;
    }
}
