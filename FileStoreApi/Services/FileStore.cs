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

        public async Task<object> DownloadAsync(Guid id)
        {
            try
            {
                var file = await _context.Files.FindAsync(id);

                if(file is null)
                {
                    return new { message = "Nincs ilyen fajl" };
                }
                return file;
            }
            catch (Exception ex)
            {
                return new { message = ex.Message };
            }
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

        public async Task<object>RemoveAsync(Guid id)
        {
            try
            {
                var torol = await _context.Files.FindAsync(id);

                if(torol is not null)
                {
                    _context.Files.Remove(torol);
                    await _context.SaveChangesAsync();

                    return new { message = "sikeres torles" };
                }
                return new { message = "nem talalhato ilyen fajl" };
            }
            catch (Exception ex)
            {

                return new { message = ex.Message };
            }
        }
    }
}
