using ListToDo.DTOs;
using ListToDo.Services;
using Microsoft.AspNetCore.Mvc;

namespace ListToDo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoItemsController : ControllerBase
    {
        private readonly ITodoItemService _todoItemService;

        public TodoItemsController(ITodoItemService todoItemService)
        {
            _todoItemService = todoItemService;
        }

        /// <summary>Получить все задачи вместе с их тегами.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<TodoItemDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IReadOnlyList<TodoItemDto>>> GetAll(CancellationToken cancellationToken)
        {
            return Ok(await _todoItemService.GetAllAsync(cancellationToken));
        }

        /// <summary>Получить задачу по идентификатору вместе с её тегами.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(TodoItemDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TodoItemDto>> GetById(int id, CancellationToken cancellationToken)
        {
            return Ok(await _todoItemService.GetByIdAsync(id, cancellationToken));
        }

        /// <summary>Создать задачу и при необходимости привязать к ней теги.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(TodoItemDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TodoItemDto>> Create(
            [FromBody] CreateTodoItemDto dto,
            CancellationToken cancellationToken)
        {
            var created = await _todoItemService.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>Обновить задачу и её набор тегов.</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateTodoItemDto dto,
            CancellationToken cancellationToken)
        {
            await _todoItemService.UpdateAsync(id, dto, cancellationToken);
            return NoContent();
        }

        /// <summary>Удалить задачу.</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _todoItemService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
