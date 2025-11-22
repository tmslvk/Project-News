using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using webapi.Model;
using webapi.Services;

[Route("api/[controller]")]
[ApiController]
public class LikeController : ControllerBase
{
    private readonly LikeService _likeService;

    public LikeController(LikeService likeService)
    {
        _likeService = likeService;
    }

    [Authorize]
    [HttpPost("{postId}/like")]
    public async Task<IActionResult> Like(int postId)
    {
        var userId = int.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
        await _likeService.Like(postId, userId);
        return Ok();
    }

    [Authorize]
    [HttpPost("{postId}/dislike")]
    public async Task<IActionResult> Dislike(int postId)
    {
        var userId = int.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
        await _likeService.Dislike(postId, userId);
        return Ok();
    }
}
