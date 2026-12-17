using eCommerce.Core.DTO;
using eCommerce.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCommerce.Core.ServiceContracts;

public interface IUsersService
{
  /// <summary>
  /// Authenticates a user and returns the authentication result.
  /// </summary>
  /// <param name="request">The login credentials.</param>
  /// <returns>A task that represents the asynchronous operation. The task result contains the authentication response.</returns>
  Task<AuthenticationResponse?> Login(LoginRequest request);
  /// <summary>
  /// Registers a new user.
  /// </summary>
  /// <param name="request">The registration details.</param>
  /// <returns>A task containing the authentication response when registration succeeds, or <see langword="null"/> when
  /// registration fails.</returns>
  Task<AuthenticationResponse?> Register(RegisterRequest request);

}
