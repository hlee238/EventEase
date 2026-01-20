public class SessionState
{
    public string? CurrentUserName { get; private set; }
    public int? LastViewedEventId { get; private set; }
    public bool IsRegistered { get; private set; }

    public event Action? OnChange;

    public void SetUser(string name)
    {
        CurrentUserName = name;
        NotifyStateChanged();
    }

    public void SetLastViewedEvent(int id)
    {
        LastViewedEventId = id;
        NotifyStateChanged();
    }

    public void SetRegistrationStatus(bool status)
    {
        IsRegistered = status;
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
