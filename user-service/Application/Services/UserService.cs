using Microsoft.AspNetCore.Identity;
using user_service.Domain.Entities;

namespace user_service.Application.Services
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public User getUserById(string email)
        {
            var user = _userRepository.GetByEmail(email);
            return user;
        }  
        public void CreateUser()
        {

        }
    }
}
