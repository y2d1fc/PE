using System;
using System.ComponentModel;
using System.Drawing;
using Steema.TeeChart.Drawing;

namespace RWeb6.UI.Windows.Chart
{
    /// <summary>
    /// Represents a callout for line or trend line.
    /// </summary>
    public class ChartLineText : ChartText //TODO: rename this class, it is not only the annotation of a line..
    {

        #region This instance states

        private IHasAnnotation owner;

        #endregion

        #region Constructor

        internal protected ChartLineText(XYChart c, IHasAnnotation line)  // call the Chart.Texts.AddChartLineText(IHasAnnotation) method to create an annotation for a chart component
            : base(c, AnchorStyles.UserDefinedPosition)
        {
            // Assign local members
            this.owner = line;

            // Default
            SetCalloutProperties();
        }

        #endregion

        #region Accessors

        [Browsable(false)] // Should be false to avoid recursion
        public IHasAnnotation Owner
        {
            get { return owner; }
        }

        [Browsable(false)]
        public override bool Selected
        {
            get
            {
                return base.Selected;
            }
            set
            {
                if (base.Selected != value)
                {
                    base.Selected = value;
                    if (owner != null && owner is IXYChartComponent)
                    {
                        //((ISelectable)owner).Selected = value;
                        if (value)
                            Chart.SetSelectedComponents(new object[] { owner }, System.ComponentModel.Design.SelectionTypes.Primary);
                        else
                            Chart.SetSelectedComponents(new object[] { owner }, System.ComponentModel.Design.SelectionTypes.Remove);
                    }
                }
            }
        }
        #endregion

        #region Utility

        // the default position should be determined by the owner of this ChartLineText(ie. the owner)????
        internal void SetTextDefaultPosition()
        {

            AnchorPoint = owner.GetAnnotationAnchorPos();

            // offset 20 pixel 
            //Left = owner.GetAnnotationAnchorPos().X + Chart.XAxis.CalcPosPoint(20) - Chart.XAxis.CalcPosPoint(0);
            //Top = owner.GetAnnotationAnchorPos().Y + Chart.YAxis.CalcPosPoint(0) - Chart.YAxis.CalcPosPoint(20);

            
            Left = AnchorPoint.X + Chart.XAxis.CalcPosPoint(20) - Chart.XAxis.CalcPosPoint(0);
            Top = AnchorPoint.Y + Chart.YAxis.CalcPosPoint(0) - Chart.YAxis.CalcPosPoint(20);
            
            //ARS-Task?? anchorpoint not connected
            if (this.Chart.GetType().Name == "DepthChart")
            {
                ;
                if (((owner as ChartLine) != null)) // && ((owner as ChartLine).Annotation == null))
                {
                    Left = AnchorPoint.X;    // + Chart.XAxis.CalcPosPoint(20) - Chart.XAxis.CalcPosPoint(0);
                    Top = AnchorPoint.Y;    // + Chart.YAxis.CalcPosPoint(0) - Chart.YAxis.CalcPosPoint(20);
                }
            }
            /* cek pakai ini, untuk mengetahui penggambaran garis berada di pressureChart atau depthChart
             * ?this.Chart.GetType().Name
             * 
             * */
        }

        protected void SetCalloutProperties()
        {
            // Ensure Visible with default style
            Callout.Arrow.Visible = true;
            Callout.Arrow.Style = System.Drawing.Drawing2D.DashStyle.Dot;
            Callout.Visible = true;
            Callout.Arrow.Color = Color.Gray;
            Callout.Style = Steema.TeeChart.Styles.PointerStyles.Nothing;
        }


        #endregion

        #region ICustomTypeDescriptor overrides

        public override PropertyDescriptorCollection GetProperties()
        {
            //TODO: show label, showGradient... are the properties of chartLine, not the chartlinetext
            PropertyDescriptorCollection pdc = new PropertyDescriptorCollection(null);
            Type t = GetType();
            Type chartTitleType = this.Title.GetType();

            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Text"), "Text", "Appearance"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("BackColor"), "Background Colour", "Appearance"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("BackgroundTransparent"), "Background Transparent", "Appearance", new BooleanTypeConverter()));   //ARS-Task18
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("BorderColor"), "Border Colour", "Appearance"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("BorderVisible"), "Border Visible", "Appearance", new BooleanTypeConverter()));   //ARS-Task18
            pdc.Add(new ChartObjectPropertyDescriptor(this.Title, chartTitleType.GetProperty("Font"), "Font", "Appearance"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Visible"), "Visible", "Behavior", new BooleanTypeConverter()));  //ARS-Task18

            //moved to the owner,not all annotated object have Gradient, RSquared, Equation
            //pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("ShowLabel"), "Show Label", "Behavior"));
            //pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("ShowGradient"), "Show Gradient", "Behavior"));
            //if (owner != null && owner.HasRSquared)
            //{
            //    pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("ShowRSquared"), "Show R Squared", "Behavior"));
            //}
            //pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("ShowEquation"), "Show Equation", "Behavior"));
            return pdc;
        }

        #endregion

        #region About anchor point of chartlinetext

        private void setCalloutPosition(PointDouble p)
        {
            //description: set label position based on anchor point position (p)
            Callout.XPosition = Chart.XAxis.CalcXPosValue(p.X);
            Callout.YPosition = Chart.YAxis.CalcYPosValue(p.Y);
            Callout.ZPosition = 0;

        }


        /// <summary>
        /// ChartLineText will be moved along with it's anchor point
        /// </summary>
        /// <param name="destination"></param>
        public override void moveAnchorPoint(PointDouble destination) // override moveAnchorPoint to make anchor point of the ChartText and Callout consistent
        {
            base.moveAnchorPoint(destination);
            setCalloutPosition(destination); 
        }


        /// <summary>
        /// Anchor Point of ChartLineText
        /// </summary>
        public override PointDouble AnchorPoint  // override AnchorPoint property to make anchor position of the ChartText and Callout position consistent
        {
            get
            {
                return base.AnchorPoint;
            }
            set
            {
                base.AnchorPoint = value;
                setCalloutPosition(value);
            }
        }

        protected override void returnToPosition()
        {
            base.returnToPosition();
            setCalloutPosition(this.AnchorPoint);
        }

        #endregion

        #region commented out

        //private string label;
        //private bool showLabel = false;
        //private bool showGradient = true;
        //private bool showRSquared = false;
        //private bool showEquation = false;


        //public void Redraw() //TODO: should we use databinding to bind the properties to it's line, so no need to redraw every time!!!
        //{
        //    //// base.Redraw();
        //    //string text = (showLabel ? label : string.Empty) +
        //    //    (showGradient ? ((showLabel && label != string.Empty ? "\n" : string.Empty) + GetGradient()) : string.Empty) +
        //    //    (showEquation ? ((showLabel || showGradient ? "\n" : string.Empty) + GetEquation()) : string.Empty) +
        //    //    (showRSquared ? ((showLabel || showGradient || showEquation ? "\n" : string.Empty) + GetRSquared()) : string.Empty);
        //    //SetText(text);

        //}


        //[Browsable(true)]
        //public bool ShowLabel
        //{
        //    get { return showLabel; }
        //    set
        //    {
        //        if (showLabel != value)
        //        {
        //            showLabel = value;
        //            Redraw();
        //        }
        //    }

        //}


        //[Browsable(true)]
        //public string Label
        //{
        //    get { return label; }
        //    set
        //    {
        //        if (label != value)
        //        {
        //            label = value;
        //            Redraw();
        //        }
        //    }
        //}

        //protected string GetGradient()
        //{
        //    double? gradient = owner.GetSlope();
        //    return gradient.HasValue ? gradient.Value.ToString(FormatStringGradient) + " " + chart.XAxis.Unit + "/" + chart.YAxis.Unit : "N/A";
        //}

        //protected string GetEquation()
        //{
        //    string equation = owner.GetEquation();
        //    return equation;
        //}

        //protected string GetRSquared()
        //{
        //    if (owner.HasRSquared)
        //        return "R Squared = " + string.Format("{0:F4}", owner.GetRSquared());
        //    else
        //        return "R Squared = N/A";
        //}

        //[Browsable(true)]
        //public bool ShowGradient
        //{
        //    get { return showGradient; }
        //    set
        //    {
        //        if (showGradient != value)
        //        {
        //            showGradient = value;
        //            Redraw();
        //        }
        //    }
        //}

        //[Browsable(true)]
        //public bool ShowRSquared
        //{
        //    get { return showRSquared; }
        //    set
        //    {
        //        if (showRSquared != value && owner is TrendLine)
        //        {
        //            showRSquared = value;
        //            Redraw();
        //        }
        //    }
        //}

        //[Browsable(true)]
        //public bool ShowEquation
        //{
        //    get { return showEquation; }
        //    set
        //    {
        //        if (showEquation != value)
        //        {
        //            showEquation = value;
        //            Redraw();
        //        }
        //    }
        //}

        //[Browsable(false)]
        //public string Equation
        //{
        //    get { return GetEquation(); }
        //}

        //[Browsable(false)]
        //public string Slope
        //{
        //    get { return GetGradient(); }
        //}

        #endregion
    }
}
