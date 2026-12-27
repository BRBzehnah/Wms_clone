using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Wms_clone_Data.DataModel.Error;

namespace Wms_clone.Controllers
{
    public abstract class BaseController : ControllerBase
    {
        private protected IActionResult ErrorMapper(Error error)
        {
            switch (error.Type)
            {
                case ErrorType.NotFound: return NotFound(error.Message);
                case ErrorType.InternalException: return Problem(detail: error.Message, statusCode: StatusCodes.Status500InternalServerError);
                case ErrorType.BadRequest: return BadRequest(error.Message);

                default: return BadRequest();
            }
        }
        protected IActionResult ToIActionResult<T>(Result<T> result)
        {

            if (result.IsSuccess)
            {
                if (result.Value is null)
                    return NoContent();
                return Ok(result.Value);
            }

            return ErrorMapper(result.Error);
        }
        protected IActionResult ToIActionResult(Result result)
        {
            if (result.IsSuccess)
                return NoContent();
            return  ErrorMapper(result.Error);
        }
    }
}

