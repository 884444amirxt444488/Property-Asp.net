

public class AppError : Exception
{
    public int StatusCode {get;} = 0;
    public AppError(int StatusCode, string Error) : base(Error)
    {
        this.StatusCode = StatusCode;
    }
}

