using UnityEngine;

public class PlayerTool : MonoBehaviour
{
    public ToolData fist;
    public ToolData shovel;
    public ToolData pickaxe;

    public ToolData currentTool;
    public ToolData[] ownedTools;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentTool = fist;
        ownedTools = new ToolData[] { fist };
    }
    public void SetCurrentTool(ToolData tool)
    {
        if (!System.Array.Exists(ownedTools, t => t == tool))
        {
            Debug.LogWarning("Player does not own this tool.");
            return;
        }
        currentTool = tool;
    }

    // Update is called once per frame
    public bool CanMineBlock(BlockData block)
    {
        if (currentTool == null)
        {
            return false;
        }
        if (currentTool.toolLevel < block.requiredToolLevel)
        {
            return false;
        }
        if (currentTool.toolType != block.requiredTool)
        {
            return false;
        }
        return true;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SetCurrentTool(fist);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SetCurrentTool(shovel);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            SetCurrentTool(pickaxe);
        }
    }
}
