using Microsoft.EntityFrameworkCore;
using NotesApp.Data;
using NotesApp.Models;
using NotesApp.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;

namespace NotesApp.ViewModels
{
    public class ApplicationViewModel : INotifyPropertyChanged
    {
        private Note selectedNote;
        private Note selectedTrashNote;
        private Group selectedGroup;
        private string newGroupName;
        private string searchText;
        private Group selectedFilterGroup;
        private bool isGroupsChanged = false;

        public ObservableCollection<Note> Notes { get; set; }
        public ObservableCollection<Group> Groups { get; set; }
        public ObservableCollection<Note> TrashNotes { get; set; } = new();
        public ObservableCollection<Group> FilterGroups { get; set; } = new();
        public ObservableCollection<Group> EditableGroups { get; set; } = new();

        public Note SelectedNote
        {
            get { return selectedNote; }
            set
            {
                selectedNote = value;
                OnPropertyChanged("SelectedNote");
            }
        }

        public Note SelectedTrashNote
        {
            get { return selectedTrashNote; }
            set
            {
                selectedTrashNote = value;
                OnPropertyChanged("SelectedTrashNote");
            }
        }

        public Group SelectedGroup
        {
            get { return selectedGroup; }
            set
            {
                selectedGroup = value;
                OnPropertyChanged("SelectedGroup");
            }
        }

        public string NewGroupName
        {
            get { return newGroupName; }
            set
            {
                newGroupName = value;
                OnPropertyChanged("NewGroupName");
            }
        }

        public string SearchText
        {
            get { return searchText; }
            set
            {
                searchText = value;
                OnPropertyChanged("SearchText");
                LoadNotes(); // Перезагрузка при поиске
            }
        }

        public Group SelectedFilterGroup
        {
            get { return selectedFilterGroup; }
            set
            {
                selectedFilterGroup = value;
                OnPropertyChanged("SelectedFilterGroup");
                LoadNotes(); // Перезагрузка
            }
        }

        public bool IsGroupsChanged
        {
            get { return isGroupsChanged; }
            set
            {
                isGroupsChanged = value;
                // Перепроверить условие CanExecute у всех команд
                CommandManager.InvalidateRequerySuggested();
            }
        }

        // Команда добавления нового объекта
        private RelayCommand addNoteCommand;
        public RelayCommand AddNoteCommand
        {
            get
            {
                return addNoteCommand ?? (addNoteCommand = new RelayCommand(obj =>
                {
                    Note newNote = new Note { Title = "Новая заметка", Content = "" };

                    using (var db = new ApplicationContext())
                    {
                        db.Notes.Add(newNote);
                        db.SaveChanges();
                    }

                    var mainWindow = System.Windows.Application.Current.MainWindow as MainWindow;
                    mainWindow?.MainFrame.Navigate(new NotePage(newNote));
                }));
            }
        }

        private RelayCommand openSettingsCommand;
        public RelayCommand OpenSettingsCommand
        {
            get
            {
                return openSettingsCommand ?? (openSettingsCommand = new RelayCommand(obj =>
                {
                    var settingsWindow = new SettingsWindow();
                    settingsWindow.Owner = System.Windows.Application.Current.MainWindow;
                    settingsWindow.ShowDialog();
                    LoadData();
                }));
            }
        }

        private RelayCommand openTrashCommand;
        public RelayCommand OpenTrashCommand
        {
            get
            {
                return openTrashCommand ?? (openTrashCommand = new RelayCommand(obj =>
                {
                    var mainWindow = System.Windows.Application.Current.MainWindow as MainWindow;
                    mainWindow?.MainFrame.Navigate(new TrashPage());
                }));
            }
        }

        private RelayCommand openNoteCommand;
        public RelayCommand OpenNoteCommand
        {
            get
            {
                return openNoteCommand ?? (openNoteCommand = new RelayCommand(obj =>
                {
                    if (SelectedNote != null)
                    {
                        // Переходим на страницу заметки (Frame берём из MainWindow)
                        var mainWindow = System.Windows.Application.Current.MainWindow as MainWindow;
                        mainWindow.MainFrame.Navigate(new NotePage(SelectedNote));
                    }
                }));
            }
        }

        private RelayCommand restoreNoteCommand;
        public RelayCommand RestoreNoteCommand
        {
            get
            {
                return restoreNoteCommand ?? (restoreNoteCommand = new RelayCommand(obj =>
                {
                    if (SelectedTrashNote == null) return;

                    using (var db = new ApplicationContext())
                    {
                        var note = db.Notes.Find(SelectedTrashNote.Id);
                        if (note != null)
                        {
                            note.IsDeleted = false;
                            note.DeletedAt = null;
                            db.SaveChanges();
                        }
                    }
                    LoadData(); // Обновляем списки
                }));
            }
        }

        private RelayCommand clearTrashCommand;
        public RelayCommand ClearTrashCommand
        {
            get
            {
                return clearTrashCommand ?? (clearTrashCommand = new RelayCommand(obj =>
                {
                    using (var db = new ApplicationContext())
                    {
                        // Находим все удалённые и стираем их навсегда
                        var deleted = db.Notes.Where(n => n.IsDeleted).ToList();
                        db.Notes.RemoveRange(deleted);
                        db.SaveChanges();
                    }
                    LoadData();
                }));
            }
        }

        private RelayCommand openGroupsCommand;
        public RelayCommand OpenGroupsCommand
        {
            get
            {
                return openGroupsCommand ?? (openGroupsCommand = new RelayCommand(obj =>
                {
                    EditableGroups.Clear();
                    foreach (var g in Groups)
                    {
                        EditableGroups.Add(new Group { Id = g.Id, Name = g.Name });
                    }

                    var mainWindow = System.Windows.Application.Current.MainWindow as MainWindow;
                    var page = new GroupsPage();
                    page.DataContext = this;
                    mainWindow?.MainFrame.Navigate(page);
                }));
            }
        }

        private RelayCommand addGroupCommand;
        public RelayCommand AddGroupCommand
        {
            get
            {
                return addGroupCommand ?? (addGroupCommand = new RelayCommand(obj =>
                {
                    if (string.IsNullOrWhiteSpace(NewGroupName))
                    {
                        return;
                    }

                    using (var db = new ApplicationContext())
                    {
                        if (db.Groups.Any(g => g.Name == NewGroupName))
                        {
                            System.Windows.MessageBox.Show("Группа с таким названием уже существует.");
                            return;
                        }

                        var group = new Group { Name = NewGroupName };
                        db.Groups.Add(group);
                        db.SaveChanges();
                    }

                    NewGroupName = "";
                    LoadData(); // Обновляем список
                }));
            }
        }

        private RelayCommand deleteGroupCommand;
        public RelayCommand DeleteGroupCommand
        {
            get
            {
                return deleteGroupCommand ?? (deleteGroupCommand = new RelayCommand(obj =>
                {
                    if (SelectedGroup == null)
                    {
                        return;
                    }

                    using (var db = new ApplicationContext())
                    {
                        var group = db.Groups.Find(SelectedGroup.Id);
                        if (group != null)
                        {
                            var notesInGroup = db.Notes.Where(n => n.GroupId == group.Id).ToList();

                            foreach (var note in notesInGroup)
                            {
                                note.GroupId = null;
                            }

                            db.Groups.Remove(group);
                            db.SaveChanges();
                        }
                    }

                    LoadData(); // Обновляем список
                }));
            }
        }

        private RelayCommand saveGroupsCommand;
        public RelayCommand SaveGroupsCommand
        {
            get
            {
                // Передаём вторым параметром метод проверки: можно ли выполнить команду
                return saveGroupsCommand ?? (saveGroupsCommand = new RelayCommand(
                    obj =>
                    {
                        using (var db = new ApplicationContext())
                        {
                            foreach (var g in EditableGroups)
                            {
                                if (db.Groups.Any(x => x.Name == g.Name && x.Id != g.Id))
                                {
                                    System.Windows.MessageBox.Show("Группа с таким названием уже существует.");
                                    return;
                                }
                            }

                            foreach (var g in EditableGroups)
                            {
                                var dbGroup = db.Groups.Find(g.Id);
                                if (dbGroup != null)
                                {
                                    dbGroup.Name = g.Name;
                                }
                            }
                            db.SaveChanges();
                        }

                        isGroupsChanged = false;
                        CommandManager.InvalidateRequerySuggested(); // Обновляем состояние кнопки
                        LoadData();
                    },
                    obj => isGroupsChanged // Кнопка активна только если есть изменения
                ));
            }
        }

        public ApplicationViewModel()
        {
            Notes = new ObservableCollection<Note>();
            Groups = new ObservableCollection<Group>();

            // Инициализация БД при запуске
            using (var db = new ApplicationContext())
            {
                db.Database.EnsureCreated();
            }

            LoadData();
        }

        private void LoadData()
        {
            using (var db = new ApplicationContext())
            {
                // Группы
                Groups.Clear();
                foreach (var g in db.Groups.ToList())
                {
                    Groups.Add(g);
                }

                // Заметки
                LoadNotes();

                // Корзина
                TrashNotes.Clear();
                foreach (var n in db.Notes.Where(n => n.IsDeleted).ToList())
                {
                    TrashNotes.Add(n);
                }

                FilterGroups.Clear();
                FilterGroups.Add(new Group { Id = -1, Name = "Все" });
                FilterGroups.Add(new Group { Id = 0, Name = "Без группы" });
                foreach (var g in db.Groups.ToList())
                {
                    FilterGroups.Add(g);
                }
                SelectedFilterGroup = FilterGroups[0];
            }
        }

        private void LoadNotes()
        {
            using (var db = new ApplicationContext())
            {
                Notes.Clear();
                var query = db.Notes.Where(n => !n.IsDeleted);

                if (!string.IsNullOrWhiteSpace(SearchText))
                {
                    string searchLower = SearchText.ToLower();
                    query = query.ToList().Where(n => n.Title.ToLower().Contains(searchLower) ||
                                                 n.Content.ToLower().Contains(searchLower)).AsQueryable();
                }

                // Фильтрация по группе
                if (SelectedFilterGroup != null)
                {
                    if (SelectedFilterGroup.Id == 0)
                    {
                        query = query.Where(n => n.GroupId == null);
                    }
                    else if (SelectedFilterGroup.Id > 0)
                    {
                        query = query.Where(n => n.GroupId == SelectedFilterGroup.Id);
                    }
                }

                foreach (var n in query.ToList())
                {
                    Notes.Add(n);
                }
            }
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
