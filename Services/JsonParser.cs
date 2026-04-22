using PokerLogViewer.Models;
using System.Diagnostics;
using System.IO;
using System.Text.Json;

namespace PokerLogViewer.Services
{
    public class JsonParser
    {
        private readonly JsonSerializerOptions _options;

        public JsonParser()
        {
            _options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public List<PokerHand> Parse(string filePath)
        {
            try
            {
                var json = File.ReadAllText(filePath);

                var result = JsonSerializer.Deserialize<List<PokerHand>>(json, _options);

                return result ?? new List<PokerHand>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[PARSE ERROR] {filePath}: {ex.Message}");
                return new List<PokerHand>();
            }
        }
    }
}
