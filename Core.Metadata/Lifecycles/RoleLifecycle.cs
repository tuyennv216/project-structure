namespace Core.Metadata.Lifecycles;

public abstract class RoleLifecycle
{
	private readonly Lazy<IReadOnlyDictionary<int, Role>> _rules;

	protected RoleLifecycle()
	{
		_rules = new Lazy<IReadOnlyDictionary<int, Role>>(() =>
			BuildRules().ToDictionary(
				kvp => kvp.Key,
				kvp => kvp.Value.ToRole()));
	}

	protected IReadOnlyDictionary<int, Role> Rules => _rules.Value;

	protected abstract IDictionary<int, RoleDefinition> BuildRules();

	/// <summary>
	/// Kiểm tra nếu vai trò hiện tại có thể thực hiện 1 hành động
	/// </summary>
	/// <param name="role"></param>
	/// <param name="action"></param>
	/// <returns></returns>
	public bool IsActionAllowed(int role, int action)
		=> Rules.TryGetValue(role, out var currentRole) && currentRole.Actions.Contains(action);

	/// <summary>
	/// Kiểm tra nếu vai trò hiện tại có thể truy cập 1 module
	/// </summary>
	/// <param name="role"></param>
	/// <param name="module"></param>
	/// <returns></returns>
	public bool IsModuleAllowed(int role, int module)
		=> Rules.TryGetValue(role, out var currentRole) && currentRole.Modules.Contains(module);

	/// <summary>
	/// Kiểm tra nếu có thể chuyển từ vai trò hiện tại sang 1 vai trò khác
	/// </summary>
	/// <param name="currentRole"></param>
	/// <param name="newRole"></param>
	/// <returns></returns>
	public bool IsRoleTransitionAllowed(int currentRole, int newRole)
		=> Rules.TryGetValue(newRole, out var role) && role.PreviousRoles.Contains(currentRole);

	protected sealed class RoleDefinition
	{
		public IEnumerable<int> PreviousRoles { get; init; } = [];
		public IEnumerable<int> Modules { get; init; } = [];
		public IEnumerable<int> Actions { get; init; } = [];

		internal Role ToRole() => new(
			PreviousRoles is not null ? [.. PreviousRoles] : [],
			Modules is not null ? [.. Modules] : [],
			Actions is not null ? [.. Actions] : []);
	}

	protected readonly record struct Role(
		HashSet<int> PreviousRoles,
		HashSet<int> Modules,
		HashSet<int> Actions);
}
