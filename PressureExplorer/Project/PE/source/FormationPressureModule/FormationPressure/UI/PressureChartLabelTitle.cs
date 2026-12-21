using System;
using System.ComponentModel;
using RWeb6.UI.Windows.FormationPressure;
using RWeb6.UI.Windows.Chart;

namespace RWeb6.FormationPressure.UI
{
    public class PressureChartLabelTitle : ChartTitle, ICustomTypeDescriptor
    {
        #region Instance's states

        private PressureChartLabel pressureChartLabel;
        private string title = string.Empty;
        private string subtitle = string.Empty;
        private string label = string.Empty;
        private bool titleFromAttribute = true;
        private bool subtitleFromAttribute = false;
        private bool labelFromAttribute = false;
        private PressureChartLabelTitleAttribute titleAttribute;
        private PressureChartLabelTitleAttribute subtitleAttribute;
        private PressureChartLabelTitleAttribute labelAttribute;

        #endregion

        #region Constructor

        internal PressureChartLabelTitle(PressureChartLabel pcl)
            : base(pcl.Shape)
        {
            this.pressureChartLabel = pcl;
            titleAttribute = new PressureChartLabelTitleAttribute(pcl.View);
            titleAttribute.Well = true;
            titleAttribute.Suite = true;
            titleAttribute.View = true;
            titleAttribute.Created = true;
            titleAttribute.Modified = true;
            titleAttribute.Author = true;
            subtitleAttribute = new PressureChartLabelTitleAttribute(pcl.View);
            labelAttribute = new PressureChartLabelTitleAttribute(pcl.View);

            titleAttribute.PropertyChanged += new PropertyChangedEventHandler(attribute_PropertyChanged);
            subtitleAttribute.PropertyChanged += new PropertyChangedEventHandler(attribute_PropertyChanged);
            labelAttribute.PropertyChanged += new PropertyChangedEventHandler(attribute_PropertyChanged);

        }

        private void attribute_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            updateText();
        }

        #endregion

        #region Accessors

        [Browsable(true), Category("Appearance")]
        public string Title
        {
            get
            {
                return title;
            }
            set
            {
                if (!TitleFromAttribute)
                {
                    title = value;
                    updateText();
                }
            }
        }

        public bool TitleFromAttribute
        {
            get { return titleFromAttribute; }
            set
            {
                titleFromAttribute = value;
                updateText();
            }
        }

        public PressureChartLabelTitleAttribute TitleAttribute
        {
            get { return titleAttribute; }
            set
            {
                titleAttribute = value;
                updateText();
            }
        }

        [Browsable(true), Category("Appearance")]
        public string Subtitle
        {
            get { return subtitle; }
            set
            {
                if (!subtitleFromAttribute)
                {
                    subtitle = value;
                    updateText();
                }
            }
        }

        public bool SubtitleFromAttribute
        {
            get { return subtitleFromAttribute; }
            set
            {
                subtitleFromAttribute = value;
                updateText();
            }
        }

        public PressureChartLabelTitleAttribute SubtitleAttribute
        {
            get { return subtitleAttribute; }
            set
            {
                subtitleAttribute = value;
                updateText();
            }
        }

        [Browsable(true), Category("Appearance")]
        public string Label
        {
            get { return label; }
            set
            {
                if (!labelFromAttribute)
                {
                    label = value;
                    updateText();
                }
            }
        }

        public bool LabelFromAttribute
        {
            get { return labelFromAttribute; }
            set
            {
                labelFromAttribute = value;
                updateText();   
            }
        }

        public PressureChartLabelTitleAttribute LabelAttribute
        {
            get { return labelAttribute; }
            set
            {
                labelAttribute = value;
                updateText();
            }
        }

        #endregion

        #region Public method

        public void Refresh()
        {
            updateText();
        }

        #endregion

        #region Utility

        private void updateText()
        {
            string title = getTitle();
            string subtitle = getSubtitle();
            if (!String.IsNullOrEmpty(subtitle))
            {
                title += "\r\n";
            }
            string label = getLabel();
            if (!String.IsNullOrEmpty(label))
            {
                subtitle += "\r\n";
            }
            Text = title + subtitle + label;
        }

        private string getTitle()
        {
            if (titleFromAttribute)
            {
                return titleAttribute.ToString();
            }
            else
            {
                return title;
            }
        }

        private string getSubtitle()
        {
            if (subtitleFromAttribute)
            {
                return subtitleAttribute.ToString();
            }
            else
            {
                return subtitle;
            }
        }

        private string getLabel()
        {
            if (labelFromAttribute)
            {
                return labelAttribute.ToString();
            }
            else
            {
                return Label;
            }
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
            PropertyDescriptorCollection pdc = new PropertyDescriptorCollection(null);
            Type t = GetType();

            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Title"), "Title", "Appearance"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("TitleFromAttribute"), "Title From Attribute", "Appearance", new BooleanTypeConverter()));    //ARS-Task18
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("TitleAttribute"), "Title Attribute", "Appearance"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Subtitle"), "Subtitle", "Appearance"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("SubtitleFromAttribute"), "Subtitle From Attribute", "Appearance", new BooleanTypeConverter()));  //ARS-Task18
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("SubtitleAttribute"), "Subtitle Attribute", "Appearance"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Label"), "Label", "Appearance"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("LabelFromAttribute"), "Label From Attribute", "Appearance", new BooleanTypeConverter()));    //ARS-Task18
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("LabelAttribute"), "Label Attribute", "Appearance"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Font"), "Font", "Appearance"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Visible"), "Visible", "Behavior", new BooleanTypeConverter()));  //ARS-Task18
            return pdc;
        }

        public object GetPropertyOwner(PropertyDescriptor pd)
        {
            return this;
        }

        #endregion
    }
}