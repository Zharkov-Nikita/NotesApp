using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace NotesApp.Data
{
    public class FileService
    {
        // Очистка папки от вложений, которых нет в БД
        public static void CleanupAttachments()
        {
            string attachmentsDir = Path.Combine(Path.GetDirectoryName(ApplicationContext.DbPath), "Attachments");

            if (!Directory.Exists(attachmentsDir))
            {
                return;
            }

            List<string> dbFiles = new List<string>();
            using (var db = new ApplicationContext())
            {
                dbFiles = db.Attachments.Select(a => a.FilePath).ToList();
            }

            foreach (var file in Directory.GetFiles(attachmentsDir))
            {
                if (!dbFiles.Contains(file))
                {
                    try
                    {
                        File.Delete(file);
                    }
                    catch { }
                }
            }
        }
    }
}
