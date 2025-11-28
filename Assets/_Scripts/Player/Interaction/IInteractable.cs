namespace _Scripts.Player.Interaction
{
    public interface IInteractable
    {
        void Interact();
        string GetInteractionPrompt();
        bool CanInteract();
    }
}