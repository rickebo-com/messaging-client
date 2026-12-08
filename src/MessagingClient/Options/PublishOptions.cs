using System.Collections.Generic;

namespace MessagingClient;

public sealed class PublishOptions
{
    public IDictionary<string, string>? Headers { get; set; }
}

