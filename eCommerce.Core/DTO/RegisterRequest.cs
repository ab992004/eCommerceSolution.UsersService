using System;
using System.Collections.Generic;
using System.Text;

namespace eCommerce.Core.DTO;


public record RegisterRequest
{
  public string? Email { get; init; }
  public string? Password { get; init; }
  public string? PersonName { get; init; }
  public GenderOptions Gender { get; init; }
}
