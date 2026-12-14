using UnityEngine;

public class MineGenerator : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject blockPrefab;
    [Header("Block Assets")]
    public BlockData dirt;
    public BlockData stone;
    public BlockData copper;
    public BlockData rareCopper;
    [Header("Mine Size")]
    public int width = 2;
    public int height = 2;
    public int depth = 2;
    [Header("Mine Level")]
    public int mineLevel = 1;
    [Header("Regeneration")]
    public float regenerationTime = 60f;
    public PlayerInv playerInventory;
    private bool regenerationStarted;
    public int MineLevel => mineLevel;
    public void UpgradeMineLevel()
    {
        mineLevel++;
        ClearMine();
        GenerateMine();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GenerateMine();
    }
    public void GenerateMine()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                for (int z = 0; z < depth; z++)
                {
                    BlockData chosenBlock = ChooseBlock(x,y,z);
                    GameObject newBlock = Instantiate(blockPrefab, new Vector3(x, y, z), Quaternion.identity, transform);

                    MineBlock mineBlock = newBlock.GetComponent<MineBlock>();

                    if (mineBlock != null)
                    {
                        mineBlock.blockData = chosenBlock;
                    }
                }
            }
        }
    }

    private BlockData ChooseBlock(int x, int y, int z)
    {
        float randomNumber = Random.value;
        if (mineLevel >= 3 && randomNumber < 0.10f)
        {
            return rareCopper;
        }
        if (mineLevel >= 2 && randomNumber < 0.40f)
        {
            return stone;
        }
        if (randomNumber < 0.55f)
        {
            return copper;
        }
        return dirt;
    }

    public void ClearMine()
    {

        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
    }

    public void UpgradeMine()
    {
        mineLevel++;
        width += 2;
        height += 1;
        depth += 1;

        GenerateMine();
    }

    public void BlockMined(MineBlock block)
    {
        if (playerInventory != null)
        {
            playerInventory.AddBlock(block.blockData.blockType);
        }
        Destroy(block.gameObject);
        if (!regenerationStarted)
        {
            regenerationStarted = true;
            Invoke("RegenerateMine", regenerationTime);
        }
    }
    private void RegenerateMine()
    {
        GenerateMine();
        regenerationStarted = false;
    }

}
