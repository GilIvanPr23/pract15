using System.Windows;
using System.Windows.Controls;

namespace pract15.Views
{
    public partial class ManagerView : UserControl
    {
        public ManagerView()
        {
            InitializeComponent();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Application.Current.MainWindow as MainWindow;
            if (mainWindow?.DataContext is ViewModels.MainViewModel mainVM)
            {
                mainVM.LogoutCommand.Execute(null);
            }
        }
    }
}