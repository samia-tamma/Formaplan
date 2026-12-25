using FormaPlan.Domain;
using FormaPlan.Infrastructure;
using Microsoft.Extensions.AI;
using NUnit.Framework;

namespace FormaPlan.Tests;

public class FakeChatClient(string answer) : IChatClient
{
    public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages,
        ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, answer)));

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null,
        CancellationToken cancellationToken = default) => throw new NotSupportedException();

    public object? GetService(Type serviceType, object? serviceKey = null) => null;
    public void Dispose() { }
}

public class AdvisorTests
{
    [Test]
    public async Task Recommend_IgnoresCoursesInventedByAi()
    {
        var chat = new FakeChatClient(
            """{"titles":["SQL avancé","Cours inventé"],"reason":"Pour SQL"}""");
        List<Course> catalog = [new("SQL avancé"), new("Angular")];

        var result = await new CourseAdvisor(chat)
            .RecommendAsync("Apprendre SQL", catalog);

        Assert.That(result.Select(c => c.Title), Is.EqualTo(new[] { "SQL avancé" }));
    }

    [Test]
    public async Task Recommend_WhenAiOnlyInvents_ReturnsEmptyList()
    {
        var chat = new FakeChatClient(
            """{"titles":["Cours inventé"],"reason":"Test"}""");
        List<Course> catalog = [new("SQL avancé"), new("Angular")];

        var result = await new CourseAdvisor(chat)
            .RecommendAsync("Apprendre SQL", catalog);

        Assert.That(result, Is.Empty);
    }
}