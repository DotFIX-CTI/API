using System.Globalization;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using SkiaSharp;

namespace DotFixAPI.Applications.Conversao
{
    public interface IAvatarService
    {
        byte[] GerarPng(string nomeEquipe, int tamanho = 256);
        string GerarSvg(string nomeEquipe, int tamanho = 128);
    }

    public sealed class AvatarService : IAvatarService
    {
        private const string CorFundoPadrao = "#004099";

        private static readonly HashSet<string> Stopwords = new(StringComparer.OrdinalIgnoreCase)
        {
            "da", "de", "do", "das", "dos", "e"
        };

        public byte[] GerarPng(string nomeEquipe, int tamanho = 256)
        {
            if (tamanho <= 0)
                tamanho = 256;

            string iniciais = ExtrairIniciais(nomeEquipe);

            var info = new SKImageInfo(tamanho, tamanho, SKColorType.Rgba8888, SKAlphaType.Premul);
            using var surface = SKSurface.Create(info)
                ?? throw new InvalidOperationException("Não foi possível criar a superfície gráfica para gerar o avatar.");

            SKCanvas canvas = surface.Canvas;
            canvas.Clear(SKColors.Transparent);

            using var bgPaint = new SKPaint
            {
                Color = SKColor.Parse(CorFundoPadrao),
                IsAntialias = true,
                Style = SKPaintStyle.Fill
            };
            canvas.DrawRect(0, 0, tamanho, tamanho, bgPaint);

            using var typeface = SKTypeface.FromFamilyName(
                    "Sans-Serif",
                    SKFontStyleWeight.SemiBold,
                    SKFontStyleWidth.Normal,
                    SKFontStyleSlant.Upright)
                ?? SKTypeface.Default;

            using var font = new SKFont(typeface, tamanho * 0.32f);

            using var textPaint = new SKPaint
            {
                Color = SKColors.White,
                IsAntialias = true
            };

            font.GetFontMetrics(out SKFontMetrics metrics);
            float x = tamanho / 2f;
            float y = (tamanho - (metrics.Ascent + metrics.Descent)) / 2f;

            canvas.DrawText(iniciais, x, y, SKTextAlign.Center, font, textPaint);

            using SKImage image = surface.Snapshot()
                ?? throw new InvalidOperationException("Não foi possível capturar o snapshot da imagem gerada.");

            using SKData data = image.Encode(SKEncodedImageFormat.Png, 100)
                ?? throw new InvalidOperationException("Falha ao codificar a imagem em PNG.");

            byte[] bytes = data.ToArray();
            if (bytes.Length == 0)
                throw new InvalidOperationException("A imagem PNG gerada resultou vazia.");

            return bytes;
        }

        public string GerarSvg(string nomeEquipe, int tamanho = 128)
        {
            string iniciais = SecurityElement.Escape(ExtrairIniciais(nomeEquipe)) ?? "?";
            string fontSize = (tamanho * 0.33).ToString("0.##", CultureInfo.InvariantCulture);

            return $"""
                <svg xmlns="http://www.w3.org/2000/svg" width="{tamanho}" height="{tamanho}" viewBox="0 0 {tamanho} {tamanho}">
                  <rect width="100%" height="100%" fill="{CorFundoPadrao}" />
                  <text x="50%" y="50%" dy="0.35em" text-anchor="middle"
                        fill="#FFFFFF" font-family="system-ui, -apple-system, sans-serif"
                        font-size="{fontSize}" font-weight="600">{iniciais}</text>
                </svg>
                """;
        }

        private static string ExtrairIniciais(string nome, int maxSobrenomes = 2)
        {
            if (string.IsNullOrWhiteSpace(nome))
                return "?";

            var palavras = Regex.Matches(nome.Trim(), @"[\p{L}\p{N}]+")
                .Select(m => m.Value)
                .ToList();

            if (palavras.Count == 0)
                return "?";

            var filtradas = palavras.Where(p => !Stopwords.Contains(p)).ToList();
            if (filtradas.Count == 0)
                filtradas = palavras;

            // Pega a inicial do nome + iniciais de até 2 sobrenomes seguintes (1 letra se houver só 1 palavra)
            var selecionadas = filtradas.Take(1 + maxSobrenomes);
            string iniciais = string.Concat(selecionadas.Select(p => p[0]));

            return iniciais.ToUpper(CultureInfo.CurrentCulture);
        }

        // Mantido caso precise de cor por nome no futuro
        private static string CorPorNome(string nome, string[] paleta)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(nome.Trim().ToLowerInvariant());
            byte[] hash = MD5.HashData(bytes);
            uint valor = BitConverter.ToUInt32(hash, 0);
            return paleta[valor % (uint)paleta.Length];
        }
    }
}