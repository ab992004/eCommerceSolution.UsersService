using System;
using System.Collections.Generic;
using System.Text;

namespace eCommerce.Core.Entities;
/// <summary>
/// Represents a user account and its profile information.
/// </summary>
public class ApplicationUser
{
  public Guid UserID { get; set; }
  public string? Email { get; set; }
  public string? Password { get; set; }
  public string? PersonName { get; set; }
  public string? Gender { get; set; }
}
