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
        session.Enroll("alice@example.com");        

        Assert.Throws<InvalidOperationException>(
            () => session.Enroll("alice@example.com"));
    }

    [Test]
    public void Enroll_WhenEmailDiffersOnlyByCase_IsRefused()
    {
        var session = new Session(capacity: 5);
        session.Enroll("alice@example.com");

        Assert.Throws<InvalidOperationException>(
            () => session.Enroll("Alice@Example.com"));
    }

    [Test]
    public void Enroll_WhenCancelOneEnrollment_IsAccepted()
    {
        //Annulation la place se libere, quelqu'un d'autre peut s'inscrire
        var session = new Session(capacity: 1);
        session.Enroll("alice@example.com");
        session.Cancel("alice@example.com");

        Assert.DoesNotThrow(() => session.Enroll("bruno@example.com"));
    }

    [Test]
    public void Enroll_WhenCancelEmailWithUpperCases_IsAccepted()
    {
        //Annulation la place se libere, quelqu'un d'autre peut s'inscrire
        var session = new Session(capacity: 1);
        session.Enroll("alice@example.com");
        session.Cancel("Alice@example.com");

        Assert.DoesNotThrow(() => session.Enroll("bruno@example.com"));
    }

    [Test]
    public void Cancel_WhenEmailNotEnrolled_IsRefused()
    {
        var session = new Session(capacity: 1);
        session.Enroll("alice@example.com");
        
        Assert.Throws<InvalidOperationException>(
            () => session.Cancel("bruno@example.com"));
    }

}
