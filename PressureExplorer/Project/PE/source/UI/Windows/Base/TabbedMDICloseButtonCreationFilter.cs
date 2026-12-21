using System.Drawing;
using Infragistics.Win.UltraWinTabbedMdi;

namespace RWeb6.UI.Windows.Base
{
	/// <summary>
	/// Summary description for TabbedMDICloseButtonCreationFilter.
	/// </summary>
	public class TabbedMDICloseButtonCreationFilter : Infragistics.Win.IUIElementCreationFilter
	{
		private readonly UltraTabbedMdiManager mdiManager;

		public TabbedMDICloseButtonCreationFilter(UltraTabbedMdiManager manager)
		{
			mdiManager = manager;
		}

		private void SwapChildElementsVertically(Infragistics.Win.UIElement pe, int startIndex)
		{
			Infragistics.Win.UIElement e1 = pe.ChildElements[startIndex];
			Infragistics.Win.UIElement e2 = pe.ChildElements[startIndex + 1];

			if (e2 is Infragistics.Win.ImageAndTextUIElement.ImageAndTextDependentTextUIElement)
			{
				Rectangle r1, r2;

				switch (mdiManager.TabGroupSettings.TabOrientation)
				{
					case Infragistics.Win.UltraWinTabs.TabOrientation.Default:
					case Infragistics.Win.UltraWinTabs.TabOrientation.TopLeft:
					case Infragistics.Win.UltraWinTabs.TabOrientation.TopRight:
					case Infragistics.Win.UltraWinTabs.TabOrientation.BottomLeft:
					case Infragistics.Win.UltraWinTabs.TabOrientation.BottomRight:
						r1 = new Rectangle(e1.Rect.X, e2.Rect.Y, e2.Rect.Width, e2.Rect.Height);
						r2 = new Rectangle(e1.Rect.X + e2.Rect.Width, e1.Rect.Y, e1.Rect.Width, e1.Rect.Height);
						e1.Rect = r2;
						e2.Rect = r1;
						pe.ChildElements.Reverse(startIndex, 2);
						break;
					case Infragistics.Win.UltraWinTabs.TabOrientation.LeftTop:
					case Infragistics.Win.UltraWinTabs.TabOrientation.LeftBottom:
						r2 = new Rectangle(e1.Rect.X, e2.Rect.Y, e1.Rect.Width, e1.Rect.Height);
						r1 = new Rectangle(e2.Rect.X, e2.Rect.Y + e1.Rect.Height, e2.Rect.Width, e2.Rect.Height);
						e1.Rect = r2;
						e2.Rect = r1;
						pe.ChildElements.Reverse(startIndex, 2);
						break;
					case Infragistics.Win.UltraWinTabs.TabOrientation.RightTop:
					case Infragistics.Win.UltraWinTabs.TabOrientation.RightBottom:
						r1 = new Rectangle(e2.Rect.X, e1.Rect.Y, e2.Rect.Width, e2.Rect.Height);
						r2 = new Rectangle(e1.Rect.X, e1.Rect.Y + e2.Rect.Height, e1.Rect.Width, e1.Rect.Height);
						e1.Rect = r2;
						e2.Rect = r1;
						pe.ChildElements.Reverse(startIndex, 2);
						break;
				}
			}
		}

		#region IUIElementCreationFilter Members

		public void AfterCreateChildElements(Infragistics.Win.UIElement parent)
		{
			if (parent is Infragistics.Win.ImageAndTextUIElement.ImageAndTextDependentImageUIElement)
			{
				Infragistics.Win.ImageAndTextUIElement.ImageAndTextDependentImageUIElement imageElement = parent as Infragistics.Win.ImageAndTextUIElement.ImageAndTextDependentImageUIElement;
				Infragistics.Win.UIElement parentElement = imageElement.Parent;

				//replace image element with button element
				NewMdiTabCloseButton buttonElement = new NewMdiTabCloseButton(parentElement);
				buttonElement.Rect = imageElement.Rect;
				parentElement.ChildElements.Remove(imageElement);
				parentElement.ChildElements.Insert(0, buttonElement);

				//swap the locations of the button element and text element.
				if (parentElement.ChildElements.Count >= 2)
					SwapChildElementsVertically(parentElement, 0);
			}
		}

		public bool BeforeCreateChildElements(Infragistics.Win.UIElement parent)
		{
			return false;
		}

		#endregion
	}

	//New close button UIElement which will close the clicked tab instead of the active tab
	class NewMdiTabCloseButton : Infragistics.Win.UltraWinTabs.TabCloseButtonUIElement
	{
		public NewMdiTabCloseButton(Infragistics.Win.UIElement parent) : base(parent)
		{
		}

		protected override void OnClick()
		{
			MdiTab tab = (MdiTab)GetContext(typeof(MdiTab));

			if (tab.IsFormActive)
				base.OnClick();
			else
				tab.Close();
		}
	}

}
