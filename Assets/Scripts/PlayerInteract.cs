using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    [Header("Interaction Settings")]
    [Tooltip("Reach of the interaction ray. Determines how far the player can interact with objects.")]
    [SerializeField] private float interactionDistance = 3f;

    [Tooltip("Radius of the interaction sphere. Affects how easy it is to hit objects (try 0.1 - 0.3).")]
    [SerializeField] private float interactionRadius = 0.2f;

    [Tooltip("Select which layers can be hit (set to 'Everything' or create your own 'Interactable' layer).")]
    [SerializeField] private LayerMask interactableLayer = ~0; // 

    private Camera playerCamera;
    //private PlayerUi playerUi;
    private InputManager inputManager;
    

    private Interactable _currentInteractable;

    void Start()
    {
        // Haetaan kamerakomponentti PlayerLook-skriptistä, tai varmuuden vuoksi pääkamera jos se puuttuu
        PlayerLook playerLook = GetComponent<PlayerLook>();
        playerCamera = playerLook != null ? playerLook.cam : Camera.main;
        
        playerUi = GetComponent<PlayerUi>();
        inputManager = GetComponent<InputManager>();
    }

    void Update()
    {
        CheckForInteractable();
        HandleInteractionInput();
    }

    private void CheckForInteractable()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        
        // Piirretään punainen apuviiva Scene-näkymään editorissa
        Debug.DrawRay(ray.origin, ray.direction * interactionDistance, Color.red);
        
        // Käytetään paksua SphereCastia tavallisen ohuen Raycastin sijaan
        if (Physics.SphereCast(ray.origin, interactionRadius, ray.direction, out RaycastHit hit, interactionDistance, interactableLayer))
        {
            // Haetaan Interactable-komponentti osutusta kohteesta
            Interactable interactable = hit.collider.GetComponentInParent<Interactable>();

            if (interactable != null)
            {
                // Päivitetään UI-teksti VAIN silloin, kun katsottava kohde oikeasti vaihtuu
                if (interactable != _currentInteractable)
                {
                    _currentInteractable = interactable;
                    playerUi.UpdateText(_currentInteractable.interactionPrompt);
                }
                return; // Kohde löytyi ja käsiteltiin, poistutaan metodista
            }
        }

        // Jos säde ei osunut mihinkään tai kohteessa ei ollut Interactable-skriptiä
        if (_currentInteractable != null)
        {
            _currentInteractable = null;
            playerUi.UpdateText(""); // Tyhjennetään UI-teksti vain kerran, kun katse siirtyy pois
        }
    }

    private void HandleInteractionInput()
    {

        if (_currentInteractable == null) return;

        if (_currentInteractable.inputType == InteractionInputType.EKey && inputManager.InteractPressed())
        {
            _currentInteractable.BaseInteract();
        } else if (_currentInteractable.inputType == InteractionInputType.LeftClick)
        {
            if (Input.GetMouseButtonDown(0))
            {
                _currentInteractable.BaseInteract();
            }
            if (Input.GetMouseButtonUp(0))
            {
                _currentInteractable.StopInteract();
            }
        }
    }
}
