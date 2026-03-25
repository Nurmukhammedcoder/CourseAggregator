using System.Net.Http;
using CourseAggregator.Models;
namespace CourseAggregator.Services
{
    public class LinkCheckerService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public LinkCheckerService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<bool> IsLinkWorkingAsync(string url)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var request = new HttpRequestMessage(HttpMethod.Head, url);
                var response = await client.SendAsync(request);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}