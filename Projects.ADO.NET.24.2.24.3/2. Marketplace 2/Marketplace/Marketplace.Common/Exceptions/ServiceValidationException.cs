namespace Marketplace.Common.Exceptions;

/// <summary>Ошибка бизнес-валидации. Текст можно показывать пользователю.</summary>
public class ServiceValidationException : Exception
{
    public IReadOnlyList<string> Errors { get; }

    public ServiceValidationException(IEnumerable<string> errors)
        : base(string.Join(Environment.NewLine, errors))
    {
        Errors = errors.ToList();
    }

    public ServiceValidationException(string error) : this(new[] { error })
    {
    }
}
