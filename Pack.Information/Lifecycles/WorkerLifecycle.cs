using Core.Metadata.Lifecycles;
using Core.Metadata.Names;

namespace Pack.Information.Lifecycles;

public sealed class WorkerLifecycle : StatusLifecycle
{
	public static class WorkerStatus
	{
		public const int None = 0;
		public const int New = 1;
		public const int Modified = 2;
		public const int Ok = 3;

		public static readonly IReadOnlyList<int> All = [None, New, Modified, Ok];
	}

	public static class WorkerActions
	{
		public const int ReadInfo = 7;
		public const int UpdateInfo = 8;
	}

	protected override IDictionary<int, ItemStateDefinition> BuildRules() => new Dictionary<int, ItemStateDefinition>
	{
		[WorkerStatus.None] = new()
		{
			PreviousStatuses = [],
			Actions = [ActionNames.Create]
		},
		[WorkerStatus.New] = new()
		{
			PreviousStatuses = [WorkerStatus.None],
			Actions = [WorkerActions.ReadInfo]
		},
		[WorkerStatus.Modified] = new()
		{
			PreviousStatuses = [WorkerStatus.Modified, WorkerStatus.New, WorkerStatus.Ok],
			Actions = [WorkerActions.ReadInfo, WorkerActions.UpdateInfo]
		},
		[WorkerStatus.Ok] = new()
		{
			PreviousStatuses = [WorkerStatus.New, WorkerStatus.Modified],
			Actions = [WorkerActions.ReadInfo]
		}
	};
}
