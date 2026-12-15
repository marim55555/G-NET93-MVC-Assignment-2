using GymManagementSystem.Service.Contracts;
using Microsoft.AspNetCore.Razor.Hosting;
using System.IO.Pipelines;

namespace GymManagementSystem.Service
{
    public class AttachmentService : IAttachmentService
    {
        private const long MaxFileSize = 5 * 1024 * 1024;
        private static readonly String[] AllowedExtensinos = [".jpg", ".png", ".jpeg"];
        private readonly ILogger<AttachmentService> _logger;
        private readonly IWebHostEnvironment _env;

        public AttachmentService(ILogger<AttachmentService> logger, IWebHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }


        public async Task<string?> UpdateAsync(Stream filestream, string filename, string FoldeName, CancellationToken ct)
        {
            // validation on the stream itself (exists ,readable , size , extension)
          if(filestream is null || !filestream.CanRead)
            {
                return null!;
            }
          if(filestream.Length > MaxFileSize)
            {
                _logger.LogInformation($"Rejected upload Too big file max size is {MaxFileSize / (1024 * 1024)} MB");
                return null!;
            }
            var extension = Path.GetExtension(filename).ToLowerInvariant();
            if(String.IsNullOrEmpty(extension) || !AllowedExtensinos.Contains(extension))
            {
                _logger.LogInformation($"extension{extension} not allowed ");
                return null!;
            }

            //build the fullfilepath [from the partition to the unique filname] and pass it
            //with its charactersitcs (mood , share , access)
            // to the destination stream to pass the validated input stream on the server


            //D:..GymMAnagment..MemebersPhotos    
            var FullFolderPath = Path.Combine(_env.ContentRootPath, FoldeName);
                Directory.CreateDirectory(FullFolderPath);
            var StoredFileName = $"{Guid.NewGuid()}{extension}";
            var fileFullPath = Path.Combine(FullFolderPath, StoredFileName);

            //copy from filestream {input Stream bytes} to fs {destination streamfile which will these bytes into
            //to (FullFilePath into server "local server = solution explorer") }

            try
            {
                using var fs = new FileStream(fileFullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await filestream.CopyToAsync(fs, ct);
                return StoredFileName;
            }catch(Exception)
            {
                _logger.LogInformation($"Failed to upload file {filename}");
                return null!;
            }

        }

    }
}
