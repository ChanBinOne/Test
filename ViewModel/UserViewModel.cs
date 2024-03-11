using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace WattHourCheck.ViewModel
{
    [ObservableObject]
    public class UserViewModel
    {
        [ObservableProperty]
        private string username;

        [RelayCommand]
        public void ShowMessage()
        {
            MessageBox.Show("I am RelayCommand!");
        }
    }
}
