using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeDetails.ObservableModels
{
    public partial class MainWindowObservableModel : ObservableObject
    {
        [ObservableProperty]
        private bool _showLoading = false;

    }
}
