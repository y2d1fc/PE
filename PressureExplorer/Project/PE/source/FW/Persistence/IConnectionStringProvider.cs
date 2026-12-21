namespace RWeb6.FW.Persistence
{
    public interface IConnectionStringProvider
    {
        string ConnectionString { get; }
        DatabaseType SupportedDatabaseType { get;}
    }
}
