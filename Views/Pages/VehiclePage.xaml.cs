using EmployeeDetails.ViewModels.Pages;
using System.Windows.Controls;


namespace EmployeeDetails.Views.Pages
{
    /// <summary>
    /// Interaction logic for VehiclePage.xaml
    /// </summary>
    public partial class VehiclePage : Page
    {
        public VehiclePage(VehicleViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
