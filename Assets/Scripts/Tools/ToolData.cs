using UnityEngine;

[CreateAssetMenu(fileName = "NewTool", menuName = "Mining/Tool Data")]
public class ToolData : ScriptableObject
{
    public ToolType toolType;
    [Min(1)]
    public int toolLevel = 1;
    public int miningPower = 1;
    public float miningSpeed = 1f;

}