namespace FormaPlan.Domain;

public class Session(int capacity)
{
    private readonly List<Enrollment> _enrollments = [];
    public int Id { get; private set; }
    public int Capacity { get; private set; } = capacity;
    public IReadOnlyCollection<Enrollment> Enrollments => _enrollments;

    public void Cancel(string email)
    {
        var enrollmentToRemove = _enrollments.SingleOrDefault(e => e.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        if (enrollmentToRemove != null)
        {
            _enrollments.Remove(enrollmentToRemove);
        }
        else
        {
            throw new InvalidOperationException("Email non inscrit.");
        }
    }

    public void Enroll(string email)
    {
        if (_enrollments.Any(e => e.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("E-mail déjà inscrit.");


        if (_enrollments.Count >= Capacity)
            throw new InvalidOperationException("Session complète.");

        _enrollments.Add(new Enrollment(email));
    }

}
