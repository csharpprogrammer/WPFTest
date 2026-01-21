using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using CommunityToolkit.Mvvm.Input;
using EmployeeDetails.Helpers;
using EmployeeDetails.ObservableModels;
using EmployeeDetails.Services;
using EmployeeDetails.Views.Pages;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeDetails.ViewModels.Windows
{
    public partial class MDIWindowViewModel : MainWindowObservableModel
    {
        private readonly IServiceProvider _serviceProvider;
        private Frame _mainFrame;

        public MDIWindowViewModel(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public void SetFrame(Frame frame)
        {
            _mainFrame = frame;
        }

        [RelayCommand]
        private void LoadEmployee()
        {
            ShowLoading = true;
            var employeePage = _serviceProvider.GetRequiredService<EmployeePage>();
            _mainFrame?.Navigate(employeePage);
            ShowLoading = false;
        }

        [RelayCommand]
        private void LoadVehicle()
        {
            ShowLoading = true;
            var vehiclePage = _serviceProvider.GetRequiredService<VehiclePage>();
            _mainFrame?.Navigate(vehiclePage);
            ShowLoading = false;
        }
    }
}
