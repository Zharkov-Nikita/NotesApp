using NotesApp.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace NotesApp.ViewModels
{
    public class SettingsViewModel : INotifyPropertyChanged
    {
        private string selectedTheme;
        private string selectedFontSize;
        private string dbPath;
        private string exportPassword;

        public System.Collections.ObjectModel.ObservableCollection<string> Themes { get; set; }
        public System.Collections.ObjectModel.ObservableCollection<string> FontSizes { get; set; }

        public string SelectedTheme
        {
            get { return selectedTheme; }
            set
            {
                selectedTheme = value;
                OnPropertyChanged();
            }
        }

        public string SelectedFontSize
        {
            get { return selectedFontSize; }
            set
            {
                selectedFontSize = value;
                OnPropertyChanged();
            }
        }

        public string DbPath
        {
            get { return dbPath; }
            set
            {
                dbPath = value;
                OnPropertyChanged();
            }
        }

        public string ExportPassword
        {
            get { return exportPassword; }
            set
            {
                exportPassword = value;
                OnPropertyChanged();
            }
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
                            ExportService.Export(dialog.FileName, ExportPassword);
                            MessageBox.Show("Экспорт успешно завершён!");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Ошибка экспорта: " + ex.Message);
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
                            ExportService.Import(dialog.FileName, ExportPassword);
                            MessageBox.Show("Импорт успешно завершён!");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Ошибка импорта: " + ex.Message);
                        }
                    }
                }));
            }
        }

        private RelayCommand saveSettingsCommand;
        public RelayCommand SaveSettingsCommand
        {
            get
            {
                return saveSettingsCommand ?? (saveSettingsCommand = new RelayCommand(obj =>
                {
                    if (!string.IsNullOrEmpty(SelectedFontSize))
                    {
                        double size = double.Parse(SelectedFontSize);
                        Application.Current.Resources["GlobalFontSize"] = size;

                        Properties.Settings.Default.AppFontSize = size;
                        Properties.Settings.Default.Save();
                    }

                    if (SelectedTheme == "Тёмная")
                    {
                        var darkTheme = new ResourceDictionary { Source = new Uri("DarkTheme.xaml", UriKind.Relative) };
                        Application.Current.Resources.MergedDictionaries[0] = darkTheme;
                    }
                    else
                    {
                        var lightTheme = new ResourceDictionary { Source = new Uri("LightTheme.xaml", UriKind.Relative) };
                        Application.Current.Resources.MergedDictionaries[0] = lightTheme;
                    }

                    Properties.Settings.Default.AppTheme = SelectedTheme;
                    Properties.Settings.Default.Save();

                    // Закрываем окно
                    var window = Application.Current.Windows.OfType<Window>().SingleOrDefault(w => w.DataContext == this);
                    if (window != null)
                    {
                        window.Close();
                    }
                }));
            }
        }

        public SettingsViewModel()
        {
            DbPath = ApplicationContext.DbPath;
            FontSizes = new System.Collections.ObjectModel.ObservableCollection<string> { "12", "14", "16" };
            double savedSize = Properties.Settings.Default.AppFontSize;
            SelectedFontSize = savedSize.ToString();
            Themes = new System.Collections.ObjectModel.ObservableCollection<string> { "Светлая", "Тёмная" };
            SelectedTheme = Properties.Settings.Default.AppTheme;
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
