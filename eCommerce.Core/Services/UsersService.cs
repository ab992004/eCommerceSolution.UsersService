using AutoMapper;
using eCommerce.Core.DTO;
using eCommerce.Core.Entities;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Core.ServiceContracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCommerce.Core.Services;

public class UsersService : IUsersService
{
  private readonly IUsersRepository _usersRepository;
  private readonly IMapper _mapper;

  public UsersService(IUsersRepository usersRepository, IMapper mapper)
  {
    _usersRepository = usersRepository;
    _mapper = mapper;
  }
  public async Task<AuthenticationResponse?> Login(LoginRequest request)
  {
     ApplicationUser? user = await _usersRepository.GetUserByEmailAndPassword(request.Email, request.Password);
    if(user == null)
    {
      return null;
    }
    else
    {
      return _mapper.Map<AuthenticationResponse>(user) with { Success = true, Token = "token"};
    }
  }

  public async Task<AuthenticationResponse?> Register(RegisterRequest request)
  {
    ApplicationUser? user = _mapper.Map<ApplicationUser>(request);
    ApplicationUser? addedUser = await _usersRepository.AddUser(user); 
    if(addedUser == null)
    {
      return null;
    }
    return _mapper.Map<AuthenticationResponse>(addedUser) with{ Success = true , Token = "token"};
  }
}
