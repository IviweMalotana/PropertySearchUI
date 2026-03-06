namespace PropertySearchUI.Services;

public class QueryHistoryService
{
    public event Action? OnChange;

    public List<string> Queries { get; private set; } = new();

    public void AddQuery(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return;

        Queries.Remove(query);
        Queries.Insert(0, query);

        OnChange?.Invoke();
    }
}