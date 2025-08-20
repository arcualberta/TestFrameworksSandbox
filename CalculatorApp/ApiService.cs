using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace CalculatorApp
{
    public class ApiService
    {
        private readonly HttpClient _http;

        public ApiService(HttpClient http)
        {
            _http = http;
        }

        // GET /users/{email}
        public async Task<User?> GetUserAsync(string email)
        {
            var resp = await _http.GetAsync($"users/{email}");
            if (!resp.IsSuccessStatusCode) return null;
            return await resp.Content.ReadFromJsonAsync<User>();
        }

        // POST /users  body: { email, name }
        public async Task<bool> CreateUserAsync(User user)
        {
            var resp = await _http.PostAsJsonAsync("users", user);
            return resp.IsSuccessStatusCode;
        }



        ////////////
        /////////
        ///

        // GET: return only status code for an arbitrary relative URL
        public async Task<HttpStatusCode> GetStatusAsync(string relativeUrl)
        {
            var resp = await _http.GetAsync(relativeUrl);
            return resp.StatusCode;
        }

        // POST: return only status code for an arbitrary relative URL
        public async Task<HttpStatusCode> PostStatusAsync<T>(string relativeUrl, T body)
        {
            var resp = await _http.PostAsJsonAsync(relativeUrl, body);
            return resp.StatusCode;
        }




    }
}
