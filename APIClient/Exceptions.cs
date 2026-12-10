using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace VersionOne.SDK.APIClient
{
    // TODO move to separate files
    public class V1Exception : ApplicationException
    {
        public V1Exception(string message) : base(message) { }
        public V1Exception(string message, Exception innerException) : base(message, innerException) { }
    }

    public class ConnectionException : V1Exception
    {
        public ConnectionException(string message) : base(message) { }
        public ConnectionException(string message, Exception inner) : base(message, inner) { }
    }

    public class OidException : V1Exception
    {
        public OidException(string message, string token) : this(message, token, null) { }
        public OidException(string message, string token, Exception inner) : this(message + ": " + token, inner) { }
        public OidException(string message) : base(message, null) { }
        public OidException(string message, Exception inner) : base(message, inner) { }
    }

    public class MetaException : V1Exception
    {
        public MetaException(string message, string token) : this(message, token, null) { }
        public MetaException(string message, string token, Exception inner) : this(message + ": " + token, inner) { }
        public MetaException(string message) : base(message, null) { }
        public MetaException(string message, Exception inner) : base(message, inner) { }
    }

    public class APIException : V1Exception
    {
        public APIException(string message, string token) : this(message, token, null) { }
        public APIException(string message, string token, Exception inner) : this(message + ": " + token, inner) { }
        public APIException(string message) : base(message, null) { }
        public APIException(string message, Exception inner) : base(message, inner) { }
    }

    /// <summary>
    /// Thrown when the asset API creates fewer assets than a create request asked for.
    /// The message carries the API's own failure messages; <see cref="CommandFailures"/>
    /// holds the failed commands as the API returned them, which can be corrected and resubmitted.
    /// </summary>
    public class AssetCreationException : APIException
    {
        public int RequestedCount { get; }
        public IReadOnlyList<string> CreatedOidTokens { get; }
        public IReadOnlyList<string> FailureMessages { get; }
        public JToken CommandFailures { get; }

        public AssetCreationException(int requestedCount, IEnumerable<string> createdOidTokens, IEnumerable<string> failureMessages, JToken commandFailures)
            : this(requestedCount, createdOidTokens?.ToList() ?? new List<string>(), failureMessages?.ToList() ?? new List<string>(), commandFailures) { }

        private AssetCreationException(int requestedCount, List<string> createdOidTokens, List<string> failureMessages, JToken commandFailures)
            : base(BuildMessage(requestedCount, createdOidTokens, failureMessages))
        {
            RequestedCount = requestedCount;
            CreatedOidTokens = createdOidTokens.AsReadOnly();
            FailureMessages = failureMessages.AsReadOnly();
            CommandFailures = commandFailures;
        }

        private static string BuildMessage(int requestedCount, List<string> createdOidTokens, List<string> failureMessages)
        {
            var summary = $"The asset API created {createdOidTokens.Count} of {requestedCount} requested asset(s)";
            if (createdOidTokens.Count > 0) summary += $" ({string.Join(", ", createdOidTokens)})";
            return failureMessages.Count > 0
                ? $"{summary}: {string.Join("; ", failureMessages)}"
                : $"{summary}, and the response reported no command failures.";
        }
    }

    public class SecurityException : V1Exception
    {
        public SecurityException(string message) : base(message) { }
        public SecurityException(string message, Exception inner) : base(message, inner) { }
    }

    public class AttachmentLengthException : V1Exception
    {
        public AttachmentLengthException(string message) : base(message) { }
        public AttachmentLengthException(string message, Exception inner) : base(message, inner) { }
    }
}