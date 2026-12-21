using System;

namespace RWeb.Infrastructure.Interface
{
    public class ActionCatalogArg
    {
        private object _target;
        private bool _security;
        private object _result;
        private Exception _exception;
        private string _sessionKey;
       
        public ActionCatalogArg(object target, string sessionKey)
        {
            _target = target;
            _sessionKey = sessionKey;
        }

        public object Target
        {
            get { return _target; }
            set { _target = value; }
        }

        public bool Security
        {
            get { return _security; }
            set { _security = value; }
        }

        public object Result
        {
            get { return _result; }
            set { _result = value; }
        }

        public Exception Exception
        {
            get { return _exception; }
            set { _exception = value; }
        }

      public string SessionKey
      {
        get { return _sessionKey; }
        set { _sessionKey = value; }
      }
    }
}
