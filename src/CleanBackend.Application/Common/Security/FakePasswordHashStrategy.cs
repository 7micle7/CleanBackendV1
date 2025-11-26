namespace CleanBackend.Application.Common.Security;

public class FakePasswordHashStrategy : IPasswordHashStrategy
{
    public string Hash(string password) => $"FAKE_{password}";
    public bool Verify(string hash, string password) => hash == $"FAKE_{password}";
}