namespace spring2026_Project3_jkwest2.Helpers;

public static class ImageDataUrlHelper
{
    public static string? ToDataUrl(byte[]? imageBytes, string? contentType)
    {
        if (imageBytes is null || imageBytes.Length == 0 || string.IsNullOrWhiteSpace(contentType))
        {
            return null;
        }

        return $"data:{contentType};base64,{Convert.ToBase64String(imageBytes)}";
    }
}
