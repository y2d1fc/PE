using System;
using System.Collections.Generic;
using System.Text;
using RWeb6.FW.Persistence;
using System.ComponentModel;

namespace RWeb.Infrastructure.Security.Authentication.Interface
{
    public class DatabaseNotSetEventArgs : EventArgs
    {
        private bool handled = false;

        public DatabaseNotSetEventArgs() { }
        public DatabaseNotSetEventArgs(bool handled)
        {
            this.handled = handled;
        }

        public bool Handled
        {
            get { return handled; }
            set { handled = value; }
        }
    }
}
