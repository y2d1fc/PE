using System;

namespace RWeb6.UI.Windows.WellData
{
	/// <summary>
	/// Summary description for ProjectTreeEventArgs.
	/// </summary>
	public class ProjectTreeEventArgs : EventArgs
	{
		private object selectedObject;

		public ProjectTreeEventArgs(object selectedObject)
		{			
			this.selectedObject = selectedObject;
		}
		
		public object SelectedObject
		{
			get { return selectedObject; }
		}		
	}
}
