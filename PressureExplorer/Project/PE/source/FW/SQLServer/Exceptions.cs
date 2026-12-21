using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb6.FW.SQLServer
{
  public class InvalidDatabaseException : DatabaseException
  {
    public InvalidDatabaseException(string databaseName)
      : base("Database '" + databaseName + "' not found.", databaseName)
    {
    }
  }

  public class DatabaseAlreadyExistsException : DatabaseException
  {
    public DatabaseAlreadyExistsException(string databaseName)
      : base("Database '" + databaseName + "' already exists.", databaseName)
    {
      

    }
  }

  public abstract class DatabaseException : System.Exception
  {
    private string databaseName;

    public string DatabaseName
    {
      get
      {
        return databaseName;
      }
      set
      {
        databaseName = value;
      }
    }

    public DatabaseException(string Message, string databaseName)
      : base(Message)
    {
      this.databaseName = databaseName;
    }
  }

  public class UserAlreadyExistsException : System.Exception
  {
    public UserAlreadyExistsException(string userName)
      : base("User '" + userName + "' already exists.")
    {
    }
  }
}
