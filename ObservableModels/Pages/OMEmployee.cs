using CommunityToolkit.Mvvm.ComponentModel;
using EmployeeDetails.Helpers;
using EmployeeDetails.Models;
using EmployeeDetails.ObservableModels.Pages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeDetails.ObservableModels
{
    public partial class OMEmployee : ObservableObject
    {
        [ObservableProperty]
        private int _id;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(FullName))]
        private string _firstName = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(FullName))]
        private string _lastName = string.Empty;

        [ObservableProperty]
        private string _email = string.Empty;

        [ObservableProperty]
        private string _department = string.Empty;

        [ObservableProperty]
        private decimal _salary;

        [ObservableProperty]
        private DateTime _hireDate = DateTime.Now;

        public string FullName => $"{FirstName} {LastName}";

        public OMEmployee()
        {
            HireDate = DateTime.Now;
        }
        //Constructor to create ObservableModel from Model
        public OMEmployee(Employee employee)
        {
            if (employee != null)
            {
                ObjectMapper.MapInto(employee, this);
            }
        }
        // Convert ObservableModel back to Model for Service layer
        public Employee ToModel()
        {
            return ObjectMapper.Map<OMEmployee, Employee>(this);
        }
        // Update this ObservableModel from another
        public void UpdateFrom(OMEmployee source)
        {
            ObjectMapper.MapInto(source, this);
        }
    }

}
