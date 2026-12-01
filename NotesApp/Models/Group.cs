using System;
using System.Collections.Generic;
using System.Text;

namespace NotesApp.Models
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Заметки
        public List<Note> Notes { get; set; } = new();
    }
}
