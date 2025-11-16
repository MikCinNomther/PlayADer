using System.Formats.Asn1;
using System.Globalization;
using System.Runtime.CompilerServices;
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

namespace PlayADer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public class DoubleToThicknessConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length == 2 && values[0] is double left && values[1] is double top)
        {
            return new Thickness(left, top, 0, 0);
        }
        return new Thickness(0);
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
public partial class MainWindow : Window
    {
        static public MainWindow Class = null;
        public MainWindow()
        {
            Class = this;
            InitializeComponent();
        }

        //<summary>
        //傳入對應的類
        //</summary>
        public static void Into(Type PageClass)
        {
            object instance = Activator.CreateInstance(PageClass);
            MainWindow.Class.Box.Content = (Page)instance;
        }

        private void NCR_Click(object sender, RoutedEventArgs e)
        {
            Into(typeof(Levels.L1));
        }
    }
}