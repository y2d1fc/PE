using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb6.FW.SQLServer
{
  public class CompleteEventArgs : EventArgs
  {
    private string error = string.Empty;

    public CompleteEventArgs()
      : base()
    {
    }

    public CompleteEventArgs(string Error)
      : base()
    {
      error = Error;
    }

    public string Error
    {
      get
      {
        return error;
      }
    }
  }

  public class PercentCompleteEventArgs : CompleteEventArgs
  {
    private int percent;

    public PercentCompleteEventArgs()
      : base()
    {
    }

    public PercentCompleteEventArgs(int Percent)
      : base()
    {
      percent = Percent;
    }

    public PercentCompleteEventArgs(string Error, int Percent)
      : base(Error)
    {
      percent = Percent;
    }

    public int Percent
    {
      get
      {
        return percent;
      }
    }
  }

    //ARS-20120720 ex ARS-20120718
    public class SyncErrorEventArgs : EventArgs
    {
        private string message = string.Empty;
        private bool cancel = false;

        public SyncErrorEventArgs()
            : base()
        {
        }

        public SyncErrorEventArgs(string Message, ref bool Cancel)
            : base()
        {
            message = Message;
            cancel = Cancel;
        }

        public string Message
        {
            get
            {
                return message;
            }
        }

        public bool Cancel
        {
            get { return cancel; }
            set { cancel = value; }
        }
    }

    public class SyncProgressEventArgs : CompleteEventArgs
    {
        private int percent;
        private bool cancel;

        public SyncProgressEventArgs()
            : base()
        {
        }

        public SyncProgressEventArgs(int Percent, ref bool Cancel)
            : base()
        {
            percent = Percent;
            cancel = Cancel;
        }

        public SyncProgressEventArgs(string Message, int Percent, ref bool Cancel)
            : base(Message)
        {
            percent = Percent;
            cancel = Cancel;
        }

        public int Percent
        {
            get
            {
                return percent;
            }
        }

        public bool Cancel
        {
            get { return cancel; }
            set { cancel = value; }
        }

        public string Message
        {
            get
            {
                return base.Error;
            }
        }
    }

    public class SyncCompletedEventArgs : EventArgs
    {
        private string message = string.Empty;

        public SyncCompletedEventArgs()
            : base()
        {
        }

        public SyncCompletedEventArgs(string Message)
            : base()
        {
            message = Message;
        }

        public string Message
        {
            get
            {
                return message;
            }
        }
    }

    //end of ARS-20120720 ex ARS-20120718
}

