using Core.Metadata.Lifecycles;
using Core.Metadata.Names;

namespace Pack.Information.Lifecycles;

public sealed class CustomerLifecycle : StatusLifecycle
{
	public static class CustomerStatus
	{
		public const int None = 0;
		public const int New = 1;
		public const int Modified = 2;
		public const int Ok = 3;

		public static readonly IReadOnlyList<int> All = [None, New, Modified, Ok];
	}

	public static class CustomerActions
	{
		public const int ReadInfo = 7;
		public const int UpdateInfo = 8;
	}

	protected override IDictionary<int, ItemStateDefinition> BuildRules() => new Dictionary<int, ItemStateDefinition>
	{
		[CustomerStatus.None] = new()
		{
			PreviousStatuses = [],
			Actions = [ActionNames.Create]
		},
		[CustomerStatus.New] = new()
		{
			PreviousStatuses = [CustomerStatus.None],
			Actions = [CustomerActions.ReadInfo]
		},
		[CustomerStatus.Modified] = new()
		{
			PreviousStatuses = [CustomerStatus.Modified, CustomerStatus.New, CustomerStatus.Ok],
			Actions = [CustomerActions.ReadInfo, CustomerActions.UpdateInfo]
		},
		[CustomerStatus.Ok] = new()
		{
			PreviousStatuses = [CustomerStatus.New, CustomerStatus.Modified],
			Actions = [CustomerActions.ReadInfo]
		}
	};
}