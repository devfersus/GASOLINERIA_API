using Almacen.SharedKernel;

namespace Almacen.Application.Abstractions;

public interface IUseCase<TRequest, TResponse>
{
    Task<Result<TResponse>> ExecuteAsync(TRequest request, CancellationToken cancellationToken = default);
}

public interface ICommandUseCase<TRequest>
{
    Task<Result> ExecuteAsync(TRequest request, CancellationToken cancellationToken = default);
}
