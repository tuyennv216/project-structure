namespace Core.Metadata.Lifecycles;

public abstract class LevelLifecycle
{
	private static readonly HashSet<string> EmptyRequirements = new(StringComparer.OrdinalIgnoreCase);
	private readonly Lazy<IReadOnlyDictionary<int, Level>> _rules;

	protected LevelLifecycle()
	{
		_rules = new Lazy<IReadOnlyDictionary<int, Level>>(() =>
			BuildRules().ToDictionary(
				kvp => kvp.Key,
				kvp => kvp.Value.ToLevel()));
	}

	protected IReadOnlyDictionary<int, Level> Rules => _rules.Value;

	protected abstract IDictionary<int, LevelDefinition> BuildRules();

	/// <summary>
	/// Lấy danh sách từ khóa yêu cầu của cấp độ hiện tại
	/// </summary>
	/// <param name="level"></param>
	/// <returns></returns>
	public IReadOnlySet<string> GetRequirements(int level)
		=> Rules.TryGetValue(level, out var currentLevel) ? currentLevel.Requirements : EmptyRequirements;

	/// <summary>
	/// Kiểm tra nếu cấp độ hiện tại có tất cả các từ khóa yêu cầu chỉ định
	/// </summary>
	/// <param name="level"></param>
	/// <param name="requirements"></param>
	/// <returns></returns>
	public bool HasRequirements(int level, params string[] requirements)
		=> requirements is not null
			&& Rules.TryGetValue(level, out var currentLevel)
			&& requirements.All(r => !string.IsNullOrWhiteSpace(r) && currentLevel.Requirements.Contains(r));

	/// <summary>
	/// Kiểm tra nếu có thể chuyển từ cấp độ hiện tại sang 1 cấp độ khác
	/// </summary>
	/// <param name="currentLevel"></param>
	/// <param name="newLevel"></param>
	/// <returns></returns>
	public bool IsLevelTransitionAllowed(int currentLevel, int newLevel)
		=> Rules.TryGetValue(newLevel, out var level) && level.PreviousLevels.Contains(currentLevel);

	protected sealed class LevelDefinition
	{
		public IEnumerable<int> PreviousLevels { get; init; } = [];
		public IEnumerable<string> Requirements { get; init; } = [];

		internal Level ToLevel() => new(
			PreviousLevels is not null ? [.. PreviousLevels] : [],
			Requirements is not null
				? new HashSet<string>(Requirements.Where(r => !string.IsNullOrWhiteSpace(r)), StringComparer.OrdinalIgnoreCase)
				: new HashSet<string>(StringComparer.OrdinalIgnoreCase));
	}

	protected readonly record struct Level(
		HashSet<int> PreviousLevels,
		HashSet<string> Requirements);
}
