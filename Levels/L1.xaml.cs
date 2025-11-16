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
    /// L1.xaml 的交互逻辑
    /// </summary>
    public partial class L1 : Page
    {
        public L1()
        {
            InitializeComponent();
        }
        string dText = "25";
        private void Clier_Click(object sender, RoutedEventArgs e)
        {
            Jindu.Text = $"进度：{dText}%";
            try
            {
                JinduBar.Value = double.Parse(dText);
            }
            catch { }
            if(dText == "25")
            {
                dText = "50";
                return;
            }
            if (dText == "50")
            {
                dText = "95";
                return;
            }
            if(dText == "95")
            {
                dText = "99.5";
                return;
            }
            dText = dText.Replace("5","95");
        }

        private void B1_Click(object sender, RoutedEventArgs e)
        {
            Telp.Text += "1";
        }

        private void B2_Click(object sender, RoutedEventArgs e)
        {
            Telp.Text += "2";
        }

        private void B3_Click(object sender, RoutedEventArgs e)
        {
            Telp.Text += "3";
        }

        private void B4_Click(object sender, RoutedEventArgs e)
        {
            Telp.Text += "4";
        }

        private void B5_Click(object sender, RoutedEventArgs e)
        {
            Telp.Text += "5";
        }

        private void B6_Click(object sender, RoutedEventArgs e)
        {
            Telp.Text += "6";
        }

        private void B7_Click(object sender, RoutedEventArgs e)
        {
            Telp.Text += "7";
        }

        private void B8_Click(object sender, RoutedEventArgs e)
        {
            Telp.Text += "8";
        }

        private void B9_Click(object sender, RoutedEventArgs e)
        {
            Telp.Text += "9";
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if(Telp.Text.Length >= 1)
            {
                Telp.Text = Telp.Text.Substring(0, Telp.Text.Length - 1);
            }
        }

        private void B0_Click(object sender, RoutedEventArgs e)
        {
            Telp.Text += "0";
        }

        private void Topto_Click(object sender, RoutedEventArgs e)
        {
            if(Telp.Text == "12315")
            {
                MessageBox.Show("你过关啦！");
                MainWindow.Into(typeof(L2));
            }
        }
    }
}
