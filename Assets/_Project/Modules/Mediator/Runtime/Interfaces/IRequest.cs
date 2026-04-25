using JetBrains.Annotations;


namespace Modules.Mediator
{
	public interface IRequest {}

	[PublicAPI]
	public interface IRequest<out TResponse> {}
}
