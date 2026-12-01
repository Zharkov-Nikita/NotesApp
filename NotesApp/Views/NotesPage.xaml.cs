using NotesApp.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace NotesApp.Views
{
    /// <summary>
    /// Логика взаимодействия для NotesPage.xaml
    /// </summary>
    public partial class NotesPage : Page
    {
        public NotesPage()
        {
            InitializeComponent();
            DataContext = new ApplicationViewModel();
        }

        private void NoteItem_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var vm = DataContext as ApplicationViewModel;
            if (vm != null && vm.OpenNoteCommand.CanExecute(null))
            {
                vm.OpenNoteCommand.Execute(null);
            }
        }
    }
}
