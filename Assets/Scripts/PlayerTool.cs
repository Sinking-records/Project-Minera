using UnityEngine;

public class PlayerTool : MonoBehaviour
{
    public ToolData fist;
    private bool hasFist = true;
    public ToolData shovel;
    private bool hasShovel = false;
    public ToolData pickaxe;
    private bool hasPickaxe = false;

    public ToolData currentTool;

    [Header("Tool Levels")]
    public int fistLevel = 1;
    public int shovelLevel = 1;
    public int axeLevel = 1;

    [Header("Upgrade Settings")]
    [SerializeField] private int startingUpgradeCost = 5;
    [SerializeField] private int costIncreasePerLevel = 5;
    [SerializeField] private int powerIncreasePerLevel = 1;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentTool = fist;
    }

    public bool HasTool(ToolData tool)
    {
        if (tool == fist)
        {
            return hasFist;
        }
        else if (tool == shovel)
        {
            return hasShovel;
        }
        else if (tool == pickaxe)
        {
            return hasPickaxe;
        }
        return false;
    }
    public int GetSelectedToolLevel()
    {
        if (currentTool == fist)
        {
            return fistLevel;
        }
        else if (currentTool == shovel)
        {
            return shovelLevel;
        }
        else if (currentTool == pickaxe)
        {
            return axeLevel;
        }
        return 0;
    }
    public int getUpgradeCost(ToolData tool)
    {
        int currentLevel = 0;
        if (tool == fist)
        {
            currentLevel = fistLevel;
        }
        else if (tool == shovel)
        {
            currentLevel = shovelLevel;
        }
        else if (tool == pickaxe)
        {
            currentLevel = axeLevel;
        }
        return startingUpgradeCost + (currentLevel - 1) * costIncreasePerLevel;
    }

    public int GetSelectedToolPower()
    {
        if (currentTool == fist)
        {
            return fistLevel;
        }
        else if (currentTool == shovel)
        {
            return shovelLevel;
        }
        else if (currentTool == pickaxe)
        {
            return axeLevel;
        }
        return 0;
    }
    public int UpgradeToolPower(ToolData tool)
    {
        if (tool == fist)
        {
            fistLevel += powerIncreasePerLevel;
            return fistLevel;
        }
        else if (tool == shovel)
        {
            shovelLevel += powerIncreasePerLevel;
            return shovelLevel;
        }
        else if (tool == pickaxe)
        {
            axeLevel += powerIncreasePerLevel;
            return axeLevel;
        }
        return 0;
    }
    public float GetSelectedToolMiningSpeed()
    {
        if (currentTool == null)
        {
            return 0f;
        }
        int level = GetSelectedToolLevel();
        return currentTool.miningSpeed + ((level-1) * 0.1f); // Oletetaan, että jokainen taso lisää kaivamisnopeutta 0.1
    }

    // Update is called once per frame
    public bool CanMineBlock(BlockData block)
    {
        if (currentTool == null )
        {
            return false;
        }
        if (!HasTool(currentTool))
        {
            return false;
        }
        if (currentTool.level < block.requiredToolLevel)
        {
            return false;
        }
        if (currentTool.toolType != block.requiredTool)
        {
            return false;
        }
        return true;
    }

    public bool BuyTool(ToolData tool, PlayerInv playerInventory)
    {
        if (playerInventory.money >= tool.purchaseCost && !HasTool(tool))
        {
            playerInventory.money -= tool.purchaseCost;
            if (tool == shovel)
            {
                hasShovel = true;
            }
            else if (tool == pickaxe)
            {
                hasPickaxe = true;
            }
            return true;
        }
        return false;
    }
    public bool UpgradeTool(ToolData tool, PlayerInv playerInventory)
    {
        int upgradeCost = getUpgradeCost(tool);
        if (playerInventory.money >= upgradeCost && HasTool(tool))
        {
            playerInventory.money -= upgradeCost;
            UpgradeToolPower(tool);
            return true;
        }
        return false;
    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1) && hasFist)
        {
            currentTool = fist;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2) && hasShovel)
        {
            currentTool = shovel;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3) && hasPickaxe)
        {
            currentTool = pickaxe;
        }
    }
}
