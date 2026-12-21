using RWeb6.FW.Persistence;

namespace RWeb6.BO.FormationPressure.GraphView
{
	/// <summary>
	/// Fonts.
	/// </summary>
	public class Font : BOBaseGuid
	{
		#region Fields

		private View view;
		private string fontName;
		private float fontSize;
		private int fontColor;
		private bool isBold;
		private bool isItalic;
		private bool isUnderline;
		private bool isStrikethru;

		#endregion

		#region Constructor

		internal Font()
		{
            // don't clone the view, assign the same reference to field view
            doNotCloneFields = new string[] { "view" };

			fontName = "Arial";
			fontSize = 8;
		}

		#endregion
		
		#region Properties

		public View View
		{
			get { return view; }
			set { view = value; }
		}

		public string FontName
		{
			get { return fontName; }
			set { fontName = value; }
		}

		public float FontSize
		{
			get { return fontSize; }
			set { fontSize = value; }
		}

		public int FontColor
		{
			get { return fontColor; }
			set { fontColor = value; }
		}

		public bool FontBold
		{
			get { return isBold; }
			set { isBold = value; }
		}

		public bool FontItalic
		{
			get { return isItalic; }
			set { isItalic = value; }
		}

		public bool FontUnderline
		{
			get { return isUnderline; }
			set { isUnderline = value; }
		}

		public bool FontStrikethru
		{
			get { return isStrikethru; }
			set { isStrikethru = value; }
		}

		#endregion

    }
}
