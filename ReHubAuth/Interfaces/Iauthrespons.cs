namespace ReHubDB.Interfaces;

public interface Iauthrespons
{
    Task<bool> CheckAuth(string username, string password, string Sours, string Action);
}