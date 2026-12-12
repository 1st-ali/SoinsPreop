namespace SoinsPreop
{
    public interface IInteractable
    {
        string Prompt { get; }
        void Interact(Interactor who);
    }
}
