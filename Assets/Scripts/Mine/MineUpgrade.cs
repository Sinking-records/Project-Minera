using UnityEngine;

public class MineUpgrade : MonoBehaviour
{
    [Header("Upgrade Settings")]
    [SerializeField] private int upgradeCost = 10;
    [SerializeField] private int costIncreasePerLevel = 10;

    [Header("References")]
    [SerializeField] private MineGenerator mineGenerator;
    [SerializeField] private PlayerInv playerInventory;

    public int GetMineLevel()
    {
    if (mineGenerator == null)
        return 0;

    return mineGenerator.MineLevel;
    }
    public int GetUpgradeCost()
    {
        if (mineGenerator == null)
            return 0;

        return upgradeCost +
               ((mineGenerator.MineLevel - 1) *
                costIncreasePerLevel);
    }

    public bool UpgradeMine()
    {
        if (mineGenerator == null ||
            playerInventory == null)
        {
            Debug.LogWarning(
                "MineGenerator or PlayerInv is missing."
            );

            return false;
        }

        int currentUpgradeCost = GetUpgradeCost();

        if (playerInventory.money < currentUpgradeCost)
        {
            Debug.Log(
                "Not enough money to upgrade the mine."
            );

            return false;
        }

        playerInventory.money -= currentUpgradeCost;

        mineGenerator.UpgradeMineLevel();

        Debug.Log(
            $"Mine upgraded to level " +
            $"{mineGenerator.MineLevel}."
        );

        return true;
    }
}