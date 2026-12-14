using UnityEngine;
using System.Collections;

public class MineBlock : Interactable
{
    public BlockData blockData;

    private bool hasBeenMined = false;
    private bool isMining = false;

    protected override void Interact()
    {
        if (hasBeenMined || isMining)
        {
            return;
        }

        StartCoroutine(MineBlockCoroutine());
    }

    private IEnumerator MineBlockCoroutine()
    {
        PlayerTool playerTool =
            FindAnyObjectByType<PlayerTool>();

        if (playerTool == null)
        {
            Debug.LogWarning(
                "No PlayerTool found in the scene."
            );

            yield break;
        }

        if (blockData == null)
        {
            Debug.LogWarning(
                "BlockData is missing on this block."
            );

            yield break;
        }

        if (!playerTool.CanMineBlock(blockData))
        {
            Debug.Log(
                "Cannot mine this block with the current tool."
            );

            yield break;
        }

        float miningSpeed =
            playerTool.GetSelectedToolMiningSpeed();

        if (miningSpeed <= 0f)
        {
            Debug.LogWarning(
                "Mining speed must be greater than zero."
            );

            yield break;
        }

        float miningTime =
            blockData.miningTime / miningSpeed;

        isMining = true;

        float elapsedTime = 0f;

        while (elapsedTime < miningTime)
        {
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        hasBeenMined = true;
        isMining = false;

        MineGenerator mineGenerator =
            FindAnyObjectByType<MineGenerator>();

        if (mineGenerator != null)
        {
            mineGenerator.BlockMined(this);
        }
        else
        {
            Debug.LogWarning(
                "No MineGenerator found in the scene."
            );
        }
    }
}