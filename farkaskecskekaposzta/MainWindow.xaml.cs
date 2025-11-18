using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace farkaskecskekaposzta
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		List<string> part1 = new List<string>()
		{
			"Farkas",
			"Kecske",
			"Káposzta",
			"Gazda"
		};
		List<string> hajo = new List<string>();
		List<string> part2 = new List<string>();
		public MainWindow()
		{
			InitializeComponent();
			LisboxBetöltés();
		}

		public void LisboxBetöltés()
		{
			lb_part1.ClearValue(ItemsControl.ItemsSourceProperty);
			lb_part2.ClearValue(ItemsControl.ItemsSourceProperty);
			lb_part1.ItemsSource = part1;
			lb_part2.ItemsSource = part2;
		}

		private void bt_mozgat_Click(object sender, RoutedEventArgs e)
		{
			if (part1.Contains("Gazda") && part1.Count > 0)
			{
				if (lb_part1.SelectedItems.Contains("Gazda") && lb_part1.SelectedItems.Count < 3)
				{
					List<string> selectedItems = lb_part1.SelectedItems.Cast<string>().ToList();
					foreach (var item in selectedItems)
					{
						part1.Remove(item);
						hajo.Add(item);
					}
					if (part1.Contains("Kecske") && part1.Contains("Farkas") && !part1.Contains("Gazda"))
					{
						MessageBox.Show("A farkas megenné a kecskét");
						List<string> temp = hajo.ToList();
						foreach (var item in temp)
						{
							hajo.Remove(item);
							part1.Add(item);
						}
					}
					else if (part1.Contains("Kecske") && part1.Contains("Káposzta") && !part1.Contains("Gazda"))
					{
						MessageBox.Show("A kecske megenné a káposztát");
						List<string> temp = hajo.ToList();
						foreach (var item in temp)
						{
							hajo.Remove(item);
							part1.Add(item);
						}
					}
					else
					{
						List<string> temp = hajo.ToList();
						foreach (var item in temp)
						{
							hajo.Remove(item);
							part2.Add(item);
						}
					}
					LisboxBetöltés();
				}
				else
				{
					MessageBox.Show("Maximum ketten lehetnek a hajón és az egyiküknek a gazdának kell lennie!");
				}
			}
			else if (part2.Contains("Gazda") && part2.Count > 0)
			{
				if (lb_part2.SelectedItems.Contains("Gazda") && lb_part2.SelectedItems.Count < 3)
				{
					List<string> selectedItems = lb_part2.SelectedItems.Cast<string>().ToList();
					foreach (var item in selectedItems)
					{
						part2.Remove(item);
						hajo.Add(item);
					}
					if (part2.Contains("Kecske") && part2.Contains("Farkas") && !part2.Contains("Gazda"))
					{
						MessageBox.Show("A farkas megenné a kecskét");
						List<string> temp = hajo.ToList();
						foreach (var item in temp)
						{
							hajo.Remove(item);
							part2.Add(item);
						}
					}
					else if (part2.Contains("Kecske") && part2.Contains("Káposzta") && !part2.Contains("Gazda"))
					{
						MessageBox.Show("A kecske megenné a káposztát");
						List<string> temp = hajo.ToList();
						foreach (var item in temp)
						{
							hajo.Remove(item);
							part2.Add(item);
						}
					}
					else
					{
						List<string> temp = hajo.ToList();
						foreach (var item in temp)
						{
							hajo.Remove(item);
							part1.Add(item);
						}
					}
					LisboxBetöltés();
				}
				else
				{
					MessageBox.Show("Maximum ketten lehetnek a hajón és az egyiküknek a gazdának kell lennie!");
				}
			}
			if (part2.Contains("Gazda") && part2.Contains("Kecske") && part2.Contains("Káposzta") && part2.Contains("Farkas"))
			{
				MessageBox.Show("Gratulálunk nyertél!");
				win.Close();
			}
		}
	}
}