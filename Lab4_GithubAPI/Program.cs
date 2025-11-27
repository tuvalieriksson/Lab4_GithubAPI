using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Labb4_GitHubAPI
{
    class Program
    {
        //Använder "async" för att kunna vänta på nätverksanropet
        static async Task Main(string[] args)
        {
            // Adressen till API:et vi ska hämta data ifrån
            string url = "https://api.github.com/orgs/dotnet/repos";

            // Skapa HTTP-klienten
            using HttpClient client = new HttpClient();

            // Använder "User-Agent" header för att inte Github ska blockera anropet.
            client.DefaultRequestHeaders.Add("User-Agent", "Labb4App");

            Console.WriteLine("Hämtar data från GitHub, vänta lite...");
            Console.WriteLine("--------------------------------------");

            try
            {
                //Anropar och hämtar datat direk
                var stream = await client.GetStreamAsync(url);

                // Konvertera JSON-texten till en lista av Repository-objekt
                var repositories = await JsonSerializer.DeserializeAsync<List<Repository>>(stream);

                // Loopar igenom listan och skriver ut informationen
                if (repositories != null)
                {
                    foreach (var repo in repositories)
                    {
                        Console.WriteLine($"Name: {repo.Name}");
                        Console.WriteLine($"Homepage: {repo.Homepage}");
                        Console.WriteLine($"GitHub: {repo.GitHubUrl}");
                        Console.WriteLine($"Description: {repo.Description}");
                        Console.WriteLine($"Watchers: {repo.Watchers}");
                        Console.WriteLine($"Last push: {repo.LastPush}");
                        Console.WriteLine(); // En tom rad för att skilja dem åt
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ett fel uppstod: {ex.Message}");
            }
            Console.WriteLine("Tryck på valfri tangent för att avsluta...");
            Console.ReadKey();
        }
    }

    // Klass: för hur JSON-datan tolkas.
    public class Repository
    {
        // namnet i JSON-filen (små bokstäver) med vår egenskap (stor bokstav).

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("html_url")]
        public string GitHubUrl { get; set; }

        [JsonPropertyName("homepage")]
        public string Homepage { get; set; }

        [JsonPropertyName("watchers")]
        public int Watchers { get; set; }

        [JsonPropertyName("pushed_at")]
        public DateTime LastPush { get; set; }
    }
}