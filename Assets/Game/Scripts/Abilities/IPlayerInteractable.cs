using UnityEngine;

/// <summary>
/// Contract for world objects that Aria can use with the interaction button.
/// </summary>
public interface IPlayerInteractable
{
    string InteractionPrompt { get; }
    bool CanInteract(Transform interactor);
    void Interact(Transform interactor);
}
