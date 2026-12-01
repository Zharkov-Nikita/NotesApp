using NotesApp.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace NotesApp.ViewModels
{
    public class SettingsViewModel : INotifyPropertyChanged
    {
        private int selectedThemeIndex;
        public int SelectedThemeIndex
        {
            get { return selectedThemeIndex; }
            set
            {
                selectedThemeIndex = value;
                OnPropertyChanged();
            }
        }

        private double fontSize = 14;
        public double FontSize
        {
            get { return fontSize; }
            set
            {
                fontSize = value;
                OnPropertyChanged();
            }
        }

        private string dbPath;
        public string DbPath
        {
            get { return dbPath; }
            set
            {
                dbPath = value;
                OnPropertyChanged();
            }
        }

        public string ExportPassword { get; set; }

        public SettingsViewModel()
        {
            DbPath = ApplicationContext.DbPath;
        }

        private RelayCommand exportCommand;
        public RelayCommand ExportCommand
        {
            get
            {
                return exportCommand ?? (exportCommand = new RelayCommand(obj =>
                {
                    var dialog = new Microsoft.Win32.SaveFileDialog
                    {
                        Filter = "ZIP архив (*.zip)|*.zip",
                        FileName = "NotesBackup.zip"
                    };

                    if (dialog.ShowDialog() == true)
                    {
                        try
                        {
                            ExportService.Export(dialog.FileName);
                            System.Windows.MessageBox.Show("Экспорт успешно завершён!");
                        }
                        catch (Exception ex)
                        {
                            System.Windows.MessageBox.Show("Ошибка экспорта: " + ex.Message);
                        }
                    }
                }));
            }
        }

        private RelayCommand importCommand;
        public RelayCommand ImportCommand
        {
            get
            {
                return importCommand ?? (importCommand = new RelayCommand(obj =>
                {
                    var dialog = new Microsoft.Win32.OpenFileDialog
                    {
                        Filter = "ZIP архив (*.zip)|*.zip"
                    };

                    if (dialog.ShowDialog() == true)
                    {
                        try
                        {
                            ExportService.Import(dialog.FileName);
                            System.Windows.MessageBox.Show("Импорт успешно завершён!");
                        }
                        catch (Exception ex)
                        {
                            System.Windows.MessageBox.Show("Ошибка импорта: " + ex.Message);
                        }
                    }
                }));
            }
        }

        public void SaveSettings()
        {
            // Сохранение настроек
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
            }
        }
    }
}
