using System;
using RWeb6.FW.Persistence;

namespace RWeb.Infrastructure.SharedUI.Interface
{
    public class DataEventArgs : EventArgs
    {
        private BOBase dataObject;
        private bool readOnly = false;
        private bool cancel = false;
        private string errorMessage;

        public DataEventArgs(BOBase dataObject)
        {
            this.dataObject = dataObject;
        }

        public BOBase DataObject
        {
            get { return dataObject; }
        }

        public bool ReadOnly
        {
            get { return readOnly; }
            set { readOnly = value; }
        }

        public bool Cancel
        {
            get { return cancel; }
            set { cancel = value; }
        }

        public string ErrorMessage
        {
            get { return errorMessage; }
            set { errorMessage = value; }
        }
    }
}
