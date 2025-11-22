using Microsoft.EntityFrameworkCore;
using webapi.DTO;
using webapi.Model;
using WebApp.Models;

namespace webapi.Services
{
    public class PostService
    {
        private readonly ApplicationContext db;

        public PostService(ApplicationContext context)
        {
            db = context;
        }

        #region [CRUD]
        public async Task<Post> Add(PostDTO postDTO)
        {
            var post = new Post
            {
                CreatedAt = postDTO.CreatedAt,
                Title = postDTO.Title,
                Author = postDTO.Author,
                Content = postDTO.Content,
                ImageUrl = postDTO.ImageUrl,
                Subtitle = postDTO.Subtitle,
                UserId = postDTO.UserId
            };

            await db.Posts.AddAsync(post);
            await db.SaveChangesAsync();

            return post;
        }

        public async Task<Post> Update(int postId, PostUpdateDTO postDTO)
        {
            // Ищем пост по его Id
            var post = await db.Posts.FirstOrDefaultAsync(p => p.Id == postId);
            if (post == null) throw new Exception("Post not found");

            // Обновляем только нужные поля
            post.Title = postDTO.Title;
            post.Subtitle = postDTO.Subtitle;
            post.Content = postDTO.Content;
            post.ImageUrl = postDTO.ImageUrl;
            post.UpdatedAt = DateTime.UtcNow;

            await db.SaveChangesAsync();
            return post;
        }

        public async Task<Post?> Delete(int postId)
        {
            var post = await db.Posts.FindAsync(postId);
            if (post == null) return null;

            post.DeletionStatus = true;
            var deletedPost = new DeletedPost
            {
                PostId = post.Id,
                Post = post,
            };

            await db.DeletedPosts.AddAsync(deletedPost);
            await db.SaveChangesAsync();

            return post;
        }

        public async Task<Post?> Restore(int postId)
        {
            var post = await db.Posts.FirstOrDefaultAsync(p => p.Id == postId && p.DeletionStatus);
            if (post == null) return null;

            var deleted = await db.DeletedPosts.FirstOrDefaultAsync(d => d.PostId == postId);
            if (deleted != null) db.DeletedPosts.Remove(deleted);

            post.DeletionStatus = false;
            await db.SaveChangesAsync();

            return post;
        }

        public async Task<int> DeleteExpired()
        {
            var expired = await db.DeletedPosts
                .Where(d => d.ExpiresTime <= DateTime.UtcNow)
                .ToListAsync();

            foreach (var del in expired)
            {
                var post = await db.Posts.FindAsync(del.PostId);
                if (post != null)
                    db.Posts.Remove(post);

                db.DeletedPosts.Remove(del);
            }

            return await db.SaveChangesAsync();
        }
        #endregion

        #region [Pagination Helpers]
        private async Task<List<Post>> GetPaged(IQueryable<Post> query, int page = 1, int pageSize = 10)
        {
            return await query
                .Include(p => p.Author)
                .Where(p => !p.DeletionStatus)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
        private async Task<List<Post>> GetPagedLatest(IQueryable<Post> query, int page = 1, int pageSize = 10)
        {
            return await query
                .Include(p => p.Author)
                .OrderByDescending(p => p.CreatedAt)
                .Where(p => !p.DeletionStatus)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        private async Task<List<Post>> GetPaged(IQueryable<Post> query, bool allFlag, int page = 1, int pageSize = 10)
        {
            if (allFlag)
            {
                return await query
                .Include(p => p.Author)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            }
            return await GetPaged(query, page, pageSize);
        }
        #endregion
        public async Task<int> GetTotalPostsCountByUser(string username)
        {
            var userId = await GetIdUser(username);
            return await db.Posts.CountAsync(p => p.UserId == userId && !p.DeletionStatus);
        }
        #region [Get Posts with Pagination]
        public async Task<List<Post>> Get(int page = 1, int pageSize = 10)
        {
            var query = db.Posts.AsQueryable();
            return await GetPagedLatest(query, page, pageSize);
        }

        public async Task<List<Post>> GetLatest(int page = 1, int pageSize = 10)
        {
            var query = db.Posts.AsQueryable();
            return await GetPaged(query, page, pageSize);
        }

        public async Task<List<Post>> GetByUser(string username, int page = 1, int pageSize = 10)
        {
            var id = await GetIdUser(username);
            var query = db.Posts.Where(p => p.UserId == id);
            return await GetPaged(query, page, pageSize);
        }
        public async Task<List<Post>> GetByUser(string username, bool allFlag,  int page = 1, int pageSize = 10)
        {
            var id = await GetIdUser(username);
            var query = db.Posts.Where(p => p.UserId == id);
            return await GetPaged(query, allFlag, page, pageSize);
        }

        public async Task<List<Post>> GetBest(int page = 1, int pageSize = 10)
        {
            var query = db.Posts.Where(p => !p.DeletionStatus)
                                .OrderByDescending(p => p.LikesCount);
            return await GetPaged(query, page, pageSize);
        }


        public async Task<List<Post>> GetTrending(int page = 1, int pageSize = 10)
        {
            var query = db.Posts.Where(p => !p.DeletionStatus)
                                .OrderByDescending(p => p.LikesCount)
                                .ThenByDescending(p => p.CreatedAt);
            return await GetPaged(query, page, pageSize);
        }

        #endregion

        public async Task<(bool success, string? error)> ValidationPost(PostDTO request)
        {
            if (request == null)
                return (false, "Post is empty");
            if (request.Author == null)
                return (false, "No author");
            if (request.Title.Length > 100)
                return (false, "The title must not exceed 100 characters.");
            if (request.Subtitle.Length > 200)
                return (false, "The subtitle must not exceed 200 characters.");
            if (request.Content.Length > 8000)
                return (false, "The content must not exceed 8000 characters.");

            return (true, null);
        }

        private async Task<int> GetIdUser(string username)
        {
            var user = await db.Users.FirstAsync(u => u.Username == username);
            return user.Id;
        }

        public async Task<int> TotalPostsCount()
        {
            return await db.Posts.CountAsync(p => !p.DeletionStatus);
        }
    }
}
