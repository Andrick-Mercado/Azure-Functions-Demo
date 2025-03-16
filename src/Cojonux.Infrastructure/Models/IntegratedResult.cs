namespace Cojonux.Infrastructure.Models;

public class IntegratedResult<T>
{
    public T Data { get; }
    public bool ProcessedSuccessfully { get; }
    public bool HasIssue { get; }
    public Issue Issue { get; }          

    public IntegratedResult(T data, bool hasIssue, Issue issue = null)
    {
        Data = data;
        ProcessedSuccessfully = !hasIssue;
        HasIssue = hasIssue;
        Issue = issue;
    }
}

public class IntegratedResult
{        
    public bool ProcessedSuccessfully { get; }
    public bool HasIssue { get; }
    public Issue Issue { get; }

    public IntegratedResult(bool hasIssue, Issue issue = null)
    {            
        ProcessedSuccessfully = !hasIssue;
        HasIssue = hasIssue;
        Issue = issue;
    }
}