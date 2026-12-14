using UnityEngine;

public class UpgradeStation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerTool playerTool;
    [SerializeField] private PlayerInv playerInventory;
    [SerializeField] private MineUpgrade mineUpgrade;

    public bool BuyShovel()
    {
        if (playerTool == null ||
            playerInventory == null)
        {
            return false;
        }

        return playerTool.BuyTool(
            playerTool.shovel,
            playerInventory
        );
    }

    public bool BuyPickaxe()
    {
        if (playerTool == null ||
            playerInventory == null)
        {
            return false;
        }

        return playerTool.BuyTool(
            playerTool.pickaxe,
            playerInventory
        );
    }

    public bool UpgradeSelectedTool()
    {
        if (playerTool == null ||
            playerInventory == null)
        {
            return false;
        }

        if (playerTool.currentTool == null)
            return false;

        return playerTool.UpgradeTool(
            playerTool.currentTool,
            playerInventory
        );
    }

    public bool UpgradeMine()
    {
        if (mineUpgrade == null)
            return false;

        return mineUpgrade.UpgradeMine();
    }

    public bool SelectFist()
    {
        if (!playerTool.HasTool(playerTool.fist))
            return false;

        playerTool.currentTool = playerTool.fist;
        return true;
    }

    public bool SelectShovel()
    {
        if (!playerTool.HasTool(playerTool.shovel))
        {
            Debug.Log(
                "Buy the shovel before selecting it."
            );

            return false;
        }

        playerTool.currentTool = playerTool.shovel;
        return true;
    }

    public bool SelectPickaxe()
    {
        if (!playerTool.HasTool(playerTool.pickaxe))
        {
            Debug.Log(
                "Buy the pickaxe before selecting it."
            );

            return false;
        }

        playerTool.currentTool = playerTool.pickaxe;
        return true;
    }

    public int GetToolUpgradeCost()
    {
        if (playerTool == null ||
            playerTool.currentTool == null)
        {
            return 0;
        }

        return playerTool.getUpgradeCost(
            playerTool.currentTool
        );
    }

    public int GetMineUpgradeCost()
    {
        if (mineUpgrade == null)
            return 0;

        return mineUpgrade.GetUpgradeCost();
    }
    public int GetMineLevel()
{
    if (mineUpgrade == null)
        return 0;

    return mineUpgrade.GetMineLevel();
}
}