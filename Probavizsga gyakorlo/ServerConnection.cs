using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Probavizsga_gyakorlo
{
    public class ServerConnection
    {
        HttpClient client = new();
        string Token = null;
        public ServerConnection(string url)
        {
            client.BaseAddress = new Uri(url);

        }
        public async Task<List<fish>> GetFish()
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync("/fish");
                response.EnsureSuccessStatusCode();
                string responseString = await response.Content.ReadAsStringAsync();
                List<fish> result = JsonSerializer.Deserialize<List<fish>>(responseString);
                return result;
            }
            catch (Exception err)
            {

                Console.WriteLine(err.Message);
                return null;
            }
        }
        public async Task<List<fish>> GetMyFish()
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync("/myfish");
                response.EnsureSuccessStatusCode();
                string responseString = await response.Content.ReadAsStringAsync();
                List<fish> result = JsonSerializer.Deserialize<List<fish>>(responseString);
                return result;
            }
            catch (Exception err)
            {

                Console.WriteLine(err.Message);
                return null;
            }
        }
        public async Task PostFish(string name,double weight)
        {
            try
            {
                fish newfish = new fish(name,weight);
                string jsonString = JsonSerializer.Serialize(newfish);
                StringContent sendThis = new StringContent(jsonString, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync("/fish",sendThis);
                response.EnsureSuccessStatusCode();
                Console.WriteLine("Sikeres létrehozás :)");
            }
            catch (Exception err)
            {

                Console.WriteLine(err.Message);
            }
        }
        public async Task Login(string username, string password)
        {
            try
            {
                User newuser = new User(username, password);
                string jsonString = JsonSerializer.Serialize(newuser);
                StringContent sendThis = new StringContent(jsonString, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync("/login", sendThis);
                response.EnsureSuccessStatusCode();
                string responseString = await response.Content.ReadAsStringAsync();
                Token result = JsonSerializer.Deserialize<Token>(responseString);
                client.DefaultRequestHeaders.Add("authorization", result.token);
                Console.WriteLine("Sikeres login :)");
            }
            catch (Exception err)
            {

                Console.WriteLine(err.Message);
            }
        }
    }
}
