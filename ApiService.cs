using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using DAL;

namespace Client_LibraryApp
{
    public static class ApiService
    {
        public static readonly HttpClient Client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7274/")
        };

        public static async Task<List<Book>> GetBooksAsync()
        {
            var books = await Client.GetFromJsonAsync<List<Book>>("api/Book");
            return books ?? new List<Book>();
        }

        public static async Task<bool> AddBookAsync(Book book)
        {
            var response = await Client.PostAsJsonAsync("api/Book", book);
            return response.IsSuccessStatusCode;
        }
    }
}