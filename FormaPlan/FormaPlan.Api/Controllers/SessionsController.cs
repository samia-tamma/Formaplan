using FormaPlan.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FormaPlan.Api.Controllers;

public record EnrollRequest(string Email);

[ApiController]
[Route("api/sessions")]
public class SessionsController(FormaPlanDbContext db) : ControllerBase
{
    [HttpPost("{id:int}/enrollments")]
    public async Task<IActionResult> Enroll(int id, EnrollRequest request)
    {
        var session = await db.Sessions.Include(s => s.Enrollments)
            .SingleOrDefaultAsync(s => s.Id == id);
        if (session is null) return NotFound();

        try
        {
            session.Enroll(request.Email);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }

        await db.SaveChangesAsync();
        return NoContent();
    }
}