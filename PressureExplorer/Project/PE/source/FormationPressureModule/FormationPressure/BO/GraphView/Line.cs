using RWeb6.FW.Units;
using RWeb6.FW.Persistence;

namespace RWeb6.BO.FormationPressure.GraphView
{
	/// <summary>
	/// Represents a Line.
	/// </summary>
	public class Line : BOBaseGuid
	{
		#region Private Member

		private View view;
		private QtyTVDepth depthStart;
		private QtyPressure pressureStart;
		private QtyTVDepth depthEnd;
		private QtyPressure pressureEnd;
		private int color;
		private string label;
		private string fontName;
		private bool fontBold;
		private int fontColor;
		private bool fontItalic;
		private float fontSize = 8.5f;
		private bool fontStrikethru;
		private bool fontUnderline;
		private short lineStyle;
		private short lineSize;
		private bool visible = true;
		private QtyPressure captionOffsetX;
		private QtyTVDepth captionOffsetY;
		private bool captionHasBorder = true;
        private int captionBackColor = 16777215; //white
		private int captionBorderColor;
		private int taglineColor;
		private byte taglineStyle;
		private bool captionTransparent;
		private bool showLabel = true;
		private byte lineType;
		private byte alignHoriz = 2;
		private byte alignVert;
		
		#endregion 

		#region Constructor

		internal Line()
		{
            // do not clone the parent
            doNotCloneFields = new string[] { "view" };

			depthStart = new QtyTVDepth();
			pressureStart = new QtyPressure();
			depthEnd = new QtyTVDepth();
			pressureEnd = new QtyPressure();
            captionOffsetX = new QtyPressure();
            captionOffsetY = new QtyTVDepth();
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
			set { depthStart = value; }
		}

		public QtyPressure PressureStart
		{
			get { return pressureStart; }
			set { pressureStart = value; }
		}

		public QtyTVDepth DepthEnd
		{
			get { return depthEnd; }
			set { depthEnd = value; }
		}
		
		public QtyPressure PressureEnd
		{
			get { return pressureEnd; }
			set { pressureEnd = value; }
		}
		
		public int Color
		{
			get { return color; }
			set { color = value; }
		}
		
		public string Label
		{
			get { return label; }
			set 
            { 
                label = StringTruncate(value, 50); 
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
		
		public float FontSize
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
		
		public short LineStyle
		{
			get { return lineStyle; }
			set { lineStyle = value; }
		}
		
		public short LineSize
		{
			get { return lineSize; }
			set { lineSize = value; }
		}
	
		public bool Visible
		{
			get { return visible; }
			set { visible = value; }
		}
	
		public QtyPressure CaptionOffsetX
		{
			get { return captionOffsetX; }
			set { captionOffsetX = value; }
		}
		
		public QtyTVDepth CaptionOffsetY
		{
			get { return captionOffsetY; }
			set { captionOffsetY = value; }
		}
		
		public bool CaptionHasBorder
		{
			get { return captionHasBorder; }
			set { captionHasBorder = value; }
		}
		
		public int CaptionBackColor
		{
			get { return captionBackColor; }
			set { captionBackColor = value; }
		}
		
		public int CaptionBorderColor
		{
			get { return captionBorderColor; }
			set { captionBorderColor = value; }
		}
		
		public int TaglineColor
		{
			get { return taglineColor; }
			set { taglineColor = value; }
		}
	
		public byte TaglineStyle
		{
			get { return taglineStyle; }
			set { taglineStyle = value; }
		}
	
		public bool CaptionTransparent
		{
			get { return captionTransparent; }
			set { captionTransparent = value; }
		}

		public bool ShowLabel
		{
			get { return showLabel; }
			set { showLabel = value; }
		}
		
		public byte LineType
		{
			get { return lineType; }
			set { lineType = value; }
		}
	
		public byte AlignHoriz
		{
			get { return alignHoriz; }
			set { alignHoriz = value; }
		}

		public byte AlignVert
		{
			get { return alignVert; }
			set { alignVert = value; }
		}

		#endregion	
	}
}
