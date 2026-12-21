using System;
using System.ComponentModel;
using Steema.TeeChart.Tools;
using Steema.TeeChart.Drawing;
using System.Windows.Forms;
using System.Drawing;
using Infragistics.Win.UltraWinToolbars;
using log4net;
using System.Drawing.Design;


namespace RWeb6.UI.Windows.Chart
{
    /// <summary>
    /// Represents an annotation for chart.
    /// </summary>
    public class ChartText : Annotation, ICustomTypeDescriptor, INotifyPropertyChanged, IBindableComponent, IXYChartComponent
    {
        #region Logging

        private static readonly ILog logger = LogManager.GetLogger(typeof(ChartText));

        #endregion

        #region Enumeration

        /// <summary>
        ///  The anchor styles of ChartText control
        /// </summary>
        public enum AnchorStyles
        {
            None,
            Left,
            Top,
            Right,
            Bottom,
            TopLeft,
            BottomLeft,
            TopRight,
            BottomRight,
            UserDefinedPosition,
        }



        #endregion

        #region Constants

        //TODO: logically, move this initialText to BO text class
        private const string InitialText = "Text";

        #endregion

        #region Variables

        private bool visible = true;
        private PointDouble position = PointDouble.Empty;
        private readonly XYChart chart;
        private string text = string.Empty;
        private string shortText = string.Empty;
        private ChartTitle title;
        private bool needToResetPosition;

        private AnchorStyles anchor = AnchorStyles.None;
        private PointDouble anchorPoint = PointDouble.Empty;
        private int? xDistanceToAnchorPoint;
        private int? yDistanceToAnchorPoint;

        private readonly ControlBindingsCollection databindings;
        private BindingContext bindingContext;

        #endregion

        #region Constructors

        internal protected ChartText(XYChart c)
            : base(c.Chart.Chart)
        {
            // Initialize this instance
            chart = c;

            title = new ChartTitle(Shape);
            databindings = new ControlBindingsCollection(this);

            // Default
            Shape.Shadow.Visible = false;
            base.Text = InitialText;

            registerEventHandler();
        }

        internal protected ChartText(XYChart c, AnchorStyles anchor)
            : this(c)
        {
            Anchor = anchor;
        }

        #endregion

        #region New accessors with additional behavior


        /// <summary>
        ///  for setting its Anchor only, call moveAnchor() to move the ChartText according to AnchorPoint
        /// </summary>
        [Browsable(true), Category("Location"), DefaultValue(AnchorStyles.None)]
        [Bindable(true, BindingDirection.TwoWay)]
        public virtual AnchorStyles Anchor
        {
            get { return anchor; }
            set { OnAnchorChange(value); }

        }

        protected virtual void OnAnchorChange(AnchorStyles anchor)
        {
            this.anchor = anchor;
            OnPropertyChanged("Anchor");
        }

        /// <summary>
        /// This property is only valid when the Anchor property is set to UserDefinedPosition
        /// </summary>
        [Browsable(true), Category("Location")]
        [Bindable(true, BindingDirection.TwoWay)]
        public virtual PointDouble AnchorPoint
        {
            get
            {
                return Anchor == AnchorStyles.UserDefinedPosition ? anchorPoint : PointDouble.Empty;
            }
            set
            {
                anchorPoint = value;
                OnPropertyChanged("AnchorPoint");
            }
        }


        [Browsable(true), Category("Location")]
        [Bindable(true, BindingDirection.TwoWay)]
        public virtual new double Left
        {
            get
            {
                return position.X;
            }
            set
            {
                setLeftPos(value);
                OnPropertyChanged("Left");
            }
        }

        private void setLeftPos(double value)
        {
            base.Left = chart.XAxis.CalcXPosValue(value);
            Shape.Left = chart.XAxis.CalcXPosValue(value);
            position.X = value;

            logger.Debug("Property Left was changed to " + value);
            //Logger.Instance().Log("Property Left was changed to " + value.ToString(), Logger.LogType.LogDebug, GetType());
        }

        [Browsable(true), Category("Location")]
        [Bindable(true, BindingDirection.TwoWay)]
        public virtual new double Top
        {
            get
            {
                return position.Y;
            }
            set
            {
                setTopPos(value);
                OnPropertyChanged("Top");
            }
        }

        private void setTopPos(double value)
        {
            base.Top = chart.YAxis.CalcYPosValue(value);
            Shape.Top = chart.YAxis.CalcYPosValue(value);
            position.Y = value;

            logger.Debug("Property Top was changed to " + value);
            //Logger.Instance().Log("Property Top was changed to " + value.ToString(), Logger.LogType.LogDebug, GetType());
        }

        [Browsable(true), Category("Appearance")]
        [Bindable(true, BindingDirection.TwoWay)]
        [Editor("System.ComponentModel.Design.MultilineStringEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
        [Localizable(true)]
        public new string Text
        {
            get { return text; }
            set
            {
                SetText(value);
                OnPropertyChanged("Text");
            }
        }
        /// <summary>
        /// Wrapping the Text with \r\n
        /// </summary>
        public string ShortText
        {
            get { return textSplitter(text); }
        }
        private void SetText(string value)
        {
            text = value;
            if (visible)
            {
                base.Text = text;
            }
        }

        public new XYChart Chart
        {
            get { return chart; }
        }


        #endregion

        #region Accessors

        [Browsable(true)]
        [Bindable(true, BindingDirection.TwoWay)]
        public bool Visible
        {
            get { return visible; }
            set
            {
                if (visible != value)
                {
                    visible = value;
                    changeVisibility();
                    OnPropertyChanged("Visible");
                }
            }
        }

        #endregion

        #region R-Web 5.X friendly accessors

        [Browsable(true), Category("Appearance")]
        [Bindable(true, BindingDirection.TwoWay)]
        public virtual ChartTitle Title
        {
            get { return title; }
            set { title = value; }
        }

        [Browsable(true), Category("Appearance")]
        [Bindable(true, BindingDirection.TwoWay)]
        public virtual Color BorderColor
        {
            get { return Shape.Pen.Color; }
            set
            {
                Shape.Pen.Color = value;
                Shape.Pen.Invalidate();
                OnPropertyChanged("BorderColor");
            }
        }

        [Browsable(true), Category("Appearance")]
        [Bindable(true, BindingDirection.TwoWay)]
        public virtual bool BorderVisible
        {
            get { return Shape.Pen.Visible; }
            set
            {
                Shape.Pen.Visible = value;
                OnPropertyChanged("BorderVisible");
            }
        }

        [Browsable(true), Category("Appearance"), Description("The background color of the text.")]
        [Bindable(true, BindingDirection.TwoWay)]
        public virtual Color BackColor
        {
            get { return Shape.Brush.Color; }
            set
            {
                Shape.Brush.Color = value;
                OnPropertyChanged("BackColor");
            }
        }

        [Browsable(true), Category("Appearance"), Description("If true, background will be transparent.")]
        [Bindable(true, BindingDirection.TwoWay)]
        public virtual bool BackgroundTransparent
        {
            get { return (Shape.Brush.Transparency == 100); }
            set
            {
                Shape.Brush.Transparency = value ? 100 : 0;
                OnPropertyChanged("BackgroundTransparent");
            }
        }

        [Browsable(true), Category("Appearance"), Description("The font used to display text.")]
        [Bindable(true, BindingDirection.TwoWay)]
        public ChartFont Font
        {
            get { return Shape.Font; }
        }

        #endregion

        #region Public methods


        //public virtual void Redraw()
        //{
        //    setLeftPos(position.X);
        //    setTopPos(position.Y);
        //    base.Shape.Invalidate();
        //}

        public virtual void moveAnchorPoint(PointDouble destination)
        {
            if (Anchor != AnchorStyles.UserDefinedPosition)  // only care about user Anchor style
                return;

            // move the ChartText
            if (xDistanceToAnchorPoint.HasValue)
                setLeftScreenPosition(xDistanceToAnchorPoint.Value + Chart.XAxis.CalcXPosValue(destination.X));
            if (yDistanceToAnchorPoint.HasValue)
                setTopScreenPosition(yDistanceToAnchorPoint.Value + Chart.YAxis.CalcYPosValue(destination.Y));

            AnchorPoint = destination;
        }

        public override string ToString() 
        {
            return textSplitter(text);
        }
        #endregion

        #region ISelectable Members

        private bool selected;

        public virtual bool Selected
        {
            get { return selected; }
            set
            {
                if (selected != value)
                {
                    selected = value;
                    Invalidate();
                }
            }
        }

        internal protected virtual void Delete()
        {
            unregisterEventHandler();
            chart.ChartTexts.Remove(this);
            Dispose();
        }

        public void Cut()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public void Copy()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public virtual bool HasPropertiesDialog
        {
            get { return true; }
        }

        public virtual DialogResult ShowPropertiesDialog()
        {
            return ChartTextDialog.ShowDialog(this);
        }

        public virtual bool HasDeleteMethod
        {
            get { return true; }
        }

        public virtual string DisplayName
        {
            get { return "Annotation"; }
        }

        #endregion

        #region ICustomTypeDescriptor Members

        public AttributeCollection GetAttributes()
        {
            return TypeDescriptor.GetAttributes(this, true);
        }

        public string GetClassName()
        {
            return TypeDescriptor.GetClassName(this, true);
        }

        public string GetComponentName()
        {
            return TypeDescriptor.GetComponentName(this, true);
        }

        public TypeConverter GetConverter()
        {
            return TypeDescriptor.GetConverter(this, true);
        }

        public EventDescriptor GetDefaultEvent()
        {
            return TypeDescriptor.GetDefaultEvent(this, true);
        }

        public PropertyDescriptor GetDefaultProperty()
        {
            return TypeDescriptor.GetDefaultProperty(this, true);
        }

        public object GetEditor(Type editorBaseType)
        {
            return TypeDescriptor.GetEditor(this, editorBaseType, true);
        }

        public EventDescriptorCollection GetEvents(Attribute[] attributes)
        {
            return TypeDescriptor.GetEvents(this, attributes, true);
        }

        public EventDescriptorCollection GetEvents()
        {
            return TypeDescriptor.GetEvents(this, true);
        }

        public PropertyDescriptorCollection GetProperties(Attribute[] attributes)
        {

            return GetProperties();
        }

        public virtual PropertyDescriptorCollection GetProperties()
        {
            if (DesignMode)
            {
                return TypeDescriptor.GetProperties(this);
            }
            PropertyDescriptorCollection pdc = new PropertyDescriptorCollection(null);
            Type t = GetType();
            Type chartTitleType = Title.GetType();
            Attribute[] attrsText  = new Attribute[] { new EditorAttribute("System.ComponentModel.Design.MultilineStringEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor)), new LocalizableAttribute(true) };
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Text"), "Text", "Appearance",attrsText));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("BackColor"), "Background Colour", "Appearance"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("BackgroundTransparent"), "Background Transparent", "Appearance", new BooleanTypeConverter()));   //ARS-Task18
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("BorderColor"), "Border Colour", "Appearance"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("BorderVisible"), "Border Visible", "Appearance", new BooleanTypeConverter()));   //ARS-Task18
            pdc.Add(new ChartObjectPropertyDescriptor(Title, chartTitleType.GetProperty("Font"), "Font", "Appearance"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Left", typeof(double)), "Left Position", "Location"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Top", typeof(double)), "Top Position", "Location"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Visible"), "Visible", "Behavior", new BooleanTypeConverter()));  //ARS-Task18
            pdc.Add(new ChartObjectPropertyDescriptor(Shape, Shape.GetType().GetProperty("Top"), "Shape Top", "Loc"));
            return pdc;
        }

        public object GetPropertyOwner(PropertyDescriptor pd)
        {
            return this;
        }

        #endregion

        #region Utility

        private void registerEventHandler()
        {
            chart.Chart.AfterDraw += Chart_AfterDraw;
            PropertyChanged += ChartText_PropertyChanged;
            Chart.ScaleRatioChanged += Chart_ScaleRatioChanged;
            title.PropertyChanged += title_PropertyChanged;
            chart.Disposed += chart_Disposed;
        }

        private void unregisterEventHandler()
        {
            if (chart != null)
            {
                Chart.ScaleRatioChanged -= Chart_ScaleRatioChanged;
                chart.Chart.AfterDraw -= Chart_AfterDraw;
            }

            PropertyChanged -= ChartText_PropertyChanged;
            title.PropertyChanged -= title_PropertyChanged;
        }

        private void changeVisibility()
        {
            Callout.Visible = visible;
            Callout.Arrow.Visible = visible;
            Shape.Pen.Transparency = visible ? 0 : 100;
            Shape.Font.Brush.Transparency = visible ? 0 : 100;
            Shape.Transparency = visible ? 0 : 100;
            Shape.Visible = visible;
            Shape.Text = visible ? text : string.Empty;

        }

        /// <summary>
        /// Draw selection band around selected text.
        /// </summary>
        /// <param name="g"></param>
        private void drawSelectionBand(Graphics3D g)
        {
            Rectangle r = new Rectangle(Shape.Left - 2, Shape.Top - 2, Shape.Width + 4, Shape.Height + 4);
            g.Brush.Transparency = 100;
            g.Pen.Color = Color.Black;
            g.Pen.Style = System.Drawing.Drawing2D.DashStyle.Dot;
            g.Rectangle(r);
        }

        private void setLeftScreenPosition(int x)
        {
            base.Left = x;

            //do not need to raise Left property changed event
            //this event will reset the yDistanceToAnchorPoint and xDistanceToAnchorPoint values
            position.X = Chart.XAxis.CalcPosPoint(x);
        }

        private void setTopScreenPosition(int y)
        {
            base.Top = y;

            //do not need to raise Left property changed event
            //this event will reset the yDistanceToAnchorPoint and xDistanceToAnchorPoint values
            position.Y = Chart.YAxis.CalcPosPoint(y);
        }

        /// <summary>
        ///  make ChartText return to its appropriate location
        /// </summary>
        protected virtual void returnToPosition()
        {
            if (Anchor == AnchorStyles.UserDefinedPosition)
            {
                // has Chart axis updated it's scale ratio at this point ??????
                setLeftScreenPosition(Chart.XAxis.CalcXPosValue(AnchorPoint.X) + xDistanceToAnchorPoint.Value);
                setTopScreenPosition(Chart.YAxis.CalcYPosValue(AnchorPoint.Y) + yDistanceToAnchorPoint.Value);

                return;
            }

            switch (Anchor)
            {
                // has anchor to right bounder
                case AnchorStyles.Right:
                case AnchorStyles.TopRight:
                case AnchorStyles.BottomRight:
                    // Chart.width is the coordinate of the Right bounder
                    setLeftScreenPosition(xDistanceToAnchorPoint.Value + Chart.Width);
                    break;

                case AnchorStyles.Left:
                case AnchorStyles.TopLeft:
                case AnchorStyles.BottomLeft:
                    Left = Chart.XAxis.CalcPosPoint(xDistanceToAnchorPoint.Value);
                    break;
                //none, Top, Bottom
                default:
                    setLeftScreenPosition(Chart.XAxis.CalcXPosValue(Left));
                    break;
            }

            switch (Anchor)
            {
                // has anchor to bottom bounder
                case AnchorStyles.Bottom:
                case AnchorStyles.BottomLeft:
                case AnchorStyles.BottomRight:
                    setTopScreenPosition(yDistanceToAnchorPoint.Value + Chart.Height); // Chart.height is the coordinate of the bottom bounder
                    break;

                case AnchorStyles.Top:
                case AnchorStyles.TopLeft:
                case AnchorStyles.TopRight:
                    Top = Chart.YAxis.CalcPosPoint(yDistanceToAnchorPoint.Value);
                    break;

                default:
                    setTopScreenPosition(Chart.YAxis.CalcYPosValue(Top));
                    break;
            }
        }

        private void updateToAnchorDistance()   // overload this method for better peformance ?
        {
            // reset x, y distance value
            xDistanceToAnchorPoint = null;
            yDistanceToAnchorPoint = null;

            if (Anchor == AnchorStyles.UserDefinedPosition)
            {
                xDistanceToAnchorPoint = base.Left - chart.XAxis.CalcXPosValue(AnchorPoint.X);
                yDistanceToAnchorPoint = base.Top - chart.YAxis.CalcYPosValue(AnchorPoint.Y);
                return;
            }

            switch (Anchor)
            {
                // has anchor to right bounder
                case AnchorStyles.Right:
                case AnchorStyles.TopRight:
                case AnchorStyles.BottomRight:
                    // Chart.width is the coordinate of the Right bounder
                    xDistanceToAnchorPoint = base.Left - Chart.Width;
                    break;

                // base class Annotation has a Left bounder anchor
                case AnchorStyles.Left:
                case AnchorStyles.TopLeft:
                case AnchorStyles.BottomLeft:
                    xDistanceToAnchorPoint = base.Left;
                    break;

                //none, Top, Bottom
                default:
                    break;
            }

            switch (Anchor)
            {
                // has anchor to bottom bounder
                case AnchorStyles.Bottom:
                case AnchorStyles.BottomLeft:
                case AnchorStyles.BottomRight:
                    yDistanceToAnchorPoint = base.Top - Chart.Height; // Chart.height is the coordinate of the bottom bounder
                    break;

                // base class Annotation has a Top bounder anchor
                case AnchorStyles.Top:
                case AnchorStyles.TopLeft:
                case AnchorStyles.TopRight:
                    yDistanceToAnchorPoint = base.Top;
                    break;

                // none, Left, Right
                default:
                    break;
            }

        }

        private static string textSplitter(string text)
        {
            string[] textSplit = text.Split(new string[] { "\r\n" }, StringSplitOptions.None);
            if (textSplit.Length > 1)
            {
                return textSplit[0] + " ...";
            }
            else
            {
                return textSplit[0];
            }
        }

        #endregion

        #region Event handler

        private void Chart_AfterDraw(object sender, Graphics3D g)
        {
            if (Selected && Visible)
            {
                drawSelectionBand(g);
            }

            if (needToResetPosition)
            {
                returnToPosition();
                needToResetPosition = false;
                Chart.Chart.Invalidate();
            }
        }

        //TODO: remove this, call updateToAnchorDistance directly from setter of the properties
        private void ChartText_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            // positioning properties 
            string[] interestedEvents = new string[] { "Left", "Top", "Anchor", "AnchorPoint" };

            foreach (string ev in interestedEvents)
            {
                if (e.PropertyName == ev)
                {
                    updateToAnchorDistance();
                    break;
                }
            }

        }

        private void title_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            OnPropertyChanged(e.PropertyName);
        }

        private void Chart_ScaleRatioChanged(object sender, EventArgs e)
        {
            needToResetPosition = true;

        }

        private void chart_Disposed(object sender, EventArgs e)
        {
            unregisterEventHandler();
        }

        #endregion

        #region Event broadcast

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }



        #endregion

        #region IBindableComponent Members

        public BindingContext BindingContext
        {
            get
            {
                if (bindingContext == null)
                    bindingContext = new BindingContext();
                return bindingContext;
            }
            set
            {
                bindingContext = value;
            }
        }

        public ControlBindingsCollection DataBindings
        {
            get
            {
                return databindings;
            }
        }

        #endregion

        #region INotifyPropertyChanged Members

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion

        #region IXYChartComponent Members


        public bool Selectable
        {
            get { return true; }
        }

        public bool Draggable
        {
            get { return true; }
        }

        public virtual ToolBase[] GetContextMenuItems()
        {
            // properties menu item
            ButtonTool propertyMenuItem = new ButtonTool("ChartText_Properties");
            propertyMenuItem.SharedProps.Caption ="\"" + ShortText +"\" Properties";

            propertyMenuItem.ToolClick += delegate {
                ShowPropertiesDialog();
            };

            ButtonTool deleteTool = new ButtonTool("Delete_ChartText");
            deleteTool.SharedProps.Caption = "Delete \"" + ShortText + "\"";
            deleteTool.ToolClick += delegate {
                chart.DeleteToolObject(this);
            };

            return new ToolBase[] { propertyMenuItem, deleteTool };
        }


        #endregion

    }
}
