namespace Loki.Interactions
{
    public interface IInteractable
    {
        void Interact();
        string GetInteractionPrompt();
        bool CanInteract();
    }
}