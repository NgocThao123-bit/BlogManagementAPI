namespace BlogManagementAPI.Domain.Exceptions
{
    public class AppException : Exception
    {
        public string Code { get; set; }
        public int? StatusCode { get; set; }

        public AppException(string message,
                            string code = "INTERNAL_ERROR",
                            int? statusCode = null,
                            Exception innerException = null)
        : base(message, innerException)
        {
            Code = code;
            StatusCode = statusCode ?? 500;
        }
    }
}
