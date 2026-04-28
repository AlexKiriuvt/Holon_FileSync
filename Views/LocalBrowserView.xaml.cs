using HolonSFTP.ViewModels;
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

namespace HolonSFTP.Views
{
    /// <summary>
    /// Interaction logic for LocalBrowserView.xaml
    /// </summary>
    public partial class LocalBrowserView : UserControl
    {
        public LocalBrowserView()
        {
            InitializeComponent();
        }

        private void ListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is LocalBroswerViewModel vm)
            {
                vm.MouseDoubleClickCommand.Execute(null);
            }
        }
    }
}
