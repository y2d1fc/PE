using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb.Infrastructure.Security.Authorization.Interface
{
  public class WellIDLocatorAttribute : Attribute 
  {
    private bool throwOnGuidEmptyValue = true;

    public bool ThrowOnGuidEmptyValue
    {
      get { return throwOnGuidEmptyValue; }
      set { throwOnGuidEmptyValue = value; }
    }
  }
}
