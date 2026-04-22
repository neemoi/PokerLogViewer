using PokerLogViewer.ViewModels;
using System.Windows;
namespace PokerLogViewer.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}