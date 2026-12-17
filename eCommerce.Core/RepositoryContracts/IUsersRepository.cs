using eCommerce.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCommerce.Core.RepositoryContracts;

/// <summary>
/// Provides operations for retrieving and adding application users.
/// </summary>
public interface IUsersRepository
{
  /// <summary>
  /// Adds a user.
  /// </summary>
  /// <param name="user">The user to add.</param>
  /// <returns>A task that represents the asynchronous operation. The task result contains the added user, or <see
  /// langword="null"/> if the user could not be added.</returns>
  Task<ApplicationUser?> AddUser(ApplicationUser user);
  /// <summary>
  /// Gets a user by email and password.
  /// </summary>
  /// <param name="email">The email of the user to get.</param>
  /// <param name="password">The password of the user to get.</param>
  /// <returns>A task that represents the asynchronous operation. The task result contains the user, or <see
  /// langword="null"/> if the user could not be found.</returns>
  Task<ApplicationUser?> GetUserByEmailAndPassword(string? email, string? password);
}
