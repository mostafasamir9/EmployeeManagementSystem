namespace EmployeeLeaveManagementSystem.Application.Common
{
    public class ServiceResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<string> Errors { get; set; } = new List<string>();

        public static ServiceResult Success(string message = "Operation completed successfully")
        {
            return new ServiceResult { IsSuccess = true, Message = message };
        }

        public static ServiceResult Failure(string message)
        {
            return new ServiceResult { IsSuccess = false, Message = message };
        }

        public static ServiceResult Failure(List<string> errors)
        {
            return new ServiceResult { IsSuccess = false, Errors = errors, Message = "One or more errors occurred" };
        }
    }

    public class ServiceResult<T> : ServiceResult
    {
        public T? Data { get; set; }

        public static ServiceResult<T> Success(T data, string message = "Operation completed successfully")
        {
            return new ServiceResult<T> { IsSuccess = true, Data = data, Message = message };
        }

        public new static ServiceResult<T> Failure(string message)
        {
            return new ServiceResult<T> { IsSuccess = false, Message = message };
        }

        public new static ServiceResult<T> Failure(List<string> errors)
        {
            return new ServiceResult<T> { IsSuccess = false, Errors = errors, Message = "One or more errors occurred" };
        }
    }
}