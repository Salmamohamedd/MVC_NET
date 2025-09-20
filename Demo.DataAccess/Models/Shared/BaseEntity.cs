namespace Demo.DataAccess.Models.Shared
{
    public class BaseEntity // Include common properties [Parent]
    {
        public int Id { get; set; }
        public int CreatedBy { get; set; } // User Id
        public DateTime? CreatedOn { get; set; } // The date time when the entity was created
        public int ModifiedBy { get; set; } // User Id
        public DateTime? ModifiedOn { get; set; } // The date time when the entity was modified
        public bool IsDeleted { get; set; } // Soft Delete
    }
}
