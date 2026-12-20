using System;

namespace AyfaCare.Core.Models
{
    /// <summary>
    /// Details shared by every kind of user in the system (patients and doctors).
    /// Passwords are never stored on the model - only the salted hash lives in the database.
    /// </summary>
    public abstract class Person
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
