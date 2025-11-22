using Azure.Core;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using webapi.DTO;
using webapi.Model;
using webapi.Services;
using WebApp.Models;

namespace webapi.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        UserService userService;
        PostService postService;

        public ProfileController(IConfiguration configuration, UserService userService, PostService postService)
        {
            this.userService = userService;
            _configuration = configuration;
            this.postService = postService;
        }
        #region[PostsLogic]
        [Authorize]
        [HttpPost("post")]
        public async Task<ActionResult<Post>> Add([FromBody] PostCreateDTO request)
        {
            if (request == null)
                return BadRequest("Post is empty");

            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("User not found in token");

            int userId = int.Parse(userIdClaim.Value);
            var user = await userService.GetOne(userId);
            if (user == null)
                return BadRequest("User not found");

            var postDto = new PostDTO
            {
                Title = request.Title,
                Subtitle = request.Subtitle,
                ImageUrl = request.ImageUrl,
                Content = request.Content,
                CreatedAt = DateTime.UtcNow,
                UserId = userId,
                Author = user
            };

            var valid = postService.ValidationPost(postDto).Result.success;
            if (!valid)
                return BadRequest("Validation failed");

            var post = await postService.Add(postDto);
            return Ok(post);
        }

        [Authorize]
        [HttpGet("{username}/posts/all")]
        public async Task<ActionResult<object>> GetAllPostsByUser(string username, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var tokenUserId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            var user = await userService.GetByUsername(username);
            if (user == null) return NotFound();

            if (tokenUserId != user.Id.ToString())
                return Forbid("You can't view deleted posts of other users");

            var posts = await postService.GetByUser(username, true, page, pageSize);

            return Ok(new
            {
                posts,
                page,
                pageSize,
                totalCount = posts.Count
            });
        }

        [Authorize]
        [HttpDelete("post/{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var post = await postService.Delete(id);

            if (post == null)
                return NotFound("Post not found");

            return Ok(post);
        }

        [Authorize]
        [HttpPost("restore/{id}")]
        public async Task<ActionResult> Restore(int id)
        {
            var post = await postService.Restore(id);

            if (post == null)
                return NotFound("Post not found or not deleted");

            return Ok(post);
        }

        [HttpDelete("expired")]
        public async Task<ActionResult> DeleteExpired()
        {
            int count = await postService.DeleteExpired();
            return Ok(new { deleted = count });
        }

        [Authorize]
        [HttpPost("update/{id}")]
        public async Task<ActionResult<Post>> Update(int id, [FromBody] PostUpdateDTO request)
        {
            try
            {
                var updatedPost = await postService.Update(id, request);
                return Ok(updatedPost);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
        #endregion

        [HttpGet("by-username/{username}")]
        public async Task<ActionResult<User>> GetByUsername(string username)
        {
            var user = await userService.GetByUsername(username);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpGet("{username}/posts")]
        public async Task<ActionResult<object>> GetPostsByUsername(string username, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            if (username == null)
                return NotFound("Username not specified");

            var posts = await postService.GetByUser(username, page, pageSize);
            var totalCount = await postService.GetTotalPostsCountByUser(username); 

            return Ok(new
            {
                posts,
                page,
                pageSize,
                totalCount
            });
        }
        [HttpGet("best")]
        public async Task<ActionResult<object>> GetBestPosts(int page = 1, int pageSize = 10)
        {
            var posts = await postService.GetBest(page, pageSize);
            var totalCount = await postService.TotalPostsCount();
            return Ok(new { posts, page, pageSize, totalCount });
        }

        [HttpGet("trending")]
        public async Task<ActionResult<object>> GetTrendingPosts(int page = 1, int pageSize = 10)
        {
            var posts = await postService.GetTrending(page, pageSize);
            var totalCount = await postService.TotalPostsCount();
            return Ok(new { posts, page, pageSize, totalCount });
        }

        [HttpGet("latest")]
        public async Task<ActionResult<object>> GetLatestPosts(int page = 1, int pageSize = 10)
        {
            var posts = await postService.GetLatest(page, pageSize);
            var totalCount = await postService.TotalPostsCount();
            return Ok(new { posts, page, pageSize, totalCount });
        }

        [HttpGet("old")]
        [HttpGet]
        public async Task<ActionResult<object>> GetOldestPosts(int page = 1, int pageSize = 10)
        {
            var posts = await postService.Get(page, pageSize);
            var totalCount = await postService.TotalPostsCount();
            return Ok(new { posts, page, pageSize, totalCount });
        }

    }
}
