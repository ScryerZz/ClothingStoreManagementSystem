using System;
using System.Collections.Generic;

namespace СlothingStoreManagementSystem.Data;

public partial class Customer
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public DateTime RegistrationDate { get; set; }

    public string? LoyaltyLevel { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
