using ReHubAuth.Model;

namespace ReHubDB.Interfaces;

public class authService : Iauthrespons
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public authService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }
    public Task<bool> CheckAuth(string username, string password, string Sours, string Action)
    {
        try
        {
            var user = new User()
            {
                AuthRequst.username = username;
            };
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}