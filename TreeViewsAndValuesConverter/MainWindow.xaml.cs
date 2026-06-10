using System.Windows;
using System.Windows.Controls;
using TreeViewsAndValuesConverter.Directory.ViewModels;

namespace TreeViewsAndValuesConverter
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            this.DataContext = new DirectoryStructureViewModel();
            //var item1 = d.Items[0];

            //d.Items[0].ExpandCommand.Execute(null);

        }
    }
}