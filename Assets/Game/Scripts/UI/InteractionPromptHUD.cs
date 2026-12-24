using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Bridges the current world-interaction target to the mobile prompt and button UI.
/// The button should call OnInteractButtonPressed from its OnClick event.
/// </summary>
public sealed class InteractionPromptHUD : MonoBehaviour
{
    [Header("Interaction source")]
    [SerializeField] private AriaInteractionController interactionController;
    [SerializeField] private AriaPlayerInput playerInput;

    [Header("UI references")]
    [SerializeField] private GameObject promptRoot;
    [SerializeField] private Text promptText;
    [SerializeField] private GameObject interactButtonRoot;

    private void Awake()
    {
        if (interactionController == null)
            interactionController = FindFirstObjectByType<AriaInteractionController>();

        if (playerInput == null)
            playerInput = FindFirstObjectByType<AriaPlayerInput>();
    }

    private void OnEnable()
    {
        if (interactionController != null)
        {
            interactionController.PromptChanged += HandlePromptChanged;
            HandlePromptChanged(interactionController.CurrentPrompt);
        }
        else
        {
            HandlePromptChanged(string.Empty);
            Debug.LogWarning("[InteractionPromptHUD] AriaInteractionController is not assigned or available.", this);
        }
    }

    private void OnDisable()
    {
        if (interactionController != null)
            interactionController.PromptChanged -= HandlePromptChanged;

        // The HUD may be disabled independently of its Canvas roots.
        HandlePromptChanged(string.Empty);
    }

    /// <summary>Connect the mobile UI Button OnClick event to this method.</summary>
    public void OnInteractButtonPressed()
    {
        if (playerInput != null)
            playerInput.PressInteract();
    }

    private void HandlePromptChanged(string prompt)
    {
        bool canShow = !string.IsNullOrWhiteSpace(prompt);

        if (promptText != null)
            promptText.text = canShow ? prompt : string.Empty;

        if (promptRoot != null && promptRoot.activeSelf != canShow)
            promptRoot.SetActive(canShow);

        if (interactButtonRoot != null && interactButtonRoot.activeSelf != canShow)
            interactButtonRoot.SetActive(canShow);
    }
}
