namespace KVK.Api.Contracts;

public class PropertyMediaUploadRequest
{
    public required IFormFile File { get; set; }
    public bool IsCover { get; set; }
    public int SortOrder { get; set; }
}
