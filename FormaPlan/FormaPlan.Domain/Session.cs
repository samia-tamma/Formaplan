namespace FormaPlan.Domain;

public class Session(int capacity)
{
    private readonly List<Enrollment> _enrollments = [];
    public int Id { get; private set; }
    public int Capacity { get; private set; } = capacity;
    public IReadOnlyCollection<Enrollment> Enrollments => _enrollments;

    public void Enroll(string email)
    {
        if (_enrollments.Any(e => e.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
           throw new InvalidOperationException("E-mail déjà inscrit.");
        

        if (_enrollments.Count >= Capacity)
            throw new InvalidOperationException("Session complète.");

        _enrollments.Add(new Enrollment(email));
    }
}
