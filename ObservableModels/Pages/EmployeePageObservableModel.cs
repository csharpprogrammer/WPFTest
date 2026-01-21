using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeDetails.ObservableModels
{
    public partial class EmployeePageObservableModel : ObservableObject
    {
        [ObservableProperty]
        private bool _showLoading = false;

        [ObservableProperty]
        private ObservableCollection<OMEmployee> _employees = new ObservableCollection<OMEmployee>();

        [ObservableProperty]
        private OMEmployee? _selectedEmployee;

        [ObservableProperty]
        private OMEmployee _editingEmployee = new OMEmployee();

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(FormTitle))]
        private bool _isEditMode = false;

        [ObservableProperty]
        private ObservableCollection<string> _departments = new ObservableCollection<string>
        {
            "",
            "DEV",
            "HR",
            "MANAGER",
            "AI",
            "Finance",
            "Operations"
        };

        public string FormTitle => IsEditMode ? "Edit Employee" : "Add New Employee";

    }
}
