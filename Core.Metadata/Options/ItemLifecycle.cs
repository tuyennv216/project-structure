namespace Core.Metadata.Options;

public abstract class ItemLifecycle
{
	private readonly Lazy<IReadOnlyDictionary<int, ItemState>> _rules;

	protected ItemLifecycle()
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

		internal ItemState ToItemState() => new(
			PreviousStatuses is not null ? [.. PreviousStatuses] : [],
			Actions is not null ? [.. Actions] : []);
	}

	protected readonly record struct ItemState(
		HashSet<int> PreviousStatuses,
		HashSet<int> Actions);
}