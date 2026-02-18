namespace Restaurant.Models
{
    public class BaseEntity
    {
        public bool IsDeleted { get; set; } 
        public bool IsActive { get; set; } 
        public string CreateId { get; set; } 
        public DateTime CreateDate { get; set; }
        public string EditId { get; set; } 
        public DateTime EditDate { get; set; }
    }
    public class TransBaseEntity
    {
        public string CreateId { get; set; }
        public DateTime CreateDate { get; set; } 

    }
}
