using GastroFlow.Algorithms.Models;

namespace GastroFlow.Algorithms.Trees;

// AVL ağacındaki bir düğümü temsil eder.
internal sealed class AvlNode
{
    public MenuRecord Record { get; set; }

    public AvlNode? Left { get; set; }
    public AvlNode? Right { get; set; }

    // Düğümün yüksekliğini saklar.
    // Yeni oluşturulan yaprak düğümün yüksekliği 1'dir.
    public int Height { get; set; } = 1;

    public AvlNode(MenuRecord record)
    {
        Record = record;
    }
}
