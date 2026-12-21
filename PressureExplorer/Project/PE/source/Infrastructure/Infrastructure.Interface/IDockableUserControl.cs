namespace RWeb.Infrastructure.Interface
{
    public interface IDockableUserControl
    {
        string Title
        {
            get;
            set;
        }

        Mode ToolbarState
        {
            get;
            set;
        }

        UnitSystem UnitSystem
        {
            get;
            set;
        }

    }
}