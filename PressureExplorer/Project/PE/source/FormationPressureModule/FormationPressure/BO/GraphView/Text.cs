using RWeb6.FW.Units;
using RWeb6.FW.Persistence;

namespace RWeb6.BO.FormationPressure.GraphView
{
	/// <summary>
	/// Represents a Text object in the FormationPressure graph.
	/// </summary>
	public class Text : BOBaseGuid
    {
        #region Private members

        private View view;
		private QtyTVDepth depthStart;
		private QtyPressure pressureStart;
		private string caption;
		private string fontName;
		private bool fontBold;
		private int fontColor;
		private bool fontItalic;
		private double fontSize;
		private bool fontStrikethru;
		private bool fontUnderline;
		private bool visible;
		private bool hasBorder;
		private int backColor;
		private int borderColor;
		private bool transparent;

		#endregion

		#region Constructor

		internal Text()
		{
            //don't clone the parent
            doNotCloneFields = new string[] { "view" };

			depthStart = new QtyTVDepth();
			pressureStart = new QtyPressure();
            fontName = View.DefaultFontName;
            fontSize = 8;
            caption = "Text";
            hasBorder = true;
            visible = true;
            borderColor = 0x000000;
            backColor = 0xFFFFFF;
		}

		#endregion
		
		#region Accessors

		public View View
		{
			get { return view; }
			set { view = value; }
		}

		public QtyTVDepth DepthStart
		{
			get { return depthStart; }
			set 
            { 
                depthStart = value; 
            }
		}

		public QtyPressure PressureStart
		{
			get { return pressureStart; }
			set { pressureStart = value; }
		}

		public string Caption
		{
			get { return caption; }
			set 
            { 
                caption = StringTruncate(value, 100); 
            }
		}

		public string FontName
		{
			get { return fontName; }
			set { fontName = value; }
		}

		public bool FontBold
		{
			get { return fontBold; }
			set { fontBold = value; }
		}

		public int FontColor
		{
			get { return fontColor; }
			set { fontColor = value; }
		}

		public bool FontItalic
		{
			get { return fontItalic; }
			set { fontItalic = value; }
		}

		public double FontSize
		{
			get { return fontSize; }
			set { fontSize = value; }
		}

		public bool FontStrikethru
		{
			get { return fontStrikethru; }
			set { fontStrikethru = value; }
		}

		public bool FontUnderline
		{
			get { return fontUnderline; }
			set { fontUnderline = value; }
		}

		public bool Visible
		{
			get { return visible; }
			set { visible = value; }
		}

		public bool HasBorder
		{
			get { return hasBorder; }
			set { hasBorder = value; }
		}

		public int BackColor
		{
			get { return backColor; }
			set { backColor = value; }
		}

		public int BorderColor
		{
			get { return borderColor; }
			set { borderColor = value; }
		}

		public bool Transparent
		{
			get { return transparent; }
			set { transparent = value; }
		}

		#endregion
    }
}
