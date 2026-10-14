namespace ECommerce.Application.Common
{
    public record Errors(string Code, string Description, ErrorType ErrorType= ErrorType.failure)
    {
        public static Errors failure(string code = "GeneralFailure", string description = "A general failure has occurred.")
            => new Errors(code, description, ErrorType.failure);
        public static Errors validation(string code = "ValidationError", string description = "A validation error has occurred.")
            => new Errors(code, description, ErrorType.validation);
        public static Errors Notfound(string code = "NotFound", string description= "The requested resource was not found.")
            => new Errors(code, description, ErrorType.Notfound);
        public static Errors Conflict(string code = "Conflict", string description = "A conflict has occurred.")
            => new Errors(code, description, ErrorType.conflict);
        public static Errors Forbidden(string code = "Forbidden", string description = "You do not have permission to access this resource.")
            => new Errors(code, description, ErrorType.forbidden);
        public static Errors InvalidCredentials(string code = "InvalidCredentials", string description = "The provided credentials are invalid.")  
            => new Errors(code, description, ErrorType.invalidcredentials);

    }
    public enum ErrorType
    {
        failure =0,
        validation,
        Notfound,
        conflict,
        forbidden,
        invalidcredentials,
        unauthorized,

    }
       
}