using System;
using System.Collections.Generic;
using System.Text;

namespace NotesApp.Models
{
    public class Attachment
    {
        public int Id { get; set; }

        // Путь к вложению
        public string FilePath { get; set; } = string.Empty;

        // Внешний ключ для заметки
        public int NoteId { get; set; }
        public Note? Note { get; set; }
    }
}
