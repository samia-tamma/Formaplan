namespace FormaPlan.Domain;

public class Session(int capacity)
{
    private readonly List<string> _emails = [];

    public void Enroll(string email)
    {
        if (_emails.Contains(email,StringComparer.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Email déjà inscrit"); 
        }
        
        if (_emails.Count >= capacity)
        {
            throw new InvalidOperationException("Session complète.");
        }
        
        _emails.Add(email);
    }
}
