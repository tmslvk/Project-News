using Microsoft.EntityFrameworkCore;
using webapi.Model;

namespace webapi.Services
{
    public class DeletedPostService
    {
        private ApplicationContext db;
        public DeletedPostService(ApplicationContext db)
        {
            this.db = db;
        }

        public async Task<List<DeletedPost>> Get(int id)
        {
            return await db.DeletedPosts.Where(dp => dp.Post.UserId == id).ToListAsync();
        }
    }
}
