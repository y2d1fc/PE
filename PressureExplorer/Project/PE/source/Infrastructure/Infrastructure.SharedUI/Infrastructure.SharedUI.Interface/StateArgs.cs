using System;
using RWeb.Infrastructure.Interface;

namespace RWeb.Infrastructure.SharedUI.Interface
{
    public class StateArgs : EventArgs
    {
        private Mode state = Mode.Display;

        public StateArgs(Mode state)
        {
            this.state = state;
        }

        public Mode State
        {
            get { return state; }
        }
    }
}
