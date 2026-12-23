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
}
