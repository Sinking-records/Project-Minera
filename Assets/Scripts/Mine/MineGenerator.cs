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
    public int width = 10;
    public int height = 10;
    public int depth = 4;
    [Header("Mine Level")]
    public int mineLevel = 1;
    [Header("Regeneration")]
    public float regenerationTime = 10f;
    public PlayerInv playerInventory;
    private bool regenerationStarted;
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
        if (randomNumber < 0.15f)
        {
            return copper;
        }
        if (mineLevel >= 3 && randomNumber < 0.20f)
        {
            return rareCopper;
        }
        if (mineLevel >= 2 && randomNumber < 0.60f)
        {
            return stone;
        }
        return dirt;
    }

    public void ClearMine()
    {

        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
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

    // Update is called once per frame
    void Update()
    {
        
    }
}
