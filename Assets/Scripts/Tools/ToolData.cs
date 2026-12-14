using UnityEngine;

[CreateAssetMenu(fileName = "NewTool", menuName = "Mining/Tool Data")]
public class ToolData : ScriptableObject
{
    [Header("Identity")]
    public string toolName;
    public ToolType toolType;

    [Header("Purchase")]
    public int purchaseCost = 25;

    [Header("Upgrade")]
    public int upgradeCost = 10;
    public int upgradeCostIncrease = 10;

    [Header("Mining Stats")]
    public int level = 1;

    public float miningSpeed = 1f;

}