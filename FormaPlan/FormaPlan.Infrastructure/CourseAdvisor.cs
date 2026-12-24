using FormaPlan.Domain;
using Microsoft.Extensions.AI;

namespace FormaPlan.Infrastructure;

public record AdvisorAnswer(List<string> Titles, string Reason);

public class CourseAdvisor(IChatClient chat)
{
    public async Task<List<Course>> RecommendAsync(string need, List<Course> catalog)
    {
        var titles = string.Join(", ", catalog.Select(c => c.Title));
        var response = await chat.GetResponseAsync<AdvisorAnswer>(
            $"Besoin : {need}. Choisis uniquement parmi ces formations : {titles}.");

        if (!response.TryGetResult(out var answer) || answer.Titles is null)
            return [];

        return catalog
            .Where(c => answer.Titles.Contains(c.Title, StringComparer.OrdinalIgnoreCase))
            .ToList();
    }
}