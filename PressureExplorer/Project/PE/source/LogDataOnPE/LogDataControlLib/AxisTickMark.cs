using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using Steema.TeeChart.Drawing;
using System.ComponentModel;
using System.Xml.Serialization;

namespace RWeb6.UI.Windows.LogDataControlLib
{
    [Serializable]
    public class AxisTickMark : INotifyPropertyChanged
    {
        #region Enum
        public enum TickMarkShape
        {
            Rectangle,
            Triangle,
            Diamond,
            Arrow,
            Dot
        }

        public enum TickMarkPosition
        {
            Left,
            Right
        }

        #endregion

        // default color is red
        private Color color = Color.Red;
        private bool visible = true;
        private int size = 2;
        private TickMarkShape shape = TickMarkShape.Dot;
        private TickMarkPosition position = TickMarkPosition.Right;

        [XmlAttribute]
        public TickMarkShape Shape
        {
            get { return shape; }
            set
            {
                if (shape != value)
                {
                    shape = value;
                    OnPropertyChanged("Shape");
                }
            }
        }

        [XmlIgnore]
        public Color Color
        {
            get { return color; }
            set
            {
                if (color != value)
                {
                    color = value;
                    OnPropertyChanged("Color");
                }
            }
        }

        [XmlAttribute("Color")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public string HTMLColor
        {
            get { return ColorTranslator.ToHtml(Color); }
            set { this.Color = ColorTranslator.FromHtml(value); }
        }

        [XmlAttribute]
        public int Size
        {
            get { return size; }
            set
            {
                if (size != value)
                {
                    size = value;
                    OnPropertyChanged("Size");
                }
            }
        }

        [XmlAttribute]
        public bool Visible
        {
            get { return visible; }
            set
            {
                if (visible != value)
                {
                    visible = value;
                    OnPropertyChanged("Visible");
                }
            }
        }

        [XmlAttribute]
        public TickMarkPosition Position
        {
            get { return position; }
            set
            {
                if (position != value)
                {
                    position = value;
                    OnPropertyChanged("Position");
                }
            }

        }

        public static void Copy(AxisTickMark original, AxisTickMark dest)
        {
            dest.Visible = original.Visible;
            dest.Size = original.Size;
            dest.Shape = original.Shape;
            dest.Color = original.Color;
            dest.Position = original.Position;
        }

        //paint the tickmark on a specific drawing surface
        public void Paint(Graphics3D g, Point p)
        {
            if (!visible)
                return;

            using (Brush brush = new SolidBrush(this.color))
            {
                g.Brush.Color = this.color;
                g.Pen.Color = this.color;
                g.Pen.Width = size;
                Rectangle rect = new Rectangle();
                PointF a;
                PointF b;
                if (this.position == TickMarkPosition.Left)
                {
                    rect.Location = new Point(p.X, p.Y - size / 2);
                    rect.Size = new Size(size, size);
                    a = new PointF(p.X + size, p.Y - size);
                    b = new PointF(p.X + size, p.Y + size);

                }
                else
                {
                    rect.Location = new Point(p.X - size, p.Y - size / 2);
                    rect.Size = new Size(size, size);
                    a = new PointF(p.X - size, p.Y - size);
                    b = new PointF(p.X - size, p.Y + size);

                }
                PointF positionF = new PointF(p.X, p.Y);
                switch (this.shape)
                {
                    case TickMarkShape.Rectangle:
                        g.FillRectangle(brush, rect.X, rect.Y, rect.Width * 2, rect.Height);
                        break;
                    case TickMarkShape.Arrow:
                        g.Pen.EndCap = System.Drawing.Drawing2D.LineCap.Triangle;
                        g.Pen.Width = 2;
                        if (this.position == TickMarkPosition.Left)
                            g.Arrow(false, new Point(p.X + 4 * size, p.Y), p, size * 2, size * 2, 0);
                        else
                            g.Arrow(false, new Point(p.X - 4 * size, p.Y), p, size * 2, size * 2, 0);
                        break;
                    case TickMarkShape.Triangle:
                        g.Polygon(brush, new PointF[] { positionF, a, b });
                        break;
                    case TickMarkShape.Diamond:
                        PointF c ;
                        if(this.position == TickMarkPosition.Left)
                            c= new PointF(p.X + 2 * size, p.Y);
                        else
                            c = new PointF(p.X - 2 * size, p.Y);
                        g.Polygon(brush, new PointF[] { positionF, a, c, b });
                        break;
                    case TickMarkShape.Dot:
                        //Rectangle rect2 = new Rectangle();
                        //rect2.Location = position;
                        //rect2.Size = new Size(2 * size, size);
                        //g.FillRectangle(brush, rect2.X, rect2.Y, rect2.Width, rect2.Height);
                        g.FillRectangle(brush, rect.X, rect.Y, rect.Width + 1, rect.Height + 1);
                        break;
                    default:
                        break;
                }
            }
        }

        #region INotifyPropertyChanged Members

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propName)
        {
            if (PropertyChanged != null)
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        #endregion
    }
}
