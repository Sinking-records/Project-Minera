using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    public string interactionPrompt;
    public void BaseInteract()
    {
        Interact();
    }
    protected virtual void Interact()
    {
        
    }
}
