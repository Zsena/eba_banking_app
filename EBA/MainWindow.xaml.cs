using System.Windows;
using EBA.ViewModels;

namespace EBA
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new AccountViewModel();
        }
    }
}
