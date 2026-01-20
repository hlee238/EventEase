public class AttendanceTracker
{
    private readonly Dictionary<int, HashSet<string>> _attendance 
        = new Dictionary<int, HashSet<string>>();

    public event Action? OnChange;

    public void MarkAttendance(int eventId, string userName)
    {
        if (!_attendance.ContainsKey(eventId))
            _attendance[eventId] = new HashSet<string>();

        _attendance[eventId].Add(userName);
        NotifyStateChanged();
    }

    public int GetAttendanceCount(int eventId)
    {
        return _attendance.ContainsKey(eventId)
            ? _attendance[eventId].Count
            : 0;
    }

    public IEnumerable<string> GetAttendees(int eventId)
    {
        return _attendance.ContainsKey(eventId)
            ? _attendance[eventId]
            : Enumerable.Empty<string>();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
