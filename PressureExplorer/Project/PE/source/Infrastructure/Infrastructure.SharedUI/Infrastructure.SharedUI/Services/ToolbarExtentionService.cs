using System;
using System.Collections.Generic;
using Microsoft.Practices.CompositeUI;
using RWeb.Infrastructure.Interface;
using RWeb.Infrastructure.SharedUI.Interface.Services;
using Infragistics.Win.UltraWinToolbars;
using RWeb.Infrastructure.Interface.Constants;
using Microsoft.Practices.CompositeUI.Commands;
using Microsoft.Practices.CompositeUI.EventBroker;
using RWeb.Infrastructure.SharedUI.Interface;

using RWeb.Infrastructure.Security.RWeb6Security;   //ARS-20120604 ex ARS-20120430

namespace RWeb.Infrastructure.SharedUI.Services
{
    [Service(typeof(IToolbarExtentionService))]
    public class ToolbarExtentionService : IToolbarExtentionService
    {
        #region Event Publication

        /// <summary>
        /// Publish an event when Unit System changed.
        /// </summary>
        [EventPublication(Interface.Constants.EventTopicNames.StateChanged, PublicationScope.Global)]
        public event EventHandler<StateArgs> StateChanged;

        #endregion

        #region Fields

        private IDictionary<String, ToolBase> toolItems = new Dictionary<String, ToolBase>();
        private WorkItem rootWorkItem = null;
        private Mode state = Mode.Empty;

        #endregion       

        #region Methods

        public void Add(String commandName, ToolBase tool)
        {
            toolItems.Add(commandName, tool);
        }

        public ToolBase Get(String commandName)
        {
            return toolItems[commandName];
        }

        public WorkItem RootWorkItem
        { 
            get { return rootWorkItem; }
            set { rootWorkItem = value; }
        }

        #endregion     
        
        #region Properties

         public Mode State
         {
             get { return state; }
             set
             {
                state = value;
                if (state == Mode.Display)
                {
                    rootWorkItem.Commands[CommandNames.NEW].Status = CommandStatus.Enabled;
                    rootWorkItem.Commands[CommandNames.EDIT].Status = CommandStatus.Enabled;
                    rootWorkItem.Commands[CommandNames.SAVE].Status = CommandStatus.Disabled;
                    rootWorkItem.Commands[CommandNames.CANCEL].Status = CommandStatus.Disabled;
                    rootWorkItem.Commands[CommandNames.DELETE].Status = CommandStatus.Enabled;      
                }
                else if (state == Mode.Edit)
                {
                    rootWorkItem.Commands[CommandNames.NEW].Status = CommandStatus.Disabled;
                    rootWorkItem.Commands[CommandNames.EDIT].Status = CommandStatus.Disabled;
                    rootWorkItem.Commands[CommandNames.SAVE].Status = CommandStatus.Enabled;
                    rootWorkItem.Commands[CommandNames.CANCEL].Status = CommandStatus.Enabled;
                    rootWorkItem.Commands[CommandNames.DELETE].Status = CommandStatus.Disabled;         
                }
                else if (state == Mode.Empty)
                {
                    rootWorkItem.Commands[CommandNames.NEW].Status = CommandStatus.Enabled;
                    rootWorkItem.Commands[CommandNames.EDIT].Status = CommandStatus.Disabled;
                    rootWorkItem.Commands[CommandNames.SAVE].Status = CommandStatus.Disabled;
                    rootWorkItem.Commands[CommandNames.CANCEL].Status = CommandStatus.Disabled;
                    rootWorkItem.Commands[CommandNames.DELETE].Status = CommandStatus.Disabled;
                }
                else
                {
                    throw new Exception("Unhandled Mode: " + state.ToString());
                }
                rootWorkItem.Commands[RWeb.Infrastructure.SharedUI.Interface.Constants.CommandNames.Print].Status = CommandStatus.Disabled;

                 //Raise event when the state changed
                if (StateChanged != null)
                {
                    StateChanged(null, new StateArgs(state));
                }
             }
        }

        public CommandStatus Print
        {
            get 
            {
                return rootWorkItem.Commands[RWeb.Infrastructure.SharedUI.Interface.Constants.CommandNames.Print].Status;
            }
            set 
            {
                rootWorkItem.Commands[RWeb.Infrastructure.SharedUI.Interface.Constants.CommandNames.Print].Status = value;
            }
        }

        #endregion
    }
}
