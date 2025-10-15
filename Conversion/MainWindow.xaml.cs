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






namespace Conversios
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            double angleRad = double.Parse(tbAngleRad.Text);
            double angleMilliRad = angleRad / 1000;
            tbResultMad.Content = Math.Round(angleMilliRad, 2);
            double angleKiloRad = angleRad * 1000;
            tbResultKad.Content = Math.Round(angleKiloRad, 2);
            double angleGrad = 180.0 / Math.PI * angleRad;
            tbResultGad.Content = Math.Round(angleGrad, 2);
        }

    }
}
