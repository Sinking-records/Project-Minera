using UnityEngine;
using System.Collections;

public class MineBlock : Interactable
{
 public BlockData blockData;
 private bool hasBeenMined = false;
 private bool isMining = false;
 public new InteractionInputType inputType = InteractionInputType.LeftClick;


 protected override void Interact()
 {
  if (hasBeenMined || isMining)
  {
   return;
  }

 }
 private IEnumerator MineBlockCoroutine(){
  PlayerTool playerTool = FindAnyObjectByType<PlayerTool>();

  if (!(playerTool != null && playerTool.CanMineBlock(blockData)))
  {
   Debug.Log("Cannot mine this block with the current tool.");
   yield break;
  }
  float miningSpeed = playerTool.GetSelectedToolMiningSpeed();
  float miningTime = blockData.miningTime / miningSpeed;

  isMining = true;
  float elapsedTime = 0f;
  while (elapsedTime < miningTime)
  {
   elapsedTime += Time.deltaTime;
   yield return null;
  }
  hasBeenMined = true;
  isMining = false;
  MineGenerator mineGenerator = FindAnyObjectByType<MineGenerator>();
  if (mineGenerator != null)
  {
   mineGenerator.BlockMined(this);
  }

  }
  }
