using EPICS.Server.Application.Helpers.Common;

namespace EPICS.Server.Application.Helpers.Utilities
{
    public class ResponseHelper
    {
        public static ResultResponse<T> BuildSuccess<T>(string message, T data)
        {
            return new ResultResponse<T>
            {
                Success = true,
                Message = message,
                Item = data
            };
        }

        public static ResultResponse<T> BuildFailure<T>(string message)
        {
            return new ResultResponse<T>
            {
                Success = false,
                Message = message,
                Item = default
            };
        }
    }
}
