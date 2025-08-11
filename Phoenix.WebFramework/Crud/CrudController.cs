using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Phoenix.Data;
using Phoenix.Entities;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Phoenix.WebFramework.Crud
{
    [ApiController]
    [Route("api/[controller]")]
    public class CrudController<TEntity, TKey, TSelectDto, TCreateDto, TUpdateDto> : ControllerBase
        where TEntity : BaseEntity<TKey>, new()
        where TSelectDto : class
        where TCreateDto : class
        where TUpdateDto : class
    {
        protected readonly ApplicationDbContext _db;
        protected readonly IMapper _mapper;
        protected readonly DbSet<TEntity> _set;

        public CrudController(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
            _set = _db.Set<TEntity>();
        }

        // GET: api/[controller]
        [HttpGet]
        public virtual async Task<IActionResult> GetAll()
        {
            // fallback: اگه TSelectDto == TEntity باشه، مستقیم entity رو برگردون
            if (typeof(TSelectDto) == typeof(TEntity))
            {
                var data = await _set.AsNoTracking().ToListAsync();
                return Ok(data);
            }

            var result = await _set
                .AsNoTracking()
                .ProjectTo<TSelectDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return Ok(result);
        }

        // GET: api/[controller]/{id}
        [HttpGet("{id}")]
        public virtual async Task<IActionResult> GetById([FromRoute] TKey id)
        {
            var entity = await _set.FindAsync(id);
            if (entity == null) return NotFound();

            if (typeof(TSelectDto) == typeof(TEntity))
                return Ok(entity);

            return Ok(_mapper.Map<TSelectDto>(entity));
        }

        // POST: api/[controller]
        [HttpPost]
        public virtual async Task<IActionResult> Create([FromBody] TCreateDto dto)
        {
            var entity = _mapper.Map<TEntity>(dto);

            await _set.AddAsync(entity);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = entity.Id },
                typeof(TSelectDto) == typeof(TEntity)
                    ? (object)entity
                    : _mapper.Map<TSelectDto>(entity));
        }

        // PUT: api/[controller]/{id}
        [HttpPut("{id}")]
        public virtual async Task<IActionResult> Update([FromRoute] TKey id, [FromBody] TUpdateDto dto)
        {
            var entity = await _set.FindAsync(id);
            if (entity == null) return NotFound();

            _mapper.Map(dto, entity);
            await _db.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/[controller]/{id}
        [HttpDelete("{id}")]
        public virtual async Task<IActionResult> Delete([FromRoute] TKey id)
        {
            var entity = await _set.FindAsync(id);
            if (entity == null) return NotFound();

            _set.Remove(entity);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
