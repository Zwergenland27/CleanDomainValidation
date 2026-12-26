namespace CleanDomainValidation.Domain;

/// <summary>
/// Result of a failed validation
/// </summary>
/// <remarks>
/// This is the only failure that can consist of multiple reasons, since all violations of a request should be reported at once.
/// Start with an empty instance, add everything that is wrong and return it if <see cref="HasViolations"/> is set.
/// </remarks>
public sealed class Invalid
{
    private readonly List<Violation> _violations;
    
    /// <summary>
    /// All violations that were found so far
    /// </summary>
    public IReadOnlyList<Violation> Violations => _violations.AsReadOnly();
    
    /// <summary>
    /// Indicates that at least one violation was found
    /// </summary>
    public bool HasViolations => _violations.Count > 0;
    
    /// <summary>
    /// Create an instance that contains the given violations, or none if violations will be added later
    /// </summary>
    public Invalid(params IEnumerable<Violation> violations)
    {
        _violations = violations.ToList();
    }
    
    /// <summary>
    /// Create a failed validation with a single violation
    /// </summary>
    public Invalid(string code, string message) : this(new Violation(code, message)) { }
    
    /// <summary>
    /// Add a violation
    /// </summary>
    public void Add(Violation violation) => _violations.Add(violation);
    /// <summary>
    /// Add all violations of another failed validation
    /// </summary>
    public void Add(Invalid other) => _violations.AddRange(other._violations);
}