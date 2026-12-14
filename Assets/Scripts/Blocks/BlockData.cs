using UnityEngine;
[CreateAssetMenu(fileName = "NewBlock", menuName = "Mining/Block Data")]
public class BlockData : ScriptableObject
{
    public BlockType blockType;
    public string blockName;
    public int hardness;
    public float miningTime = 1f;
    public ToolType requiredTool;
    public int requiredToolLevel;
    public Material blockMaterial;
}