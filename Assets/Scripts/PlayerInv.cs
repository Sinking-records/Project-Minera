using UnityEngine;

public class PlayerInv : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int dirt;
    public int stone;
    public int copper;
    public int rareCopper;
    public int maxCapacity = 20;

    public int money = 0;

    public bool AddBlock(BlockType blockType)
    {
        if (GetTotalBlocks() >= maxCapacity)
        {
            return false;
        }

        switch (blockType)
        {
            case BlockType.Dirt:
                dirt++;
                break;
            case BlockType.Stone:
                stone++;
                break;
            case BlockType.Copper:
                copper++;
                break;
            case BlockType.RareCopper:
                rareCopper++;
                break;
            default:
                return false;
        }
        return true;
    }

    public int GetTotalBlocks()
    {
        return dirt + stone + copper + rareCopper;
    }
}
