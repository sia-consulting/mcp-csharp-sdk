namespace ModelContextProtocol.Authentication;

/// <summary>
/// Provides an abstract base for retrieving and refreshing authorization tokens used for authenticated requests.
/// </summary>
/// <remarks>Implementations of this class are responsible for supplying valid tokens and handling token refresh
/// logic as required by the authentication scheme. This type is typically used in scenarios where secure access to
/// protected resources is required, such as API clients or service integrations.</remarks>
public abstract class AuthorizationTokenProvider
{
    /// <summary>
    /// Asynchronously retrieves a token container, which may contain authentication or access tokens required for
    /// subsequent operations.
    /// </summary>
    /// <param name="scopes">The list of authorization scopes to request for the token. These scopes define the permissions and access levels granted by the token.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the token retrieval operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a <see cref="TokenContainer"/>
    /// instance if a token is available; otherwise, <see langword="null"/>.</returns>
    public abstract Task<TokenContainer?> GetToken(string[] scopes, CancellationToken cancellationToken);
    /// <summary>
    /// Asynchronously refreshes an access token using the provided token information.
    /// </summary>
    /// <param name="token">The token container holding the current access and refresh tokens to be refreshed. Cannot be null.</param>
    /// <param name="scopes">The list of authorization scopes to request for the token. These scopes define the permissions and access levels granted by the token.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the refresh operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a new token container with refreshed
    /// tokens, or null if the refresh fails.</returns>
    public abstract Task<TokenContainer?> RefreshToken(TokenContainer token, string[] scopes, CancellationToken cancellationToken);
}
