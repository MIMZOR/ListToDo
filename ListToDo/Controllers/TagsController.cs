using ListToDo.DTOs;
using ListToDo.Services;
using Microsoft.AspNetCore.Mvc;

namespace ListToDo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TagsController : ControllerBase
    {
        private readonly ITagService _tagService;

        public TagsController(ITagService tagService)
        {
            _tagService = tagService;
        }

        /// <summary>Получить все теги.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<TagDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IReadOnlyList<TagDto>>> GetAll(CancellationToken cancellationToken)
        {
            return Ok(await _tagService.GetAllAsync(cancellationToken));
        }

        /// <summary>Получить тег по идентификатору.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(TagDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TagDto>> GetById(int id, CancellationToken cancellationToken)
        {
            return Ok(await _tagService.GetByIdAsync(id, cancellationToken));
        }

        /// <summary>Создать тег.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(TagDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<TagDto>> Create(
            [FromBody] CreateTagDto dto,
            CancellationToken cancellationToken)
        {
            var created = await _tagService.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>Обновить тег.</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateTagDto dto,
            CancellationToken cancellationToken)
        {
            await _tagService.UpdateAsync(id, dto, cancellationToken);
            return NoContent();
        }

        /// <summary>Удалить тег; он автоматически исчезнет из связанных задач.</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _tagService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
