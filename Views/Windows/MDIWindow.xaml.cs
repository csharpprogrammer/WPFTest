using EmployeeDetails.ViewModels.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;


namespace EmployeeDetails.Views.Windows
{
    /// <summary>
    /// Interaction logic for MDIWindow.xaml
    /// </summary>
    public partial class MDIWindow : Window
    {
        public MDIWindow(MDIWindowViewModel viewModel)
        {
            InitializeComponent();
            DataContext =  viewModel;

            // Pass the Frame reference to ViewModel after initialization
            viewModel.SetFrame(MainFrame);
        }
    }
}
