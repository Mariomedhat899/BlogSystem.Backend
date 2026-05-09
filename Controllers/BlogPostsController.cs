using AutoMapper;
using BlogSystem.Backend.Data;
using BlogSystem.Backend.Dtos;
using BlogSystem.Backend.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BlogSystem.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BlogPostsController(IMapper _mapper, ApplicationDbContext _Context) : ControllerBase
    {
        //private readonly ApplicationDbContext _Context;

        //public BlogPostsController(ApplicationDbContext context)
        //{
        //    _Context = context;
        //}


        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<BlogPost>>> GetPlogPosts()
        {
            return await _Context.BlogPosts
                .Include(P => P.Category)
                .Include(P => P.Tags)
                .ToListAsync();


        }

        [HttpPost]

        public async Task<ActionResult<BlogPost>> PostBlogPost(BlogPost blogPost)
        {

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId is null)
            {
                return Unauthorized("User ID not found in token.");
            }

            blogPost.AuthorId = userId;

            blogPost.CreatedAt = DateTime.UtcNow;

            blogPost.CreatedAt = DateTime.UtcNow;
            _Context.BlogPosts.Add(blogPost);
            await _Context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetPlogPosts), new { id = blogPost.Id }, blogPost);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<BlogPost>> GetBlogPostById(int id)
        {
            var blogpost = await _Context.BlogPosts
                .Include(P => P.Category)
                .Include(P => P.Tags)
                .Include(P => P.Author)
                .FirstOrDefaultAsync(P => P.Id == id);

            if (blogpost is null)
            {
                return NotFound();
            }

            var result = _mapper.Map<BlogPostResponseDto>(blogpost);
            return Ok(result);

        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateBlogPost(int id, UpdateDto update)
        {
            var post = await _Context.BlogPosts.FindAsync(id);

            if (post is null) return NotFound();

            _mapper.Map(update, post);

            post.UpdatedAt = DateTime.UtcNow;

            await _Context.SaveChangesAsync();

            return NoContent();



        }


        [HttpDelete("{id}")]


        public async Task<IActionResult> DeleteBlogPostById(int id)
        {
            var post = await _Context.BlogPosts.FindAsync(id);
            if (post is null || post.IsDeleted) return NotFound();
            post.IsDeleted = true;
            post.DeletedAt = DateTime.UtcNow;
            await _Context.SaveChangesAsync();
            return NoContent();
        }
    }
}
