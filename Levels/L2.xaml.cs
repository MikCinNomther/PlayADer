using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PlayADer.Levels
{
    /// <summary>
    /// L2.xaml 的交互逻辑
    /// </summary>
    public partial class L2 : Page
    {
        public L2()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("怎么这么简单的题目都错啊~","错啦",MessageBoxButton.OK,MessageBoxImage.Error);
        }

        private void Right_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Into(typeof(L3));
        }
    }
}
