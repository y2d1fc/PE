using System;

namespace RWeb6.FW.Administration
{
  public class InvalidDelegateObjectParameter : Exception
  {
    public InvalidDelegateObjectParameter(Type ExpectedType, Type PassedType)
      : base("Invalid delegate object parameter, expected: '" + ExpectedType.Name + "', passed: '" + PassedType.Name + "'.")
    {
    }

  }
}
