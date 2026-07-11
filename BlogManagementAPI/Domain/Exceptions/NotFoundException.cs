namespace BlogManagementAPI.Domain.Exceptions
{
    public class NotFoundException : Exception
    {
        public string Code { get; set; }
        public NotFoundException(string message, 
            string code = "NOT_FOUND") 
            : base(message)
        {
            Code = code;
        }
    }
}
