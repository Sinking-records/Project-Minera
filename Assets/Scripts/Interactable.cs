using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    public string interactionPrompt;
    public InteractionInputType inputType = InteractionInputType.EKey;
    public void BaseInteract()
    {
        Interact();
    }
    protected virtual void Interact()
    {
        
    }
    public virtual void StopInteract()
    {
        
    }
}
