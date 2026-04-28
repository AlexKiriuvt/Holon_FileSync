using HolonSFTP.ViewModels;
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

namespace HolonSFTP
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly LocalBroswerViewModel _localBrowserViewModel;
        private readonly RemoteBrowserViewModel _remoteBrowserViewModel;

        public MainWindow()
        {
            InitializeComponent();

            _localBrowserViewModel = new LocalBroswerViewModel();
            _remoteBrowserViewModel = new RemoteBrowserViewModel();

            LocalBrowserViewItem.DataContext = _localBrowserViewModel;
            RemoteBrowserViewItem.DataContext = _remoteBrowserViewModel;
        }
    }
}