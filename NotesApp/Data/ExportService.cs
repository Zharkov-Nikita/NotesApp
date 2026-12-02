using NotesApp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.Json;

namespace NotesApp.Data
{
    public class ExportService
    {
        public class ExportData
        {
            public List<Group> Groups { get; set; } = new();
            public List<Note> Notes { get; set; } = new();
            public List<Attachment> Attachments { get; set; } = new();
        }

        public static void Export(string zipPath, string password)
        {
            var data = new ExportData();

            using (var db = new ApplicationContext())
            {
                data.Groups = db.Groups.Where(g => g.Id > 0).ToList();
                data.Notes = db.Notes.Where(n => !n.IsDeleted).ToList();

                // Вложения для сохраняемых заметок
                var noteIds = data.Notes.Select(n => n.Id).ToList();
                data.Attachments = db.Attachments.Where(a => noteIds.Contains(a.NoteId)).ToList();
            }

            // Временная папка для сборки архива
            string tempDir = Path.Combine(Path.GetTempPath(), "NotesAppExport");
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, true);
            }
            Directory.CreateDirectory(tempDir);
            Directory.CreateDirectory(Path.Combine(tempDir, "Attachments"));

            // Копируем картинки
            foreach (var attachment in data.Attachments)
            {
                if (File.Exists(attachment.FilePath))
                {
                    string fileName = Path.GetFileName(attachment.FilePath);
                    File.Copy(attachment.FilePath, Path.Combine(tempDir, "Attachments", fileName));
                    attachment.FilePath = fileName;
                }
            }

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles
            };
            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(Path.Combine(tempDir, "data.json"), json);

            if (File.Exists(zipPath))
            {
                File.Delete(zipPath);
            }
            ZipFile.CreateFromDirectory(tempDir, zipPath);

            if (!string.IsNullOrEmpty(password))
            {
                EncryptFile(zipPath, password);
            }

            // Удаляем временную папку
            Directory.Delete(tempDir, true);
        }

        public static void Import(string zipPath, string password)
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "NotesAppImport");
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, true);
            }
            
            try
            {
                if (!string.IsNullOrEmpty(password))
                {
                    // Если пароль задан, расшифровываем копию архива
                    string tempZipPath = Path.Combine(Path.GetTempPath(), "temp_import.zip");
                    File.Copy(zipPath, tempZipPath, true);
                    EncryptFile(tempZipPath, password);
                    ZipFile.ExtractToDirectory(tempZipPath, tempDir);
                    File.Delete(tempZipPath);
                }
                else
                {
                    ZipFile.ExtractToDirectory(zipPath, tempDir);
                }
            }
            catch (Exception)
            {
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, true);
                }
                throw new Exception("Неверный пароль или файл повреждён.");
            }

            string jsonPath = Path.Combine(tempDir, "data.json");
            if (!File.Exists(jsonPath))
            {
                return;
            }

            string json = File.ReadAllText(jsonPath);
            var data = JsonSerializer.Deserialize<ExportData>(json);

            if (data == null)
            {
                return;
            }

            string storageDir = Path.Combine(Path.GetDirectoryName(ApplicationContext.DbPath), "Attachments");
            Directory.CreateDirectory(storageDir);

            using (var db = new ApplicationContext())
            {
                // Словари для связи старых ID (из JSON) с новыми ID (в базе)
                var groupIdMap = new Dictionary<int, int>();
                var noteIdMap = new Dictionary<int, int>();

                foreach (var g in data.Groups)
                {
                    int oldId = g.Id;

                    // Ищем, есть ли уже группа с таким названием в базе
                    var existingGroup = db.Groups.FirstOrDefault(x => x.Name == g.Name);

                    if (existingGroup != null)
                    {
                        groupIdMap[oldId] = existingGroup.Id;
                    }
                    else
                    {
                        var newGroup = new Group { Name = g.Name };
                        db.Groups.Add(newGroup);
                        db.SaveChanges();

                        groupIdMap[oldId] = newGroup.Id;
                    }
                }

                foreach (var n in data.Notes)
                {
                    var newNote = new Note
                    {
                        Title = n.Title ?? "Без названия",
                        Content = n.Content ?? "",
                        CreatedAt = n.CreatedAt,
                        UpdatedAt = n.UpdatedAt,
                        IsDeleted = false,
                        DeletedAt = null
                    };

                    // Привязываем группу, если она есть в словаре
                    if (n.GroupId.HasValue && groupIdMap.ContainsKey(n.GroupId.Value))
                    {
                        newNote.GroupId = groupIdMap[n.GroupId.Value];
                    }

                    db.Notes.Add(newNote);
                    db.SaveChanges();

                    noteIdMap[n.Id] = newNote.Id;
                }

                foreach (var a in data.Attachments)
                {
                    a.Id = 0;
                    a.Note = null;

                    // Меняем старый NoteId на новый
                    if (noteIdMap.ContainsKey(a.NoteId))
                    {
                        a.NoteId = noteIdMap[a.NoteId];
                    }
                    else
                    {
                        continue;
                    }

                    string sourceFile = Path.Combine(tempDir, "Attachments", a.FilePath);

                    if (File.Exists(sourceFile))
                    {
                        string fileName = Path.GetFileName(a.FilePath);
                        string nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                        string ext = Path.GetExtension(fileName);

                        string destFile = Path.Combine(storageDir, fileName);
                        int count = 1;

                        // Ищем свободное имя в папке Storage
                        while (File.Exists(destFile))
                        {
                            destFile = Path.Combine(storageDir, $"{nameWithoutExt} ({count}){ext}");
                            count++;
                        }

                        // Копируем файл под новым именем
                        File.Copy(sourceFile, destFile, true);

                        a.FilePath = destFile;
                        db.Attachments.Add(a);
                    }
                }
                db.SaveChanges();
            }
            Directory.Delete(tempDir, true);
        }

        // Шифрование / дешифрование файла
        public static void EncryptFile(string filePath, string password)
        {
            byte[] bytes = File.ReadAllBytes(filePath);
            byte[] key = Encoding.UTF8.GetBytes(password);

            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[i] = (byte)(bytes[i] ^ key[i % key.Length]);
            }

            File.WriteAllBytes(filePath, bytes);
        }
    }
}
