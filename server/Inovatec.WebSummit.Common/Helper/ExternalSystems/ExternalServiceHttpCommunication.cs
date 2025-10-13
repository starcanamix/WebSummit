using System.Text;

namespace Inovatec.WebSummit.Common.Helper.ExternalSystems
{
    public static class ExternalServiceHttpCommunication
    {
        private static readonly HttpClient _httpClient = new HttpClient();

        /// <summary>
        /// Sends an asynchronous HTTP request to the specified URL using the given HTTP method.
        /// </summary>
        /// <param name="fullUrl">The full URL to which the request is sent.</param>
        /// <param name="method">The HTTP method to use (e.g., GET, POST).</param>
        /// <returns>
        /// A <see cref="HttpResponseMessage"/> containing the response from the server,
        /// or <c>null</c> if an exception occurred during the request.
        /// </returns>
        public static async Task<HttpResponseMessage?> SendRequestAsync(string fullUrl, HttpMethod method)
        {
            try
            {
                var request = new HttpRequestMessage(method, fullUrl);
                HttpResponseMessage response = await _httpClient.SendAsync(request);

                return response;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"{ex.StatusCode} - {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.StackTrace);
                return null;
            }
        }

        /// <summary>
        /// Sends an asynchronous HTTP request to the specified URL using the given HTTP method and custom headers.
        /// </summary>
        /// <param name="fullUrl">The full URL to which the request is sent.</param>
        /// <param name="method">The HTTP method to use (e.g., GET, POST).</param>
        /// <param name="headers">A dictionary of headers to include in the request.</param>
        /// <returns>
        /// A <see cref="HttpResponseMessage"/> containing the response from the server,
        /// or <c>null</c> if an exception occurred during the request.
        /// </returns>
        public static async Task<HttpResponseMessage?> SendRequestAsync(string fullUrl, HttpMethod method, Dictionary<string, string> headers)
        {
            try
            {
                var request = new HttpRequestMessage(method, fullUrl);

                foreach (var header in headers)
                {
                    request.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }

                HttpResponseMessage response = await _httpClient.SendAsync(request);

                return response;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"{ex.StatusCode} - {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.StackTrace);
                return null;
            }
        }

        /// <summary>
        /// Sends an asynchronous HTTP request with a payload to the specified URL using the given HTTP method and content type.
        /// </summary>
        /// <param name="fullUrl">The full URL to which the request is sent.</param>
        /// <param name="method">The HTTP method to use (e.g., POST, PUT).</param>
        /// <param name="payload">The request body content to send.</param>
        /// <param name="contentType">The MIME type of the content (e.g., "application/json").</param>
        /// <returns>
        /// A <see cref="HttpResponseMessage"/> containing the response from the server,
        /// or <c>null</c> if an exception occurred during the request.
        /// </returns>
        public static async Task<HttpResponseMessage?> SendRequestAsync(string fullUrl, HttpMethod method, string payload, string contentType)
        {
            try
            {
                var request = new HttpRequestMessage(method, fullUrl);
                request.Content = new StringContent(payload, Encoding.UTF8, contentType);
                HttpResponseMessage response = await _httpClient.SendAsync(request);

                return response;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"{ex.StatusCode} - {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.StackTrace);
                return null;
            }
        }

        /// <summary>
        /// Sends an asynchronous HTTP request with headers and payload to the specified URL using the given HTTP method and content type.
        /// </summary>
        /// <param name="fullUrl">The full URL to which the request is sent.</param>
        /// <param name="method">The HTTP method to use (e.g., POST, PUT).</param>
        /// <param name="headers">A dictionary of headers to include in the request.</param>
        /// <param name="payload">The request body content to send.</param>
        /// <param name="contentType">The MIME type of the content (e.g., "application/json").</param>
        /// <returns>
        /// A <see cref="HttpResponseMessage"/> containing the response from the server,
        /// or <c>null</c> if an exception occurred during the request.
        /// </returns>
        public static async Task<HttpResponseMessage?> SendRequestAsync(string fullUrl, HttpMethod method, Dictionary<string, string> headers, string payload, string contentType)
        {
            try
            {
                var request = new HttpRequestMessage(method, fullUrl);

                foreach (var header in headers)
                {
                    request.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }

                request.Content = new StringContent(payload, Encoding.UTF8, contentType);
                HttpResponseMessage response = await _httpClient.SendAsync(request);

                return response;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"{ex.StatusCode} - {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.StackTrace);
                return null;
            }
        }
    }
}