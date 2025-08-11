using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Phoenix.Data;
using Phoenix.Entities;
using Phoenix.SampleApi.Models;
using Phoenix.WebFramework.Crud; 
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Phoenix.SampleApi.Controllers
{
    [AllowAnonymous]
    [ApiController]
    [Route("api/[controller]")]
    public class PostsController
        : CrudController<Post, Guid, PostDto, PostCreateDto, PostUpdateDto>
    {
        public PostsController(ApplicationDbContext db, IMapper mapper)
            : base(db, mapper) { }

        public override async Task<IActionResult> GetAll()
        {
            var posts = await _set
                .AsNoTracking()
                .ProjectTo<PostDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return Ok(posts);
        }

        public override async Task<IActionResult> GetById(Guid id)
        {
            var post = await _set
                .AsNoTracking()
                .Where(p => p.Id.Equals(id))
                .ProjectTo<PostDto>(_mapper.ConfigurationProvider)
                .SingleOrDefaultAsync();

            if (post == null)
                return NotFound();

            return Ok(post);
        }

        public override async Task<IActionResult> Create(PostCreateDto dto)
        {
            var entity = dto.ToEntity(); 

            await _set.AddAsync(entity);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = entity.Id },
                _mapper.Map<PostDto>(entity));
        }

        public override async Task<IActionResult> Update(Guid id, PostUpdateDto dto)
        {
            var entity = await _set.FindAsync(id);
            if (entity == null)
                return NotFound();

            dto.ToEntity(entity); 
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
