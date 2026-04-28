using HolonSFTP.Commands;
using HolonSFTP.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace HolonSFTP.ViewModels
{
    public class LocalBroswerViewModel : INotifyPropertyChanged
    {

        public ObservableCollection<FileItem> Files { get; set; } = new();

        private FileItem? _selectedFile = null;
        public FileItem? SelectedFile
        {
            get => _selectedFile;
            set
            {
                _selectedFile = value;
                OnPropertyChanged();
            }
        }

        private string? _currentPath = "";
        public string? CurrentPath
        {
            get => _currentPath;
            set
            {
                _currentPath = value;
                OnPropertyChanged();
            }
        }

        public ICommand MouseDoubleClickCommand { get; }

        public LocalBroswerViewModel()
        {
            LoadDrives();
            MouseDoubleClickCommand = new RelayCommand(MouseDoubleClick);
        }

        public void MouseDoubleClick()
        {
            if (SelectedFile == null) return;

            if (SelectedFile.Name == "<Drives>")
            {
                LoadDrives();
                return;
            }

            if (SelectedFile.IsDirectory || SelectedFile.Name == "..")
                LoadDirectory(SelectedFile.Fullpath);
        }

        public void LoadDirectory(string path)
        {
            Files.Clear();
            CurrentPath = path;
            try
            {
                var parent = Directory.GetParent(path);
                if (parent != null)
                {
                    Files.Add(new FileItem
                    {
                        Name = "..",
                        Fullpath = parent.FullName,
                        IsDirectory = true
                    });
                }
                else
                {
                    Files.Add(new FileItem
                    {
                        Name = "<Drives>",
                        Fullpath = "",
                        IsDirectory = true
                    });
                }

                foreach (var dir in Directory.GetDirectories(path))
                {
                    Files.Add(new FileItem
                    {
                        Name = Path.GetFileName(dir),
                        Fullpath = dir,
                        IsDirectory = true
                    });
                }

                foreach (var file in Directory.GetFiles(path))
                {
                    Files.Add(new FileItem
                    {
                        Name = Path.GetFileName(file),
                        Fullpath = file,
                        IsDirectory = false
                    });
                }
            } catch
            {

            }
        }

        public void LoadDrives()
        {
            Files.Clear();
            CurrentPath = "";
            foreach (var drive in DriveInfo.GetDrives())
            {
                if (!drive.IsReady) continue;

                Files.Add(new FileItem
                {
                    Name = drive.Name,
                    Fullpath = drive.RootDirectory.FullName,
                    IsDirectory = true
                });
            }
            SelectedFile = (Files.Count > 0) ? Files[0] : null;
            Debug.WriteLine(SelectedFile);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
