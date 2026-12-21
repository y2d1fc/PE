using System;
using System.Collections.Generic;

namespace RWeb6.FW.Administration
{
  public class CollectionDelegateDictionary : Dictionary<string, CollectionDelegates.GetCollectionDelegate>
  {
    public CollectionDelegateDictionary(params CollectionDelegateKeyPairValue[] items)
    {
      foreach (CollectionDelegateKeyPairValue item in items)
      {
        this.Add(item.ShortName, item.DelegateFunction);
      }
    }
  }
}
