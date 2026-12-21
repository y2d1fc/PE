using System;
using System.Windows.Forms;
using Microsoft.Practices.CompositeUI;
using RWeb.Infrastructure.Interface;
using RWeb.Infrastructure.Unit.Interface;

namespace RWeb.Infrastructure.Layout
{
  public class DockableUserControl : UserControl, IDockableUserControl
  {
    #region Fields
    private string title = "Put title here";
    private Mode toolbarState = Mode.Empty;
    private UnitSystem unitSystem;
    private IUnitService unitService;

    #endregion

    #region Properties

      [ServiceDependency]
      public IUnitService UnitService
      {
          set { unitService = value; }
      }

    public virtual string Title
    {
      get { return title; }
      set { title = value; }
    }

    public Mode ToolbarState
    {
      get { return toolbarState; }
      set { toolbarState = value; }
    }

    public virtual UnitSystem UnitSystem
    {
      get
      {
          if (unitSystem == null || String.IsNullOrEmpty(unitSystem.Name))
          {
              unitSystem = UnitSystem.METRIC;
              unitService.UnitSystem = unitSystem;
          }
        return unitSystem;
      }
      set
      {
        unitSystem = value;
      }
    }

    #endregion

    #region Constructors
    protected DockableUserControl()
    {
      InitializeComponent();
      this.AutoScroll = true;
    }
    #endregion

    private void InitializeComponent()
    {
      this.SuspendLayout();
      // 
      // DockableUserControl
      // 
      this.AutoScroll = true;
      this.AutoSize = true;
      this.Name = "DockableUserControl";
      this.ResumeLayout(false);

    }
  }
}
