namespace SecurityFootage.Domain.Entities
{
    public class User
    {
        public long Id {get; set;}
        public string Nickname {get; set;} = null!;
        public DateTime CreatedAtUtc {get; set;}
        public ICollection<UserLocationAccess> LocationsAccess {get; set;} = new List<UserLocationAccess>();
        public ICollection<Event> EventQueues {get; set;} = new List<Event>();
        public ICollection<AuditLog> AuditLogs {get; set;} = new List<AuditLog>();
        public Guid? EntraObjectId {get; set;}
        public Guid? EntraTenantId {get; set;}
    }

}