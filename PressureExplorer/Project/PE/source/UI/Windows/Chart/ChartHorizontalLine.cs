using System;
using System.ComponentModel;
using Steema.TeeChart.Tools;
using System.Drawing;
using Steema.TeeChart.Drawing;
using Infragistics.Win.UltraWinToolbars;
using System.Drawing.Drawing2D;


namespace RWeb6.UI.Windows.Chart
{
    public class ChartHorizontalLine : IHasAnnotation, IXYChartComponent, INotifyPropertyChanged
    {
        #region Constants / Readonly

/*
        private static readonly Color SELECTED_COLOR = Color.Red; // the color of this line when it's selected
*/
        private const int SELECTION_MARK_SIZE = 3;  //the size of selection mark in pixel

        #endregion

        #region Fields

        private readonly XYChart chart;
        private HAlign labelHorizontalAlign;
        private VAlign labelVerticalAlign;
        private readonly ChartLineText label;
        private bool showLabel = true;

        private readonly DrawLineItem line;

        #endregion

        #region Label Position Enum

        public enum HAlign : byte
        { Left, Center, Right }

        public enum VAlign : byte
        { Top, Center, Bottom }

        #endregion

        #region constructor

        internal protected ChartHorizontalLine(XYChart chart)
        {
            this.chart = chart;

            line = new DrawLineItem(chart.HorizontalTool);

            //create the label for this line
            label = chart.ChartTexts.AddChartLineText(this);

            chart.AfterDraw += chart_AfterDraw;

        }

        public ChartHorizontalLine(XYChart chart, double depth, double x1, double x2)
            : this(chart)
        {
            Depth = depth;
            X1 = x1;
            X2 = x2;
            label.SetTextDefaultPosition();
        }

        #endregion

        #region Accessors

        [Browsable(false)]
        public XYChart Chart
        {
            get { return chart; }
        }

        public double Depth
        {
            get { return Math.Round(line.StartPos.Y, 3); }
            set
            {
                line.StartPos.Y = value;
                line.EndPos.Y = value;

                resetAnnotationPos();
                OnPropertyChanged("Depth");
            }
        }

        public double X1
        {
            get { return Math.Round(line.StartPos.X, 3); }
            set
            {
                line.StartPos.X = value;
                resetAnnotationPos();
                line.Pen.Invalidate();

                OnPropertyChanged("X1");
            }
        }

        public double X2
        {
            get { return Math.Round(line.EndPos.X, 3); }
            set
            {
                line.EndPos.X = value;
                resetAnnotationPos();
                line.Pen.Invalidate();

                OnPropertyChanged("X2");
            }
        }

        public DashStyle Style
        {
            get { return line.Pen.Style; }
            set { line.Pen.Style = value; }
        }

        [DisplayName("Show Label")]
        [TypeConverter(typeof(BooleanTypeConverter))]   //ARS-Task18
        public bool ShowLabel
        {
            get { return label.Visible; }
            set
            {
                if (showLabel != value)
                {
                    showLabel = value;
                    setLabelVisiblity();

                    OnPropertyChanged("ShowLabel");
                }
            }
        }

        private void setLabelVisiblity()
        {
            // the visibility of the label depends on the drawlineItem and the showLabel member variable
            if (showLabel && Visible)
                label.Visible = true;
            else
                label.Visible = false;
        }

        /// <summary>
        /// the text shown on the label
        /// </summary>
        [Category("Label"), DisplayName("Label Text")]
        public string Label
        {
            get { return label.Text; }
            set
            {
                //UNDONE: hide the label if the text is empty string
                label.Text = value;
                OnPropertyChanged("Label");
            }
        }

        [Category("Label"), DisplayName("Font Name")]
        [EditorAttribute(typeof(System.Drawing.Design.FontNameEditor), typeof(System.Drawing.Design.UITypeEditor))]
        [TypeConverter(typeof(FontConverter.FontNameConverter)), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string FontName
        {
            get { return label.Font.Name; }
            set { label.Font.Name = value; }
        }

        [Category("Label"), DisplayName("Font Size")]
        public float FontSize
        {
            get { return label.Font.SizeFloat; }
            set { label.Font.SizeFloat = value; }
        }

        [Category("Label"), DisplayName("Font Color")]
        public Color FontColor
        {
            get { return label.Font.Color; }
            set { label.Font.Color = value; }
        }

        [Category("Label"), DisplayName("Font Italic")]
        [TypeConverter(typeof(BooleanTypeConverter))]   //ARS-Task18
        public bool FontItalic
        {
            get { return label.Font.Italic; }
            set { label.Font.Italic = value; }
        }

        [Category("Label"), DisplayName("Font Bold")]
        [TypeConverter(typeof(BooleanTypeConverter))]   //ARS-Task18
        public bool FontBold
        {
            get { return label.Font.Bold; }
            set { label.Font.Bold = value; }
        }

        [Category("Label"), DisplayName("Font Strikeout")]
        [TypeConverter(typeof(BooleanTypeConverter))]   //ARS-Task18
        public bool FontStrikeThrough
        {
            get { return label.Font.Strikeout; }
            set { label.Font.Strikeout = value; }
        }

        [Category("Label"), DisplayName("Show Label Border")]
        [TypeConverter(typeof(BooleanTypeConverter))]   //ARS-Task18
        public bool ShowLabelBorder
        {
            get { return label.BorderVisible; }
            set { label.BorderVisible = value; }
        }

        [Category("Label"), DisplayName("Label Border Color")]
        public Color LabelBorderColor
        {
            get { return label.BorderColor; }
            set { label.BorderColor = value; }
        }

        [Category("Label"), DisplayName("Label Background Color")]
        public Color LabelBackgroundColor
        {
            get { return label.BackColor; }
            set { label.BackColor = value; }
        }

        [Category("Label"), DisplayName("Alignment")]
        public HAlign LabelHorizontalAlign
        {
            get { return labelHorizontalAlign; }
            set
            {
                labelHorizontalAlign = value;
                resetAnnotationPos();

                line.Pen.Invalidate();
                OnPropertyChanged("LabelHorizontalAlign");
            }
        }

        [DisplayName("Label Vertical Align"), Browsable(false)]
        public VAlign LabelVerticalAlign
        {
            get { return labelVerticalAlign; }
            set
            {
                labelVerticalAlign = value;
                resetAnnotationPos();

                line.Pen.Invalidate();
                OnPropertyChanged("LabelVerticalAlign");
            }
        }

        [Browsable(false)]
        protected double LabelPosLeft
        {
            get
            {
                return label.Left;
            }
            set
            {
                label.Left = value;
            }
        }

        [Browsable(false)]
        protected double LabelPosTop
        {
            get
            {
                return label.Top;
            }
            set
            {
                label.Top = value;
            }
        }

        #endregion

        #region Properties For display in propertyGrid

        public int Width
        {
            get { return line.Pen.Width; }
            set
            {
                // validate the value
                if (value > 5)
                    value = 5;
                if (value < 1)
                    value = 1;

                line.Pen.Width = value;
                line.Pen.Invalidate();
            }
        }

        public Color Color
        {
            get { return line.Pen.Color; }
            set { line.Pen.Color = value; }
        }

        [TypeConverter(typeof(BooleanTypeConverter))]   //ARS-Task18
        public bool Visible
        {
            get { return line.Pen.Visible; }
            set
            {
                line.Pen.Visible = value;
                setLabelVisiblity();
                OnPropertyChanged("Visible");
            }
        }

        #endregion

        #region IHasAnnotation Members

        public PointDouble GetAnnotationAnchorPos()
        {
            PointDouble p = new PointDouble();
            p.Y = Depth;
            switch (LabelHorizontalAlign)
            {
                case HAlign.Left:
                    p.X = Math.Min(X1, X2);
                    break;
                case HAlign.Center:
                    p.X = (X1 + X2) / 2;
                    break;
                case HAlign.Right:
                    p.X = Math.Max(X1, X2);
                    break;
            }

            return p;
        }

        public PointDouble GetAnnotationPos()
        {
            return new PointDouble(label.Left, label.Top);
        }

        #endregion

        #region utility

        private void resetAnnotationPos()
        {
            label.moveAnchorPoint(GetAnnotationAnchorPos());
        }

        #endregion

        #region Chart Events

        void chart_AfterDraw(object sender, Graphics3D g)
        {
            if (selected && Visible)
            {
                // draw black points at two end points to indicate this line is selected
                XYChartUltility.DrawLineSelectionMark(chart, g, Color.Black, new PointDouble(X1, Depth), SELECTION_MARK_SIZE);
                XYChartUltility.DrawLineSelectionMark(chart, g, Color.Black, new PointDouble(X2, Depth), SELECTION_MARK_SIZE);

                //remarks: uncomment this to change the color when the line is selected
                //g.Pen.Width = line.Pen.Width;
                //g.Pen.Color = SELECTED_COLOR;
                //g.Line(chart.XAxis.CalcXPosValue(X1), chart.YAxis.CalcYPosValue(Depth),
                //    chart.XAxis.CalcXPosValue(X2), chart.YAxis.CalcYPosValue(Depth));
            }
        }

        #endregion

        #region ISelectable Members

        private bool selected;

        [Browsable(false)]
        public bool Selected
        {
            get
            {
                return selected;
            }
            set
            {
                if (selected != value)
                    selected = value;

                //draw selection 
                chart.Chart.Invalidate();
            }
        }

        public System.Windows.Forms.DialogResult ShowPropertiesDialog()
        {
            return HorizontalLineEditor.ShowDialog(this);
        }

        [Browsable(false)]
        public string DisplayName
        {
            get { return "Horizontal Line"; }
        }

        #endregion

        #region IXYChartComponent Members

        internal protected virtual void Delete()
        {
            label.Delete();

            if (chart.HorizontalTool.Lines.IndexOf(line) != -1)
            {
                chart.HorizontalTool.Lines.Remove(line);
                chart.HorizontalLines.Remove(this);
                
                //unregister all the events
                chart.AfterDraw -= chart_AfterDraw;
            }
        }

        [Browsable(false)]
        public bool Selectable
        {
            get { return true; }
        }

        public ToolBase[] GetContextMenuItems()
        {
            //Undone: tool menu items

            //delete button
            ButtonTool deleteTool = new ButtonTool("Delete_Horizontalline");
            deleteTool.SharedProps.Caption = string.IsNullOrEmpty(Label) ? "Delete" : string.Format("Delete \"{0}\"", Label);

            deleteTool.ToolClick += delegate {
                chart.DeleteToolObject(this);
            };

            // properties
            ButtonTool propertiesTool = new ButtonTool("Horizontaline_Properties");
            propertiesTool.SharedProps.Caption = string.IsNullOrEmpty(Label) ? "Properties" : string.Format("\"{0}\" Properties", Label);

            propertiesTool.ToolClick += delegate {
                ShowPropertiesDialog();
            };

            ToolBase[] tools = new ToolBase[] { propertiesTool, deleteTool };
            return tools;
        }

        [Browsable(false)]
        public bool Draggable
        {
            get { return true; }
        }

        [Browsable(false)]
        public double Left
        {
            get
            {
                return X1;
            }
            set
            {
                X1 = value;
            }
        }

        [Browsable(false)]
        public double Top
        {
            get
            {
                return Depth;
            }
            set
            {
                Depth = value;
            }
        }

        #endregion

        #region INotifyPropertyChanged Members

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion

        public override string ToString()
        {
            return string.IsNullOrEmpty(Label) ? "HorizontalLine" : Label;
        }
    }
}
