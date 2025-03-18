namespace Cojonux.Infrastructure.Models;

public class RepoResult<T>
{
    public bool IsSuccessful { get; }
    public List<T> SuccessfulEntity { get; }
    public List<UnsuccessfulEntites<T>> UnsuccessfulEntities { get; }

    public RepoResult(bool isSuccessful, List<T> successfulEntity, List<UnsuccessfulEntites<T>> unsuccessfulEntites)
    {
        IsSuccessful = isSuccessful;
        SuccessfulEntity = successfulEntity;
        UnsuccessfulEntities = unsuccessfulEntites;
    }

    public static RepoResult<T> NotSuccessful(List<UnsuccessfulEntites<T>> unsuccessfulEntites) => new(false, [], unsuccessfulEntites);

    public static RepoResult<T> Successful(List<T> successfulEntity) => new(true, successfulEntity, []);
}

public class UnsuccessfulEntites<T>
{
    public T UnSuccessfulEntity { get; }
    public string Error { get; }

    public UnsuccessfulEntites(T unsuccessfulEnity, string error)
    {
        UnSuccessfulEntity = unsuccessfulEnity;
        Error = error;
    }
}