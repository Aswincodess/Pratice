
using Microsoft.AspNetCore.Identity;
using JWTDEMO.Models;
using JWTDEMO.Data;

namespace JWTDEMO.Services
{
    public class AuthService
    {
        public bool Register(RegisterRequest request)
        {
            // 1. Check whether username already exists
            var existingUser = UserStore.Users
                .FirstOrDefault(u => u.Username == request.Username);

            if (existingUser != null)
            {
                return false;
            }

            // 2. Hash the password
            var passwordHasher = new PasswordHasher<User>();

            var hashedPassword = passwordHasher.HashPassword(
                null,
                request.Password
            );

            // 3. Create a new user
            var user = new User
            {
                Id = UserStore.Users.Count + 1,
                Username = request.Username,
                PasswordHash = hashedPassword,
                Role = "User"
            };

            // 4. Store the user
            UserStore.Users.Add(user);

            return true;
        }

        public User? Login(LoginRequest request)
        {
            var user = UserStore.Users.
                FirstOrDefault(u => u.Username == request.Username);

            if(user == null)
            {
                return null;
            }

            // 3. Verify password

            var passwordHasher = new PasswordHasher<User>();

            var result = passwordHasher.VerifyHashedPassword(
              user,
              user.PasswordHash,
              request.Password
          );

            // 4. Check password verification result
            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }

            return user;
        }
    }
}
