using FormaPlan.Domain;

namespace FormaPlan.Tests;

public class SessionTests
{
    [Test]
    public void Enroll_WhenSessionIsFull_IsRefused()
    {
        var session = new Session(capacity: 1);
        session.Enroll("alice@example.com");

        Assert.Throws<InvalidOperationException>(
            () => session.Enroll("bruno@example.com"));
    }

    [Test]
    public void Enroll_WhenEmailAlreadyEnrolled_IsRefused()
    {
        var session = new Session(capacity: 5);
        // 1. Inscrire alice@example.com
        session.Enroll("alice@example.com");        

        // 2. Vérifier qu'une seconde inscription lève une exception
        Assert.Throws<InvalidOperationException>(
            () => session.Enroll("alice@example.com"));
    }

}
