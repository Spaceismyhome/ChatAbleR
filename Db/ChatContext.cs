using Microsoft.EntityFrameworkCore;
using ChatAbleR.Models;

namespace ChatAbleR.Db
{
    public class ChatContext(DbContextOptions<ChatContext> options) : DbContext(options)
    {
        public DbSet<Users> Users => Set<Users>();
        public DbSet<Message> Messages => Set<Message>();
    }
    
}
