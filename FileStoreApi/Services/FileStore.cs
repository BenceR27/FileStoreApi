using FileStoreApi.Models;
using FileStoreApi.Services.Interfaces;

namespace FileStoreApi.Services
{
    public class FileStore : IFileStore
    {
        private readonly FilestoreContext _context;
        private readonly MemoryStream _memoryStream;

        public FileStore(FilestoreContext context, MemoryStream memoryStream)
        {
            _context = context;
            _memoryStream = memoryStream;
        }

        public Task<object> DownloadAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<object> UploadAsync(IFormFile formFile)
        {
            try
            {
                if(formFile != null || formFile.Length != 0)
                {
                    await formFile.CopyToAsync(_memoryStream);
                    var file = new Models.File
                    {
                        Id = Guid.NewGuid(),
                        FileDate = _memoryStream.ToArray(),
                        FileName = formFile.FileName,
                        ContentType = formFile.ContentType,
                        RegTime = DateTime.Now
                    };
                    await _context.Files.AddAsync(file);
                    await _context.SaveChangesAsync();

                    return new { message = "sikeres felvetel" };
                }
                return new { message = "Üres fajl" };

            }
            catch (Exception ex)
            {

                return new { message = ex.Message };
            }
        }
    }
}
