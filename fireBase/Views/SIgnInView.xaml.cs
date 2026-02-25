namespace fireBase.Views;
using fireBase.ViewModals;

public partial class SIgnInView : ContentPage
{
	public SIgnInView()
	{
		InitializeComponent();
		BindingContext = new SignInViewModal();
	}
}