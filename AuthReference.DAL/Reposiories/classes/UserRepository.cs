using AuthReference.DAL.Data;
using AuthReference.DAL.Models;
using AuthReference.DAL.Reposiories.interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthReference.DAL.Reposiories.classes
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<User> AddUserAsync(User user)
        {
            _context.Users.Add(user);
           await _context.SaveChangesAsync();
            return user;

        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(user => user.Email == email);
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _context.Users
                .FindAsync(id);
        }

        public async Task<User?> GetUserByPasswordResetTokenAsync(string Token)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.PasswordResetToken == Token);
        }

        public async Task<User?> GetUserByRefreshTokenAsync(string refreshToken)
        {
           return await _context.Users
                .FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);
        }

        public async Task<User> UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return user;
        }
    }
}
