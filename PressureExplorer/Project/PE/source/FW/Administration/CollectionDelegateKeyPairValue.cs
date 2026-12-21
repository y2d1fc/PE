using System;

namespace RWeb6.FW.Administration
{
  public class CollectionDelegateKeyPairValue
  {
    #region Fields
    private string shortName;
    private CollectionDelegates.GetCollectionDelegate delegateFunction;
    #endregion

    #region Properties
    public string ShortName
    {
      get
      {
        return shortName;
      }
      set
      {
        shortName = value;
      }
    }

    public CollectionDelegates.GetCollectionDelegate DelegateFunction
    {
      get
      {
        return this.delegateFunction;
      }
      set
      {
        this.delegateFunction = value;
      }
    }
    #endregion

    #region Constructors
    public CollectionDelegateKeyPairValue(string ShortName, CollectionDelegates.GetCollectionDelegate DelegateFunction)
    {
      this.shortName = ShortName;
      this.delegateFunction = DelegateFunction;
    }
    #endregion

  }
}
