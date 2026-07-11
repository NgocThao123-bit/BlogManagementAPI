namespace BlogManagementAPI.Domain.Exceptions
{
    public class ValidationException : Exception
    {
        public string Code { get; set; }
        public ValidationException(string message, 
            string code = "VALIDATION_ERROR") 
            : base(message)
        {
            Code = code;
        }
    }
}
