using System;
using System.IO;
using System.Linq;
using System.Web;

namespace AyfaCare.Web.Infrastructure
{
    /// <summary>
    /// Saves doctor profile photos. Only small JPG/PNG files are accepted and every file gets a
    /// random name, so uploads cannot overwrite each other or be executed as scripts.
    /// </summary>
    public static class PhotoStorage
    {
        public const string Folder = "~/Uploads/DoctorPhotos/";
        public const int MaxBytes = 2 * 1024 * 1024;
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };
        private static readonly string[] AllowedContentTypes = { "image/jpeg", "image/png", "image/pjpeg", "image/x-png" };

        /// <summary>Returns null on success, otherwise a message explaining why the file was rejected.</summary>
        public static string Validate(HttpPostedFile file)
        {
            if (file == null || file.ContentLength == 0) return "Please choose a profile photo.";
            if (file.ContentLength > MaxBytes) return "The photo must be smaller than 2 MB.";

            string extension = Path.GetExtension(file.FileName)?.ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension) || !AllowedContentTypes.Contains(file.ContentType?.ToLowerInvariant()))
                return "The photo must be a JPG or PNG image.";

            return null;
        }

        /// <summary>Saves the file and returns its app-relative path (e.g. ~/Uploads/DoctorPhotos/abc.jpg).</summary>
        public static string Save(HttpPostedFile file, HttpServerUtility server)
        {
            string folder = server.MapPath(Folder);
            Directory.CreateDirectory(folder);

            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            string fileName = Guid.NewGuid().ToString("N") + extension;
            file.SaveAs(Path.Combine(folder, fileName));
            return Folder + fileName;
        }
    }
}
