using System;
using System.Collections;

namespace RWeb.Infrastructure.Interface
{
    public interface IBridge
    {
        Type Child
        {
            get;
            set;
        }
        Type Parent
        {
            get;
            set;
        }
        string ParentCollectionName
        {
            get;
            set;
        }
        string ForeignKeyName
        {
            get;
            set;
        }
        IList GetResults(string sessionKey,object parentObject);

        
        //IList GetResults(ISession session, object parentObject);
    }
}
