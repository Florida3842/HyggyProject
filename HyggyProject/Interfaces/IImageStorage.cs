namespace HyggyProject.Interfaces
{
    public interface IImageStorage
    {
        Task<string> UploadAsync(IFormFile file, CancellationToken cancellationToken = default);
    }
}
