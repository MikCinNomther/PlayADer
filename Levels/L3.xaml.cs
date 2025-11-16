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
    /// L3.xaml 的交互逻辑
    /// </summary>
    public partial class L3 : Page
    {
        public L3()
        {
            InitializeComponent();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if(((TextBlock)sender).Text == string.Empty)
            {
                MessageBox.Show("这成功地证明了你的视力...");
                MainWindow.Into(typeof(L4));
            }
        }
    }
}
