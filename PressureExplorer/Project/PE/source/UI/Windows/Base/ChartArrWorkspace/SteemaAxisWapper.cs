using System;
using System.Collections.Generic;
using System.Text;
using Steema.TeeChart;
using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;

namespace RWeb6.UI.Windows.ChartWorkspace
{
    /// <summary>
    /// a wrapper for Steema.TChart.Axis, support databinding
    /// </summary>
    public class SteemaAxisWapper : IVerticalAxis, INotifyPropertyChanged, IBindableComponent
    {
        private Axis axis;
        public SteemaAxisWapper(Axis axis)
        {
            this.axis = axis;
            this.dataBindings = new System.Windows.Forms.ControlBindingsCollection(this);
            dataBindings.DefaultDataSourceUpdateMode = DataSourceUpdateMode.OnPropertyChanged;
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }


        #region IVerticalAxis Members

        public string TitleText
        {
            get { return axis.Title.Text; }
            set
            {
                if (axis.Title.Text != value)
                {
                    axis.Title.Text = value;
                    OnPropertyChanged("TitleText");
                }
            }
        }

        [Bindable(true)]
        public double Maximum
        {
            get { return axis.Maximum; }
            set
            {
                axis.Maximum = value;
                OnPropertyChanged("Maximum");
            }
        }

        [Bindable(true)]
        public double Minimum
        {
            get { return axis.Minimum; }
            set
            {
                axis.Minimum = value;
                OnPropertyChanged("Minimum");
            }
        }

        [Bindable(true)]
        public double Increment
        {
            get { return axis.Increment; }
            set
            {
                axis.Increment = value;
                OnPropertyChanged("Increment");
            }
        }

        public int MinorTickCount
        {
            get
            {
                return axis.MinorTickCount;
            }
            set
            {
                axis.MinorTickCount = value - 1;
                OnPropertyChanged("MinorTickCount");
            }
        }

        public System.Drawing.Drawing2D.DashStyle MajorGridLinesStyle
        {
            get { return axis.Grid.Style; }
            set
            {
                axis.Grid.Style = value;
                OnPropertyChanged("MajorGridLinesStyle");
            }
        }

        public System.Drawing.Color MajorGridLinesColor
        {
            get { return axis.Grid.Color; }
            set
            {
                axis.Grid.Color = value;
                OnPropertyChanged("MajorGridLinesColor");
            }
        }

        public bool MajorGridLinesVisible
        {
            get { return axis.Grid.Visible; }
            set
            {
                axis.Grid.Visible = value;
                OnPropertyChanged("MajorGridLinesVisible");
            }
        }


        public System.Drawing.Color MinorGridLinesColor
        {
            get { return axis.MinorGrid.Color; }
            set
            {
                axis.MinorGrid.Color = value;
                OnPropertyChanged("MinorGridLinesColor");
            }
        }

        public bool MinorGridLinesVisible
        {
            get { return axis.MinorGrid.Visible; }
            set
            {
                axis.MinorGrid.Visible = value;
                OnPropertyChanged("MinorGridLinesVisible");
            }
        }

        public System.Drawing.Drawing2D.DashStyle MinorGridLinesStyle
        {
            get { return axis.MinorGrid.Style; }
            set
            {
                axis.MinorGrid.Style = value;
                OnPropertyChanged("MinorGridLinesStyle");
            }
        }


        public System.Drawing.Font TitleFont
        {
            get
            {
                return this.axis.Title.Font.DrawingFont;
            }
            set
            {
                axis.Title.Font.Bold = value.Bold;
                axis.Title.Font.Italic = value.Italic;
                axis.Title.Font.Name = value.Name;
                axis.Title.Font.SizeFloat = value.Size;
                axis.Title.Font.Strikeout = value.Strikeout;
                axis.Title.Font.Underline = value.Underline;
                OnPropertyChanged("TitleFont");
            }

        }


        public Color TitleColor
        {
            get
            {
                return this.axis.Title.Color;
            }
            set
            {
                this.axis.Title.Color = value;
                OnPropertyChanged("TitleColor");
            }
        }


        public void HideAxis()
        {
            this.axis.Title.Visible = false;
            axis.Labels.Visible = false;
            axis.Ticks.Visible = false;
            axis.TickOnLabelsOnly = false;
            axis.TicksInner.Visible = false;
            axis.AxisPen.Visible = false;
            axis.Labels.Visible = false;
        }

        public void ShowAxis()
        {
            this.axis.Title.Visible = true;
            axis.Labels.Visible = true;
            axis.Ticks.Visible = true;
            axis.TickOnLabelsOnly = true;
            axis.TicksInner.Visible = true;
            axis.AxisPen.Visible = true;
            axis.Labels.Visible = true;
        }


        #endregion

        #region INotifyPropertyChanged Members

        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

        #endregion

        #region IBindableComponent Members

        private System.Windows.Forms.BindingContext bindingContext;
        public System.Windows.Forms.BindingContext BindingContext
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

        private System.Windows.Forms.ControlBindingsCollection dataBindings;
        public System.Windows.Forms.ControlBindingsCollection DataBindings
        {
            get { return dataBindings; }
        }

        #endregion

        #region IComponent Members

        public event EventHandler Disposed;

        private System.ComponentModel.ISite site;
        public System.ComponentModel.ISite Site
        {
            get
            {
                return site;
            }
            set
            {
                site = value;
            }
        }

        #endregion

        #region IDisposable Members

        public void Dispose()
        {
            axis.Dispose();
            if (this.Disposed != null)
                this.Disposed(this, new EventArgs());
        }

        #endregion

    }
}
