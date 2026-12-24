using System.ComponentModel.DataAnnotations;

namespace FormaPlan.Domain
{
    public class Enrollment(string email)
    {
        public int Id { get; private set; }
        public string Email { get; private set; } = email;       
        
    }
}