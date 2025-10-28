using ClientManagementSystem.MVVM.Class;
using ClientManagementSystem.MVVM.Commands;
using ClientManagementSystem.MVVM.View;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace ClientManagementSystem.MVVM.View_Model
{ 
    public class BaseViewModel : INotifyPropertyChanged
    {
        public BaseViewModel()
        {
            OpenAddClientWindowCommand = new RelayCommand(OpenAddClientWindow);
            OpenViewClientWindowCommand = new RelayCommand(OpenViewClientWindow);
           
        }
        public ICommand OpenAddClientWindowCommand { get; }
        public ICommand OpenViewClientWindowCommand { get; }

        private void OpenAddClientWindow()
        {
            AddClientWindow window = new AddClientWindow();
            window.DataContext = new AddClientViewModel();
            window.Show();
        }
        private void OpenViewClientWindow()
        {
            ViewClient window = new ViewClient();
            window.DataContext = new AddClientViewModel();
            window.Show();
        }
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
