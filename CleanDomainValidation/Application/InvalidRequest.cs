namespace CleanDomainValidation.Application;

/// <summary>
/// Contains everything that is wrong with a request
/// </summary>
/// <remarks>
/// Is only created by the builder. Use <see cref="Domain.Invalid"/> to report violations in the domain.
/// </remarks>
public sealed class InvalidRequest
{
    private readonly List<RequestViolation> _violations;
    
    /// <summary>
    /// All violations of the request, there is always at least one
    /// </summary>
    public IReadOnlyList<RequestViolation> Violations => _violations.AsReadOnly();
    
    internal bool HasViolations => _violations.Count > 0;
    
    internal InvalidRequest(params IEnumerable<RequestViolation> violations)
    {
        _violations = violations.ToList();
    }
    
    internal void Add(RequestViolation violation) => _violations.Add(violation);
    
    internal void Add(InvalidRequest other) => _violations.AddRange(other._violations);
}