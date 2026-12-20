using ListToDo.DTOs;
using ListToDo.Services;
using Microsoft.AspNetCore.Mvc;

namespace ListToDo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoListsController : ControllerBase
    {
        private readonly ITodoListService _todoListService;

        public TodoListsController(ITodoListService todoListService)
        {
            _todoListService = todoListService;
        }

        /// <summary>Получить все списки задач.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<TodoListDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IReadOnlyList<TodoListDto>>> GetAll(CancellationToken cancellationToken)
        {
            return Ok(await _todoListService.GetAllAsync(cancellationToken));
        }

        /// <summary>Получить список задач по идентификатору.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(TodoListDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TodoListDto>> GetById(int id, CancellationToken cancellationToken)
        {
            return Ok(await _todoListService.GetByIdAsync(id, cancellationToken));
        }

        /// <summary>Создать список задач.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(TodoListDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TodoListDto>> Create(
            [FromBody] CreateTodoListDto dto,
            CancellationToken cancellationToken)
        {
            var created = await _todoListService.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>Обновить список задач.</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateTodoListDto dto,
            CancellationToken cancellationToken)
        {
            await _todoListService.UpdateAsync(id, dto, cancellationToken);
            return NoContent();
        }

        /// <summary>Удалить список задач вместе с его задачами.</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _todoListService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
