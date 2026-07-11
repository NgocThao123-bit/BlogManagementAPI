namespace BlogManagementAPI.Domain.Exceptions
{
    public class UnAuthorizedException : Exception
    {
        public string Code { get; set; }
        public UnAuthorizedException(string message, 
            string code = "UNAUTHORIZED") 
            : base(message)
        {
            Code = code;
        }
    }
}
