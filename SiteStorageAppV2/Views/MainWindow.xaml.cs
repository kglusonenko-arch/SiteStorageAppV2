using System.Windows;
using SiteStorageAppV2.Models;
using SiteStorageAppV2.ViewModels;

namespace SiteStorageAppV2.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow(User user)
        {
            InitializeComponent();
            DataContext = new MainViewModel(user);
        }
    }
}