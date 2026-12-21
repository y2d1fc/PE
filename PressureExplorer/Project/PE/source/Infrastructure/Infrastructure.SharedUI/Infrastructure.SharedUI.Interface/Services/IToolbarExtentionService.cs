using System;
using Infragistics.Win.UltraWinToolbars;
using Microsoft.Practices.CompositeUI;
using Microsoft.Practices.CompositeUI.Commands;
using RWeb.Infrastructure.Interface;

namespace RWeb.Infrastructure.SharedUI.Interface.Services
{
    public interface IToolbarExtentionService
    {        
        void Add(String commandName, ToolBase tool);
        ToolBase Get(String commandName);
        WorkItem RootWorkItem { get; set;}
        Mode State { get; set; }
        CommandStatus Print { get; set; }
    }
}
