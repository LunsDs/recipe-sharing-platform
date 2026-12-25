namespace RecipeSharingPlatform.Exceptions;

public class ApiException : Exception
{
    // Tworzymy własną wersję Exception z polami opisującymi kod błędu (np. 404) oraz opcjonalne dodatkowe błędy.
    // Pole Message istnieje już w klasie rodzica (Exception), więc przekazujemy je tam przez : base(message).
    public int Status { get; set; }
    public Dictionary<string, string>? Errors { get; set; }
    public ApiException(int status, string message, Dictionary<string, string>? errors = null) : base(message)
    {
        Status = status;
        Errors = errors;
    }
    
}
