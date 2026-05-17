using System;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using SiteStorageAppV2.Models;

namespace SiteStorageAppV2.Services
{
    public class HttpSiteService
    {
        private readonly HttpClient _httpClient;

        public HttpSiteService()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(45);
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("SiteStorageAppV2/1.0");
        }

        public async Task<HttpResult> SendGetAsync(string baseUrl, string apiPath)
        {
            var url = BuildUrl(baseUrl, apiPath);

            try
            {
                var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var contentType = response.Content.Headers.ContentType != null
                    ? response.Content.Headers.ContentType.MediaType
                    : "unknown";

                if (contentType.StartsWith("image/"))
                {
                    var bytes = await response.Content.ReadAsByteArrayAsync();

                    return new HttpResult
                    {
                        IsImage = true,
                        ContentType = contentType,
                        ImageBytes = bytes,
                        Summary = "Получено изображение. Тип: " + contentType
                    };
                }

                var text = await response.Content.ReadAsStringAsync();

                return new HttpResult
                {
                    IsImage = false,
                    ContentType = contentType,
                    TextContent = text,
                    Summary = BuildSummary(text, contentType)
                };
            }
            catch (TaskCanceledException)
            {
                return new HttpResult
                {
                    IsImage = false,
                    ContentType = "error",
                    TextContent = string.Empty,
                    Summary = "Не удалось получить полезные данные: сервер отвечает слишком долго или запрос превысил время ожидания."
                };
            }
            catch (HttpRequestException ex)
            {
                return new HttpResult
                {
                    IsImage = false,
                    ContentType = "error",
                    TextContent = string.Empty,
                    Summary = "Ошибка HTTP запроса: " + ex.Message
                };
            }
            catch (Exception ex)
            {
                return new HttpResult
                {
                    IsImage = false,
                    ContentType = "error",
                    TextContent = string.Empty,
                    Summary = "Не удалось получить полезные данные из-за ошибки запроса. " + ex.Message
                };
            }
        }

        private string BuildUrl(string baseUrl, string apiPath)
        {
            if (string.IsNullOrWhiteSpace(baseUrl))
                throw new Exception("Не указан адрес сайта.");

            var normalizedBaseUrl = baseUrl.Trim();

            if (!normalizedBaseUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !normalizedBaseUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                normalizedBaseUrl = "https://" + normalizedBaseUrl;
            }

            if (string.IsNullOrWhiteSpace(apiPath))
                return normalizedBaseUrl;

            return normalizedBaseUrl.TrimEnd('/') + "/" + apiPath.TrimStart('/');
        }

        private string BuildSummary(string text, string contentType)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "Ответ пустой";

            var prepared = text.Replace("\r", " ").Replace("\n", " ");
            prepared = Regex.Replace(prepared, "\\s+", " ").Trim();

            if (contentType != null && contentType.Contains("json"))
            {
                var keys = Regex.Matches(prepared, "\"([A-Za-z0-9_]+)\"\\s*:")
                    .Cast<Match>()
                    .Select(x => x.Groups[1].Value)
                    .Distinct()
                    .Take(8)
                    .ToList();

                var fragments = Regex.Matches(prepared, "\"([A-Za-z0-9_]+)\"\\s*:\\s*(\".*?\"|\\d+|true|false|null)")
                    .Cast<Match>()
                    .Take(6)
                    .Select(x => x.Groups[1].Value + " = " + x.Groups[2].Value)
                    .ToList();

                var sb = new StringBuilder();

                if (keys.Any())
                    sb.AppendLine("Ключевые поля: " + string.Join(", ", keys));

                if (fragments.Any())
                    sb.AppendLine("Полезные значения: " + string.Join("; ", fragments));

                sb.AppendLine("Общий размер текста: " + prepared.Length + " символов");

                return sb.ToString();
            }

            var sentences = Regex.Split(prepared, "(?<=[.!?])\\s+")
                .Where(x => x.Length > 20)
                .Take(4)
                .ToList();

            if (!sentences.Any())
                sentences.Add(prepared.Length > 300 ? prepared.Substring(0, 300) + "..." : prepared);

            return "Самое полезное из ответа:\n- " + string.Join("\n- ", sentences);
        }
    }
}