using BlazorApp_API_Read_Countries.Model;
using System.Net.Http;
using System.Text.Json;
using Microsoft.AspNetCore.Cors.Infrastructure;

namespace BlazorApp_API_Read_Countries.Services
{
    public class CountryService
    {
        //attribute type of HttpClient,
        private readonly HttpClient _httpClient;
        //constructor action that accepts a parameter of this type and places it in an attribute
        public CountryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        //An asynchronous operation that /addresses\ the API service,
        //+ /receives\ a JSON string from it
        //+ /returns\ a list of Country.
        public async Task<List<Country>> GetAllCountriesAsync()
        {
            // כתובת השירות אליו פונים
            //כדי שיהיה יותר נוח לשנות ערך פרמטר זה, נפריד את הערך שלו למשתנה נפרד
            string url = "https://restcountries.com/v2/all";
            string fields = "translations,name,capital,region,subregion,population,flags";
            var response = await _httpClient.GetAsync($"{url}?fields={fields}");

            // קבלת תשובה משירות זה ושמירה שלה
            response.EnsureSuccessStatusCode();

            // Reading the response as a JSON string,
            // adding a custom changing to a list of Country objects
            var jsonString = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, };

            return JsonSerializer.Deserialize<List<Country>>(jsonString, options);
        }
        public async Task<int> GetTotalNumberOfCountriesAsync()
        {
            string url = "https://restcountries.com/v2/all";
            var response = await _httpClient.GetAsync(url);

            response.EnsureSuccessStatusCode();

            var jsonString = await response.Content.ReadAsStringAsync();
            var countries = JsonSerializer.Deserialize<List<Country>>(jsonString);

            return countries.Count;
        }
    }

}
