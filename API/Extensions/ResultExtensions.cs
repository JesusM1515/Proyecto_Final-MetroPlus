using Microsoft.AspNetCore.Mvc;
using Shared.Results;

namespace API.Extensions
{
    public static class ResultExtensions
    {
        public static ActionResult<T> ToActionResult<T>(this Result<T> result,ControllerBase controller,Func<T, ActionResult>? onSuccess = null)
        {
            if (result.IsFailure)
                return controller.ToProblem(result.Error);

            if (onSuccess is not null)
                return onSuccess(result.Value!);

            return controller.Ok(result.Value);
        }

        //Para comandos sin valor de retorno
        public static IActionResult ToActionResult(this Result result,ControllerBase controller)
        {
            if (result.IsFailure)
                return controller.ToProblem(result.Error);

            return controller.NoContent();
        }

        private static ObjectResult ToProblem(this ControllerBase controller, Error error)
        {
            var (statusCode, title) = error.Type switch
            {
                ErrorType.Validation => (
                    StatusCodes.Status400BadRequest,
                    "Solicitud inválida"),

                ErrorType.NotFound => (
                    StatusCodes.Status404NotFound,
                    "Recurso no encontrado"),

                ErrorType.Conflict => (
                    StatusCodes.Status409Conflict,
                    "Conflicto"),

                _ => (
                    StatusCodes.Status500InternalServerError,
                    "Error inesperado")
            };

            //Problem usa el ProblemDetailsFactory de ASP.NET que agrega automáticamente el traceId a la respuesta
            var problem = controller.Problem(
                detail: error.Message,
                statusCode: statusCode,
                title: title);

            if (problem.Value is ProblemDetails details)
                details.Extensions["errorCode"] = error.Code;

            return problem;
        }
    }
}
