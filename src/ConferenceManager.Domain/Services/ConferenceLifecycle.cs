using ConferenceManager.Domain.Enums;
using ConferenceManager.Domain.Exceptions;

namespace ConferenceManager.Domain.Services;

/// <summary>
/// Политика жизненного цикла конференции: какие переходы между статусами допустимы.
/// </summary>
public static class ConferenceLifecycle
{
    private static readonly Dictionary<ConferenceStatus, ConferenceStatus[]> Map = new()
    {
        [ConferenceStatus.Draft] = new[] { ConferenceStatus.CallForPapers },
        [ConferenceStatus.CallForPapers] = new[] { ConferenceStatus.Review, ConferenceStatus.Draft },
        [ConferenceStatus.Review] = new[] { ConferenceStatus.InProgress, ConferenceStatus.CallForPapers },
        [ConferenceStatus.InProgress] = new[] { ConferenceStatus.Completed },
        [ConferenceStatus.Completed] = Array.Empty<ConferenceStatus>()
    };

    /// <summary>Все допустимые переходы (используется в API и интерфейсе).</summary>
    public static IReadOnlyDictionary<ConferenceStatus, ConferenceStatus[]> Transitions => Map;

    public static bool CanTransition(ConferenceStatus from, ConferenceStatus to)
        => Map.TryGetValue(from, out var targets) && targets.Contains(to);

    public static IReadOnlyList<ConferenceStatus> AllowedTargets(ConferenceStatus from)
        => Map.TryGetValue(from, out var targets) ? targets : Array.Empty<ConferenceStatus>();

    public static void EnsureTransition(ConferenceStatus from, ConferenceStatus to)
    {
        if (from == to)
            throw new DomainException($"Конференция уже находится в статусе «{from.ToRussian()}».");

        if (!CanTransition(from, to))
            throw new DomainException(
                $"Переход «{from.ToRussian()}» → «{to.ToRussian()}» недопустим. " +
                $"Доступные статусы: {string.Join(", ", AllowedTargets(from).Select(ToRussianSafe))}.");
    }

    private static string ToRussianSafe(ConferenceStatus s) => $"«{s.ToRussian()}»";
}
