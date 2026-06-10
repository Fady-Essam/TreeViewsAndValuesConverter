using System.IO;
using System.Windows.Controls;
using TreeViewsAndValuesConverter.Directory.Data;
using System.Collections.Generic;
using System.Linq;
namespace TreeViewsAndValuesConverter.Directory

{
    public class DirectoryStructure
    {
        public static List<DirectoryItem> GetLogicalDrives()
        {
            return System.IO.Directory.GetLogicalDrives().Select(drive => 
                                new DirectoryItem { FullPath = drive, Type = DirectoryItemType.Drive }).ToList();
        }
        /// <summary>
        /// Gets the directory top level contents
        /// </summary>
        /// <param name="fullPath"> full path to the directory</param>
        /// <returns></returns>
        public static List<DirectoryItem> GetDirectoryContents(string fullPath)
        {
            List<DirectoryItem> items = new List<DirectoryItem>();

            #region Get Folders


            // Try to get directories from the path
            try
            {
                var dirs = System.IO.Directory.GetDirectories(fullPath);
                if (dirs.Length > 0)
                    items.AddRange(dirs.Select(dir =>
                                new DirectoryItem { FullPath = dir, Type=DirectoryItemType.Folder}));
            }
            catch
            {
            }

            #endregion

            #region Get Files


            // Try to get files from the path
            try
            {
                var fs = System.IO.Directory.GetFiles(fullPath);
                if (fs.Length > 0)
                    items.AddRange(fs.Select(file => new DirectoryItem { FullPath = file, Type = DirectoryItemType.File} ));
            }
            catch
            {
            }

            return items;
            #endregion
        }
        #region Helper
        /// <summary>
        /// Find the file or folder name from a full path
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static string GetFileFolderName(string path)
        {
            // return empty if we have no path
            if (string.IsNullOrEmpty(path))
                return string.Empty;

            // Normalize the path separators to backslashes
            var normalizedPath = path.Replace('/', '\\');

            // Find the last index of the backslash
            var lastIndex = normalizedPath.LastIndexOf('\\');

            // If there are no backslashes, return the original path
            if (lastIndex <= 0)
                return path;

            // Return the substring after the last backslash
            return path.Substring(lastIndex + 1);

        }
        #endregion
    }
}
