namespace DotFixAPI.Applications.Conversao;

public static class ImagemByte
{
    // 5 MB
    private const long TamanhoMaximoBytes = 5 * 1024 * 1024;

    public static async Task<byte[]?> LerBytesImagemAsync(
        IFormFile? arquivo,
        CancellationToken cancellationToken = default)
    {
        if (arquivo is not { Length: > 0 and <= TamanhoMaximoBytes })
            return null;

        using var ms = new MemoryStream((int)arquivo.Length);
        await arquivo.CopyToAsync(ms, cancellationToken);

        return ms.ToArray();
    }

    // Obtém o tipo da Imagem
    public static string ObterMimeType(byte[] bytes)
    {
        if (bytes == null || bytes.Length < 4)
            return "application/octet-stream";

        // JPEG: FF D8 FF
        if (bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF)
            return "image/jpeg";

        // PNG: 89 50 4E 47
        if (bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47)
            return "image/png";

        // GIF: 47 49 46 38
        if (bytes[0] == 0x47 && bytes[1] == 0x49 && bytes[2] == 0x46 && bytes[3] == 0x38)
            return "image/gif";

        // WebP: RIFF .... WEBP
        if (bytes.Length >= 12 &&
            bytes[0] == 0x52 && bytes[1] == 0x49 && bytes[2] == 0x46 && bytes[3] == 0x46 &&
            bytes[8] == 0x57 && bytes[9] == 0x45 && bytes[10] == 0x42 && bytes[11] == 0x50)
            return "image/webp";

        return "image/jpeg";
    }
}
