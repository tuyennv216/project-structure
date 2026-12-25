using Core.Metadata.Lifecycles;
using Core.Metadata.Names;

namespace Pack.Information.Lifecycles;

public sealed class WorkshopLifecycle : StatusLifecycle
{
	public static class WorkshopStatus
	{
		public const int None = 0;
		public const int New = 1;
		public const int Modified = 2;
		public const int Ok = 3;

		public static readonly IReadOnlyList<int> All = [None, New, Modified, Ok];
	}

	public static class WorkshopActions
	{
		public const int ReadInfo = 7;
		public const int UpdateInfo = 8;
	}

	protected override IDictionary<int, ItemStateDefinition> BuildRules() => new Dictionary<int, ItemStateDefinition>
	{
		[WorkshopStatus.None] = new()
		{
			PreviousStatuses = [],
			Actions = [ActionNames.Create]
		},
		[WorkshopStatus.New] = new()
		{
			PreviousStatuses = [WorkshopStatus.None],
			Actions = [WorkshopActions.ReadInfo]
		},
		[WorkshopStatus.Modified] = new()
		{
			PreviousStatuses = [WorkshopStatus.Modified, WorkshopStatus.New, WorkshopStatus.Ok],
			Actions = [WorkshopActions.ReadInfo, WorkshopActions.UpdateInfo]
		},
		[WorkshopStatus.Ok] = new()
		{
			PreviousStatuses = [WorkshopStatus.New, WorkshopStatus.Modified],
			Actions = [WorkshopActions.ReadInfo]
		}
	};
}
