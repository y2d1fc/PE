using System.Collections;
using RWeb6.FW.Units;
using RWeb6.FW.Persistence;

namespace RWeb6.BO.FormationPressure.GraphView
{
	/// <summary>
	/// Gradient.
	/// </summary>
	public class Gradient : BOBaseGuid
    {
        #region Events and delegate

        public delegate void GradientPointChangedEventHandler(object sender, GradientPointChangedEventArgs e);
        public event GradientPointChangedEventHandler GradientPointAdded;
        public event GradientPointChangedEventHandler GradientPointRemoved;

        #endregion

        #region Fields

        private View view;
		private QtyTVDepth depthStart;
		private QtyPressure pressureStart;
		private QtyTVDepth depthEnd;
		private QtyPressure pressureEnd;
        private QtyPressureGradient gradient;
		private bool isRegression;
		private float rSquare;
		private QtyTVDepth ySection;
		private double slope;
		private int color;
		private string caption;
		private string fontName;
		private bool fontBold;
		private int fontColor;
		private bool fontItalic;
		private float fontSize;
		private bool fontStrikethru;
		private bool fontUnderline;
		private byte lineStyle;
		private bool showEquation;
		private bool showInLegend;
		private bool showRSquared;
		private string trendLabel;
		private byte lineSize;
		private bool? visible;
		private QtyPressure captionOffsetX;
		private QtyTVDepth captionOffsetY;
		private bool captionHasBorder;
		private int captionBackColor;
		private int captionBorderColor;
		private int taglineColor;
		private byte taglineStyle;
		private bool captionTransparent;
		private bool showGradient;
		private bool showLabel;
		private byte regressionType;
		private bool keepWithData; 
		private IList gradientPoints;

        //YFC 20140310
        private string options;

		#endregion

		#region Constructor

		internal Gradient()
		{
            // don't clone the parent object!!
            doNotCloneFields = new string[] { "view" };

            gradientPoints = new ArrayList();
			depthStart = new QtyTVDepth();
			depthEnd = new QtyTVDepth();
			pressureStart = new QtyPressure();
			pressureEnd = new QtyPressure();
            gradient = new QtyPressureGradient();
            ySection = new QtyTVDepth();
            captionOffsetX = new QtyPressure();
            captionOffsetY = new QtyTVDepth();
            lineSize = 1;
            captionBackColor = 0xFFFFFF;
            fontName = View.DefaultFontName;
            fontSize = 8;
            color = 0x000000;
            showGradient = true;
            captionHasBorder = true;
            visible = true;

            //YFC 20140310
            options  = null;
		}

		#endregion
		
		#region Properties

        public View View
        {
            get { return view; }
            set
            {
                if (view != value)
                {
                    view = value;
                }
            }
        }

		public QtyTVDepth DepthStart
		{
			get { return depthStart; }
			set 
            { 
                depthStart = value;
                LogPropertyChanged("DepthStart", value);
            }
		}

		public QtyPressure PressureStart
		{
			get { return pressureStart; }
			set 
            { 
                pressureStart = value;
                LogPropertyChanged("PressureStart", value);
            }
		}

		public QtyTVDepth DepthEnd
		{
			get { return depthEnd; }
			set 
            { 
                depthEnd = value;
                LogPropertyChanged("DepthEnd", value);
            }
		}
		
		public QtyPressure PressureEnd
		{
			get { return pressureEnd; }
			set 
            { 
                pressureEnd = value;
                LogPropertyChanged("PressureEnd", value);
            }
		}

        public QtyPressureGradient GradientValue
		{
			get { return gradient; }
			set { gradient = value; }
		}

		public bool IsRegression
		{
			get { return isRegression; }
			set { isRegression = value; }
		}

		public float RSquare
		{
			get { return rSquare; }
			set { rSquare = value; }
		}

		public QtyTVDepth YSection
		{
			get { return ySection; }
			set { ySection = value; }
		}

		public double Slope
		{
			get { return slope; }
			set { slope = value; }
		}

		public int Color
		{
			get { return color; }
			set { color = value; }
		}

		public string Caption
		{
			get { return caption; }
			set 
            { 
                caption = StringTruncate(value, 50); 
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

		public byte LineStyle
		{
			get { return lineStyle; }
			set { lineStyle = value; }
		}

		public bool ShowEquation
		{
			get { return showEquation; }
			set { showEquation = value; }
		}

		public bool ShowInLegend
		{
			get { return showInLegend; }
			set { showInLegend = value; }
		}

		public bool ShowRSquared
		{
			get { return showRSquared; }
			set { showRSquared = value; }
		}

		public string TrendLabel
		{
			get { return trendLabel; }
			set 
            { 
                trendLabel = StringTruncate(value, 50); 
            }
		}

		public byte LineSize
		{
			get { return lineSize; }
			set { lineSize = value; }
		}

    //[Property(Access="field.camelcase-underscore")]
		public bool Visible
		{
			get 
      {
        if (visible.HasValue)
        {
          return visible.Value;
        }
        return true;
      }
			set { visible = value; }
		}

		public QtyPressure CaptionOffsetX
		{
			get { return captionOffsetX; }
			set 
            { 
                captionOffsetX = value;
            }
		}

        public QtyTVDepth CaptionOffsetY
        {
            get { return captionOffsetY; }
            set
            {
                captionOffsetY = value;
            }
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

		public bool ShowGradient
		{
			get { return showGradient; }
			set { showGradient = value; }
		}

		public bool ShowLabel
		{
			get { return showLabel; }
			set { showLabel = value; }
		}

		public byte RegressionType
		{
			get { return regressionType; }
			set { regressionType = value; }
		}

		public bool KeepWithData
		{
			get { return keepWithData; }
			set { keepWithData = value; }
		}

		public IList GradientPoints
		{
			get { return gradientPoints; }
			set { gradientPoints = value; }
		}

        //=======================================
        //YFC 20140310
        //Add property reference
        //=======================================
        public string Options
        {
            get { return options; }
            set { options = value; }
        }
        //=======================================
		#endregion

        #region Add/Remove points

        /// <summary>
        /// Add a point to this gradient.
        /// </summary>
        /// <returns></returns>
        public GradientPoint AddGradientPoint()
		{
			GradientPoint gp = new GradientPoint();
            
            // TODO: refactor this
            UnitSetter us = new UnitSetter(view.UnitSystem);
            us.SetUnits(gp);
			gp.Gradient = this;
			gradientPoints.Add(gp);
            OnGradientPointAdded(gp);
			return gp;
        }

        public void RemoveGradientPoint(GradientPoint gp)
        {
            gradientPoints.Remove(gp);
            OnGradientPointRemoved(gp);
        }

        #endregion       

        #region Event broadcaster

        protected void OnGradientPointAdded(GradientPoint gp)
        {
            if (GradientPointAdded != null)
            {
                GradientPointAdded(this, new GradientPointChangedEventArgs(gp));
            }
        }

        protected void OnGradientPointRemoved(GradientPoint gp)
        {
            if (GradientPointRemoved != null)
            {
                GradientPointRemoved(this, new GradientPointChangedEventArgs(gp));
            }
        }

        #endregion

        #region IColoneable override

        public override object Clone()
        {
            Gradient cloneGrad = (Gradient) base.Clone();

            foreach (GradientPoint gp in cloneGrad.GradientPoints)
            {
                gp.Gradient = cloneGrad;
            }

            return cloneGrad;
        }

	    #endregion
    }
}
