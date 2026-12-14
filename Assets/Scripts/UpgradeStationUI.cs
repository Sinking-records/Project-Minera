using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UpgradeStationUI : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject panel;

    [Header("Text")]
    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private TMP_Text currentToolText;
    [SerializeField] private TMP_Text mineLevelText;
    [SerializeField] private TMP_Text shovelStatusText;
    [SerializeField] private TMP_Text pickaxeStatusText;

    [Header("Buttons")]
    [SerializeField] private Button buyShovelButton;
    [SerializeField] private Button buyPickaxeButton;
    [SerializeField] private Button selectShovelButton;
    [SerializeField] private Button selectPickaxeButton;
    [SerializeField] private Button upgradeToolButton;
    [SerializeField] private Button upgradeMineButton;

    private UpgradeStation station;

    public void Open(UpgradeStation newStation)
    {
        station = newStation;

        panel.SetActive(true);
        Refresh();
    }

    public void Close()
    {
        panel.SetActive(false);
    }

    public void BuyShovel()
    {
        station.BuyShovel();
        Refresh();
    }

    public void BuyPickaxe()
    {
        station.BuyPickaxe();
        Refresh();
    }

    public void SelectShovel()
    {
        station.SelectShovel();
        Refresh();
    }

    public void SelectPickaxe()
    {
        station.SelectPickaxe();
        Refresh();
    }

    public void UpgradeTool()
    {
        station.UpgradeSelectedTool();
        Refresh();
    }

    public void UpgradeMine()
    {
        station.UpgradeMine();
        Refresh();
    }
    

    private void Refresh()
    {
        if (station == null)
            return;

        PlayerTool playerTool =
            GetPlayerTool();

        PlayerInv playerInventory =
            GetPlayerInventory();

        if (playerTool == null ||
            playerInventory == null)
        {
            return;
        }

        moneyText.text =
            $"Money: {playerInventory.money}";

        currentToolText.text =
            $"Current tool: " +
            $"{playerTool.currentTool.name}\n" +
            $"Level: " +
            $"{playerTool.GetSelectedToolLevel()}\n" +
            $"Upgrade cost: " +
            $"{station.GetToolUpgradeCost()}";

        mineLevelText.text =
            $"Mine level: {station.GetMineLevel()}\n" +
            $"Upgrade cost: {station.GetMineUpgradeCost()}";
            

        bool ownsShovel =
            playerTool.HasTool(playerTool.shovel);

        bool ownsPickaxe =
            playerTool.HasTool(playerTool.pickaxe);

        shovelStatusText.text =
            ownsShovel
                ? "Shovel: Owned"
                : $"Shovel: Locked ({playerTool.shovel.purchaseCost})";

        pickaxeStatusText.text =
            ownsPickaxe
                ? "Pickaxe: Owned"
                : $"Pickaxe: Locked ({playerTool.pickaxe.purchaseCost})";

        buyShovelButton.interactable =
            !ownsShovel;

        buyPickaxeButton.interactable =
            !ownsPickaxe;

        selectShovelButton.interactable =
            ownsShovel;

        selectPickaxeButton.interactable =
            ownsPickaxe;
    }

    private PlayerTool GetPlayerTool()
    {
        return FindAnyObjectByType<PlayerTool>();
    }

    private PlayerInv GetPlayerInventory()
    {
        return FindAnyObjectByType<PlayerInv>();
    }
}