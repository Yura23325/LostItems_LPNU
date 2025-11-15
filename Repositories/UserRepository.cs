using LPNU_LostAndFound.Data;
using LPNU_LostAndFound.Interfaces;
using LPNU_LostAndFound.Models;
using System.Collections.Generic;
using System.Linq;

namespace LPNU_LostAndFound.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly LpnuContext _context;

        public UserRepository(LpnuContext context)
        {
            _context = context;
        }

        public void AddUser(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public IEnumerable<User> GetAllUsers()
        {
            return _context.Users.ToList();
        }
    }
}
