namespace ChessBackend.Modules.Multiplayer.Domain.Interfaces;

public interface IConnectionRepository<T> where T : notnull
{
    bool TryGetConnection(T key, out string? connectionId);
    void AddOrUpdate(T key, string connectionId);
    void RemoveByConnectionId(string connectionId);
}

public interface IUserConnectionTracker : IConnectionRepository<string>
{
}
