namespace Core.Metadata.Lifecycles;

public abstract class StatusLifecycle
{
	private readonly Lazy<IReadOnlyDictionary<int, ItemState>> _rules;

	protected StatusLifecycle()
	{
		_rules = new Lazy<IReadOnlyDictionary<int, ItemState>>(() =>
			BuildRules().ToDictionary(
				kvp => kvp.Key,
				kvp => kvp.Value.ToItemState()));
	}

	protected IReadOnlyDictionary<int, ItemState> Rules => _rules.Value;

	protected abstract IDictionary<int, ItemStateDefinition> BuildRules();

	/// <summary>
	/// Kiểm tra nếu trạng thái hiện tại có thể thực hiện 1 hành động
	/// </summary>
	/// <param name="status"></param>
	/// <param name="action"></param>
	/// <returns></returns>
	public bool IsActionAllowed(int status, int action)
		=> Rules.TryGetValue(status, out var state) && state.Actions.Contains(action);

	/// <summary>
	/// Kiểm tra nếu trạng thái hiện tại có tất cả các từ khóa yêu cầu chỉ định
	/// </summary>
	/// <param name="status"></param>
	/// <param name="requirements"></param>
	/// <returns></returns>
	public bool HasRequirements(int status, params string[] requirements)
		=> requirements is not null
			&& Rules.TryGetValue(status, out var state)
			&& requirements.All(r => !string.IsNullOrWhiteSpace(r) && state.Requirements.Contains(r));

	/// <summary>
	/// Kiểm tra nếu trạng thái hiện tại có thể chuyển sang 1 trạng thái khác
	/// </summary>
	/// <param name="currentStatus"></param>
	/// <param name="newStatus"></param>
	/// <returns></returns>
	public bool IsStatusTransitionAllowed(int currentStatus, int newStatus)
		=> Rules.TryGetValue(newStatus, out var state) && state.PreviousStatuses.Contains(currentStatus);

	protected sealed class ItemStateDefinition
	{
		public IEnumerable<int> PreviousStatuses { get; init; } = [];
		public IEnumerable<int> Actions { get; init; } = [];
		public IEnumerable<string> Requirements { get; init; } = [];

		internal ItemState ToItemState() => new(
			PreviousStatuses is not null ? [.. PreviousStatuses] : [],
			Actions is not null ? [.. Actions] : [],
			Requirements is not null
				? new HashSet<string>(Requirements.Where(r => !string.IsNullOrWhiteSpace(r)), StringComparer.OrdinalIgnoreCase)
				: new HashSet<string>(StringComparer.OrdinalIgnoreCase));
	}

	protected readonly record struct ItemState(
		HashSet<int> PreviousStatuses,
		HashSet<int> Actions,
		HashSet<string> Requirements);
}