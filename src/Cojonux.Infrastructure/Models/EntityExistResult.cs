namespace Cojonux.Infrastructure.Models;

public class EntityExistResult<T>
{
    public bool IsSuccessful { get; }
    public bool IsNotSuccessful => IsSuccessful is false;
    public bool DoesEntityExist { get; }
    public T Entity { get; }
    public List<string> Errors { get; }

    private EntityExistResult(bool isSuccessful, bool entityExists, T entity, List<string>? errors = null)
    {
        IsSuccessful = isSuccessful;
        DoesEntityExist = entityExists;
        Entity = entity;
        Errors = errors ?? [];
    }

    public static EntityExistResult<T> NotSuccessful(List<string>? errors = null) =>
        new(isSuccessful: false, entityExists: false, entity: default!, errors: errors);

    public static EntityExistResult<T> EntityDoesNotExist() =>
        new(isSuccessful: true, entityExists: false, entity: default!);

    public static EntityExistResult<T> EntityExist(T entity) =>
        new(isSuccessful: true, entityExists: true, entity: entity);
}