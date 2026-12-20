using System.Data.Common;
using System.Diagnostics;
using ListToDo.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ListToDo.Middleware
{
    /// <summary>
    /// Централизованно перехватывает исключения и возвращает ответ в формате ProblemDetails.
    /// </summary>
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception exception)
            {
                await HandleExceptionAsync(context, exception);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            if (context.Response.HasStarted)
            {
                _logger.LogError(exception, "Ошибка после начала отправки HTTP-ответа.");
                throw exception;
            }

            var problem = CreateProblemDetails(context, exception);

            if (problem.Status >= StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(exception, "Необработанная ошибка при обработке запроса {Method} {Path}.",
                    context.Request.Method, context.Request.Path);
            }
            else
            {
                _logger.LogInformation("Запрос {Method} {Path} завершён с ошибкой {Status}: {Detail}",
                    context.Request.Method, context.Request.Path, problem.Status, problem.Detail);
            }

            context.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;

            await context.Response.WriteAsJsonAsync(
                problem,
                options: null,
                contentType: "application/problem+json",
                cancellationToken: context.RequestAborted);
        }

        private static ProblemDetails CreateProblemDetails(HttpContext context, Exception exception)
        {
            var problem = new ProblemDetails
            {
                Instance = context.Request.Path,
                Extensions =
                {
                    ["traceId"] = Activity.Current?.Id ?? context.TraceIdentifier
                }
            };

            switch (exception)
            {
                case NotFoundException:
                    problem.Status = StatusCodes.Status404NotFound;
                    problem.Title = "Not Found";
                    problem.Detail = exception.Message;
                    break;

                case ValidationException validationException:
                    problem.Status = StatusCodes.Status400BadRequest;
                    problem.Title = "Bad Request";
                    problem.Detail = validationException.Message;
                    problem.Extensions["errors"] = validationException.Errors;
                    break;

                case ConflictException:
                    problem.Status = StatusCodes.Status409Conflict;
                    problem.Title = "Conflict";
                    problem.Detail = exception.Message;
                    break;

                case DbUpdateException:
                    problem.Status = StatusCodes.Status409Conflict;
                    problem.Title = "Conflict";
                    problem.Detail = "Не удалось сохранить изменения из-за ограничений базы данных.";
                    break;

                case DbException:
                    problem.Status = StatusCodes.Status500InternalServerError;
                    problem.Title = "Internal Server Error";
                    problem.Detail = "Ошибка при подключении к базе данных.";
                    break;

                default:
                    problem.Status = StatusCodes.Status500InternalServerError;
                    problem.Title = "Internal Server Error";
                    problem.Detail = "Внутренняя ошибка сервера.";
                    break;
            }

            return problem;
        }
    }
}
