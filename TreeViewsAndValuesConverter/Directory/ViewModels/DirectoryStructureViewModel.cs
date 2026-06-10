using System.Collections.ObjectModel;
using TreeViewsAndValuesConverter.Directory.Data;

namespace TreeViewsAndValuesConverter.Directory.ViewModels
{
    public class DirectoryStructureViewModel : BaseViewModel
    {
        public ObservableCollection<DirectoryItemViewModel> Items { get; set; }

        public DirectoryStructureViewModel() {
        var children = DirectoryStructure.GetLogicalDrives();

            this.Items = new ObservableCollection<DirectoryItemViewModel>
                    (children.Select(drive => new DirectoryItemViewModel(drive.FullPath, DirectoryItemType.Drive)));

    }


    }
}
