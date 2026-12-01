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
    /// Логика взаимодействия для TrashPage.xaml
    /// </summary>
    public partial class TrashPage : Page
    {
        public TrashPage()
        {
            InitializeComponent();
            DataContext = new ApplicationViewModel();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
