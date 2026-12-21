using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb6.UI.Windows.Templates
{
    public class VirtualFileSystemEventArgument : EventArgs
    {

        private string newPath;
        private VirtualFileSystemChangedType changedType;
        private string oldPath;

        public VirtualFileSystemEventArgument(VirtualFileSystemChangedType changedType) : base()
        {
            this.changedType = changedType;
        }

        public VirtualFileSystemChangedType ChangedType
        {
            get { return changedType; }
            set { changedType = value; }
        }

        public string OldPath
        {
            get { return oldPath; }
            set { oldPath = value; }
        }

        public string NewPath
        {
            get { return newPath; }
            set { newPath = value; }
        }

    }

    public enum VirtualFileSystemChangedType
    {
        Created,
        Deleted,
        Renamed,
        Moved,
        AttributeChanged
    }

    public delegate void VirtualFileSystemChangedEventHandler(object sender, VirtualFileSystemEventArgument e);

}
