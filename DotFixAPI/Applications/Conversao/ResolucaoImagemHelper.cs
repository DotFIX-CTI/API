namespace DotFixAPI.Applications.Conversao
{
    public static class ResolucaoImagemHelper
    {
        public static async Task<byte[]> ResolverImagemAsync(
            IFormFile? fotoEnviada,
            byte[]? imagemAtual,
            bool removerImagem,
            string textoFallback,
            IAvatarService avatarService,
            CancellationToken cancellationToken = default)
        {
            byte[]? bytesEnviados = await ImagemByte.LerBytesImagemAsync(fotoEnviada, cancellationToken);
            if (bytesEnviados is { Length: > 0 })
                return bytesEnviados;

            if (!removerImagem && imagemAtual is { Length: > 0 })
                return imagemAtual;

            if (string.IsNullOrWhiteSpace(textoFallback))
                return Array.Empty<byte>();

            try
            {
                return avatarService.GerarPng(textoFallback);
            }
            catch
            {
                return Array.Empty<byte>();
            }
        }
    }
}