using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace pract15.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private object _currentView;
        public object CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        private string _pinCode = "";
        public string PinCode
        {
            get => _pinCode;
            set => SetProperty(ref _pinCode, value);
        }

        private string _errorMessage;
        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        private bool _isLoggedIn;
        public bool IsLoggedIn
        {
            get => _isLoggedIn;
            set
            {
                SetProperty(ref _isLoggedIn, value);
                OnPropertyChanged(nameof(IsLoginVisible));
            }
        }

        public bool IsLoginVisible => !IsLoggedIn;

        public ICommand EnterAsManagerCommand { get; }
        public ICommand EnterAsVisitorCommand { get; }
        public ICommand LogoutCommand { get; }

        public MainViewModel()
        {
            EnterAsManagerCommand = new RelayCommand(param => EnterAsManager());
            EnterAsVisitorCommand = new RelayCommand(param => EnterAsVisitor());
            LogoutCommand = new RelayCommand(param => Logout());
        }

        private void EnterAsManager()
        {
            if (PinCode == "1234")
            {
                CurrentView = new ManagerViewModel();
                ErrorMessage = "";
                IsLoggedIn = true;
            }
            else
            {
                ErrorMessage = "Неверный пин-код!";
            }
        }

        private void EnterAsVisitor()
        {
            CurrentView = new VisitorViewModel();
            ErrorMessage = "";
            IsLoggedIn = true;
        }

        private void Logout()
        {
            CurrentView = null;
            PinCode = "";
            ErrorMessage = "";
            IsLoggedIn = false;
        }
    }
}
