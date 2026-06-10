namespace TreeViewsAndValuesConverter.Directory.Data
{
    public class DirectoryItem
    {
        /// <summary>
        /// The type of this item (Drive, File, or Folder)
        /// </summary>

        public DirectoryItemType Type { get; set; }
        /// <summary> the absolute path of the file or folder </summary>
        /// 
        public string FullPath { get; set; }
        /// <summary> the name of the file or folder </summary>
        public string Name { get { return this.Type == DirectoryItemType.Drive ?DirectoryStructure.GetFileFolderName(FullPath) :  DirectoryStructure.GetFileFolderName(this.FullPath); } }
    }
}
