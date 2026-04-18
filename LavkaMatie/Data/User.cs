using System;
using System.Collections.Generic;

namespace LavkaMatie.Data;

public partial class User
{
    public long UserId { get; set; }

    public long RoleId { get; set; }

    public long? QualificationLevelId { get; set; }

    public string LastName { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public string Email { get; set; } = null!;

    public string? Phone { get; set; }

    public string PasswordText { get; set; } = null!;

    public decimal Balance { get; set; }

    public string? Specialization { get; set; }

    public string? PhotoPath { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual ICollection<MasterService> MasterServices { get; set; } = new List<MasterService>();

    public virtual QualificationLevel? QualificationLevel { get; set; }

    public virtual ICollection<QualificationRequest> QualificationRequestMasterUsers { get; set; } = new List<QualificationRequest>();

    public virtual ICollection<QualificationRequest> QualificationRequestReviewedByNavigations { get; set; } = new List<QualificationRequest>();

    public virtual ICollection<Review> ReviewAuthorUsers { get; set; } = new List<Review>();

    public virtual ICollection<Review> ReviewMasterUsers { get; set; } = new List<Review>();

    public virtual Role Role { get; set; } = null!;

    public virtual ICollection<Service> Services { get; set; } = new List<Service>();
}
