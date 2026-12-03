using Microsoft.Win32;
using NotesApp.Data;
using NotesApp.Models;
using NotesApp.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;

namespace NotesApp.ViewModels
{
    public class NoteViewModel : INotifyPropertyChanged
    {
        private bool isNoteChanged = false;
        public Note Note { get; set; }
        public ObservableCollection<Attachment> Attachments { get; set; }
        public ObservableCollection<Group> Groups { get; set; }
        private Group selectedGroup;

        public Group SelectedGroup
        {
            get { return selectedGroup; }
            set
            {
                selectedGroup = value;

                if (selectedGroup != null && selectedGroup.Id == 0)
                {
                    Note.GroupId = null;
                }
                else
                {
                    Note.GroupId = selectedGroup?.Id;
                }

                OnPropertyChanged(nameof(SelectedGroup));
            }
        }

        public bool IsNoteChanged
        {
            get { return isNoteChanged; }
            set
            {
                isNoteChanged = value;
                // Перепроверить условие CanExecute у всех команд
                CommandManager.InvalidateRequerySuggested();
            }
        }

        private RelayCommand addImageCommand;
        public RelayCommand AddImageCommand
        {
            get
            {
                return addImageCommand ?? (addImageCommand = new RelayCommand(obj =>
                {
                    OpenFileDialog dialog = new OpenFileDialog();
                    dialog.Filter = "Изображения|*.jpg;*.png";

                    if (dialog.ShowDialog() == true)
                    {
                        string attachmentsDir = Path.Combine(Path.GetDirectoryName(ApplicationContext.DbPath), "Attachments");
                        Directory.CreateDirectory(attachmentsDir);

                        // Генерация уникального имени, чтобы не перезаписать другие картинки
                        string fileName = "Attachment " + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss-fff") + Path.GetExtension(dialog.FileName);
                        string destPath = Path.Combine(attachmentsDir, fileName);
                        File.Copy(dialog.FileName, destPath);

                        var attachment = new Attachment { NoteId = Note.Id, FilePath = destPath };
                        using (var db = new ApplicationContext())
                        {
                            db.Attachments.Add(attachment);
                            db.SaveChanges();
                        }

                        Attachments.Add(attachment);
                    }
                }));
            }
        }

        private RelayCommand deleteImageCommand;
        public RelayCommand DeleteImageCommand
        {
            get
            {
                return deleteImageCommand ?? (deleteImageCommand = new RelayCommand(obj =>
                {
                    var attachment = obj as Attachment;
                    if (attachment != null)
                    {
                        Attachments.Remove(attachment);
                        using (var db = new ApplicationContext())
                        {
                            var item = db.Attachments.Find(attachment.Id);
                            if (item != null)
                            {
                                db.Attachments.Remove(item);
                                db.SaveChanges();
                            }
                        }

                        if (File.Exists(attachment.FilePath))
                        {
                            try
                            {
                                File.Delete(attachment.FilePath);
                            }
                            catch { }
                        }
                    }
                }));
            }
        }

        private RelayCommand saveNoteCommand;
        public RelayCommand SaveNoteCommand
        {
            get
            {
                // Передаём вторым параметром метод проверки: можно ли выполнить команду
                return saveNoteCommand ?? (saveNoteCommand = new RelayCommand(
                    obj =>
                    {
                        using (var db = new ApplicationContext())
                        {
                            Note.UpdatedAt = DateTime.Now;
                            db.Notes.Update(Note);
                            db.SaveChanges();
                        }
                        IsNoteChanged = false;
                    },
                    obj => IsNoteChanged // Кнопка активна только если есть изменения
                ));
            }
        }

        private RelayCommand deleteNoteCommand;
        public RelayCommand DeleteNoteCommand
        {
            get
            {
                return deleteNoteCommand ?? (deleteNoteCommand = new RelayCommand(obj =>
                {
                    using (var db = new ApplicationContext())
                    {
                        var note = db.Notes.Find(Note.Id);
                        if (note != null)
                        {
                            note.IsDeleted = true;
                            note.DeletedAt = DateTime.Now;
                            db.SaveChanges();
                        }
                    }

                    var mainWindow = System.Windows.Application.Current.MainWindow as MainWindow;
                    if (mainWindow != null)
                    {
                        mainWindow.MainFrame.Navigate(new NotesPage());
                    }
                }));
            }
        }

        public NoteViewModel(Note note)
        {
            Note = note;
            Attachments = new ObservableCollection<Attachment>();
            Groups = new ObservableCollection<Group>();

            using (var db = new ApplicationContext())
            {
                var list = db.Attachments.Where(a => a.NoteId == Note.Id).ToList();
                foreach (var a in list)
                {
                    Attachments.Add(a);
                }

                foreach (var g in db.Groups.ToList())
                {
                    Groups.Add(g);
                }
                Groups.Insert(0, new Group { Id = 0, Name = "Без группы" });
            }

            if (Note.GroupId == null || Note.GroupId == 0)
            {
                SelectedGroup = Groups[0];
            }
            else
            {
                SelectedGroup = Groups.FirstOrDefault(g => g.Id == Note.GroupId);
            }

            // Подписываемся на изменение свойств, чтобы включать кнопку "Сохранить"
            Note.PropertyChanged += (s, e) => { IsNoteChanged = true; };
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
