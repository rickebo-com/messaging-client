using System;

namespace MessagingClient;

public interface IMessageSerializer
{
    string ContentType { get; }
    byte[] Serialize<T>(T value);
    T Deserialize<T>(byte[] data);
}

