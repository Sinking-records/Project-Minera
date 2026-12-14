using UnityEngine;

public class MineBlock : Interactable
{
 public BlockData blockData;
 private bool hasBeenMined = false;
 private void OnMouseDown()
 {
  Interact();
 }
 protected override void Interact()
 {
  if (!hasBeenMined)
{
   return;
  }

  PlayerTool playerTool = FindAnyObjectByType<PlayerTool>();

  if (!(playerTool != null && playerTool.CanMineBlock(blockData)))
  {
   return;
  }

  hasBeenMined = true;
  MineGenerator mine = GetComponentInParent<MineGenerator>();
    if (mine != null)
    {
     mine.BlockMined(this);
    } else
        {
            Destroy(gameObject);
        }
 }
}
