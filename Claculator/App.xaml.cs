using Claculator.MVVM.Views;

namespace Claculator;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();

		MainPage = new CalculatorView();
	}
}
