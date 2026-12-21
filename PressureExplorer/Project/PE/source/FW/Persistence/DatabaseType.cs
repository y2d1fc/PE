using System;

namespace RWeb6.FW.Persistence
{
    /// <summary>
    /// Database Type
    /// </summary>
    [Flags]
    public enum DatabaseType
    {
        None = 0,
        MsSql2000 = 1,
        MsSql2005 = 2,
        MsAccess = 4
    }
}
