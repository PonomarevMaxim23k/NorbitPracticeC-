using _8_module_DB_Work.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _8_module_DB_Work.Data
{
    public class EFUserRepository
    {
        private readonly EFAppDbContext _context;
        public EFUserRepository(EFAppDbContext context)
            {
            _context = context;
            }
        //Create
        public async Task<int> CreateUserAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user.Id;
        }
        //Read
        public async Task<User?> GetUserByIdAsync(int id)
        { 
            return await _context.Users.FindAsync(id);
        }
        //Update
        public async Task<int> UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            return await _context.SaveChangesAsync();
        }
        //Delete
        public async Task<int> DeleteUserAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null) {
                _context.Users.Remove(user);
                return await _context.SaveChangesAsync();
            }
            return 0;
        }
    
    }
}
