namespace Cojonux.Infrastructure.Models;

public class EntityExistResult<T>
{
    public bool IsSuccessful { get; }
    public bool IsNotSuccessful { get; }
    public bool EntityExist { get; }
    public bool EntityDoesNotExist { get; }
    public T Entity { get; }
    public string Error { get; }

    public EntityExistResult(bool isSuccessful, bool entityExists, T entity, string error = null)
    {
        IsSuccessful = isSuccessful;
        IsNotSuccessful = !IsSuccessful;            
        EntityExist = entityExists;
        EntityDoesNotExist = !EntityExist;
        Entity = entity;
        Error = error;
    }
}