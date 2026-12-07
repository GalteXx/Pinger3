namespace Pinger3.Core.Storage;

public interface IKeyedEntity
{
    string Key { get; }
}

public interface IEndpointMembership<out TSelf> : IKeyedEntity
    where TSelf : IEndpointMembership<TSelf>
{
    static abstract TSelf Create(string endpointId);
}