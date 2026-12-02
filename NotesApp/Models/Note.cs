using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net.Mail;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

namespace NotesApp.Models
{
    public class Note : INotifyPropertyChanged
    {
        private string title = string.Empty;
        private string content = string.Empty;
        private int? groupId;
        public int Id { get; set; }
        public string Title
        {
            get { return title; }
            set
            {
                title = value;
                OnPropertyChanged();
            }
        }

        public string Content
        {
            get { return content; }
            set
            {
                content = value;
                OnPropertyChanged();
            }
        }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Для корзины
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }

        // Внешний ключ для группы
        public int? GroupId
        {
            get { return groupId; }
            set
            {
                groupId = value;
                OnPropertyChanged();
            }
        }
        public Group? Group { get; set; }

        // Заметки
        public List<Attachment> Attachments { get; set; } = new();

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}
