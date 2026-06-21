using System;

[Serializable]
public struct InventorySlot
{
    public int id;
    public int count;

    public InventorySlot(int id, int count)
    {
        this.id = id;
        this.count = count;
    }

    // Static Readonly field:
    public static readonly InventorySlot Empty = new InventorySlot(0, 0);

    // For clarity and reusability:
    public bool IsEmpty => id == 0 && count == 0;
}
