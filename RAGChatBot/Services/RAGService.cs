using System.IO;
using System.Text.Json;
using RAGChatBot.Models;

namespace RAGChatBot.Services
{
    public class RAGService
    {
        private string _APIEndPoint;
        private string _ChatEndPoint;
        public RAGService(string APIEndPoint, string ChatEndPoint)
        {
            _APIEndPoint = APIEndPoint;
            _ChatEndPoint = ChatEndPoint;
        }

        public async Task<bool> AddNewCourse(Course courseObj)
        {
            var httpClient = new HttpClient();
    
            var body = new 
            { 
                name = courseObj.Name,
                description = courseObj.Description,
                price = courseObj.Price
            };
    
            var content = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(body), 
                System.Text.Encoding.UTF8, 
                "application/json"
            );
    
            var response = await httpClient.PostAsync(_APIEndPoint, content);
            return response.IsSuccessStatusCode;
        }
        public async Task<string> chat(string userQuery)
        {
            var httpClient = new HttpClient();
            var body = new { question = userQuery };
            var content = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(body), 
                System.Text.Encoding.UTF8, 
                "application/json"
            );
            var response = await httpClient.PostAsync(_ChatEndPoint, content);
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
        
                using var document = JsonDocument.Parse(responseContent);
                var root = document.RootElement;
        
                string answer = "";
        
                if (root.ValueKind == JsonValueKind.Array)
                {
                    answer = root[0].GetProperty("output").GetString();
                }
                else if (root.ValueKind == JsonValueKind.Object)
                {
                    answer = root.GetProperty("output").GetString();
                }
        
                return answer ?? "No answer returned";
            }
            else
                return "Error in calling Workflow";
        }
    }
}
