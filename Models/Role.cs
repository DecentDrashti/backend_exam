using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Support_Ticket_Management_Api.Models;

public partial class Role
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
