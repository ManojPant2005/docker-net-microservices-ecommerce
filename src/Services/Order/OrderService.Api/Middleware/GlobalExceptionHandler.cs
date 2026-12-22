using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OrderService.Api.Exceptions;

namespace OrderService.Api.Middleware
{
	public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
	{
		public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct)
		{
			var (status, title, errors) = ex switch
			{
				FluentValidation.ValidationException ve => (StatusCodes.Status400BadRequest, "Validation failed",
					ve.Errors.GroupBy(e => e.PropertyName)
							 .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())),

				InvalidOperationException => (StatusCodes.Status409Conflict, ex.Message, null),

				ServiceUnavailableException => (StatusCodes.Status503ServiceUnavailable, ex.Message, null),

				_ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred", null)
			};

			if (status == 500)
				logger.LogError(ex, "Unhandled exception");

			var problem = new ProblemDetails { Status = status, Title = title };

			if (errors is not null)
				problem.Extensions["errors"] = errors;

			ctx.Response.StatusCode = status;
			await ctx.Response.WriteAsJsonAsync(problem, ct);

			return true;
		}
	}
}