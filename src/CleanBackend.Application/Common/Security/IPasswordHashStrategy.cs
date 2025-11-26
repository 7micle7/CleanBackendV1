namespace CleanBackend.Application.Common.Security;

public interface IPasswordHashStrategy
{
    string Hash(string password);
    bool Verify(string hash, string password);
}