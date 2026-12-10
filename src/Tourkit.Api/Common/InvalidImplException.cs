namespace Tourkit.Api.Common;

/// <summary>Client truyền ?impl= không nằm trong danh sách phương án của endpoint → API trả 400 ProblemDetails.</summary>
public sealed class InvalidImplException(string impl, IReadOnlyList<string> allowed)
    : Exception($"Impl '{impl}' không hợp lệ. Giá trị hợp lệ: {string.Join(", ", allowed)}.")
{
    public string Impl { get; } = impl;

    public IReadOnlyList<string> Allowed { get; } = allowed;
}
