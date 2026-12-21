using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb6.FW.Persistence
{
  public interface IObjectDeletable
  {
    bool CanBeDeleted();
    void CascadeDelete(string sessionKey);
  }
}
