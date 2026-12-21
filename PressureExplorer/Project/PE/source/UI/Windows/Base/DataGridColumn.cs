using System;

namespace RWeb6.UI.Windows.Base
{
	/// <summary>
	/// Summary description for DataGridColumn.
	/// </summary>
	public class DataGridColumn
	{
		private string key;
		private string caption;
		private Type type;
		private bool isID;
		private bool visible;

		public DataGridColumn(string key, string caption, Type type)
		{
			this.key = key;
			this.caption = caption;
			this.type = type;
			
			isID = false;
			visible = true;
		}
		
		public DataGridColumn(string key, string caption, Type type, bool isID, bool visible)
		{
			this.key = key;
			this.caption = caption;
			this.type = type;			
			this.isID = isID;
			this.visible = visible;
		}

		public string Key
		{
			get { return key; }
			set { key = value; }
		}
		public string Caption
		{
			get { return caption; }
			set { caption = value; }
		}
		public Type Type
		{
			get { return type; }
			set { type = value; }
		}
		public bool IsID
		{
			get { return isID; }
			set { isID = value; }
		}
		public bool Visible
		{
			get { return visible; }
			set { visible = value; }
		}
	}
}

