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

namespace sw_templator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            double widther = gdMainWindowTopBorder.RowDefinitions[0].ActualHeight;
            double highter = gdMainWindowTopBorder.ColumnDefinitions[0].ActualWidth;
            Rectangle recz =  new Rectangle
            {
                
                Fill = Brushes.Red
            };

            Grid.SetRow(recz, 0);
            Grid.SetColumnSpan(recz, gdMainWindowTopBorder.ColumnDefinitions.Count);
            gdMainWindowTopBorder.Children.Add(recz);
            
            
        }
    }
}