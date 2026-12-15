namespace GymManagementSystem.Service.Contracts
{
    public interface IAttachmentService
    {
        Task<String?> UpdateAsync(Stream filestream, String filename, String FoldeName, CancellationToken ct); 

    }
}
