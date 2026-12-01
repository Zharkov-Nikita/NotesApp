using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;

namespace NotesApp.Models
{
    public class Note
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Для корзины
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }

        // Внешний ключ для группы
        public int? GroupId { get; set; }
        public Group? Group { get; set; }

        // Заметки
        public List<Attachment> Attachments { get; set; } = new();
    }
}
