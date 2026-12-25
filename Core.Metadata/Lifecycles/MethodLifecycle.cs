namespace Core.Metadata.Lifecycles
{
	public static class MethodStatus
	{
		public const int Draft = 1;
		public const int Pending = 2;
		public const int Settled = 3;
		public const int Cancelled = 4;
	}

	public abstract class MethodState
	{
		public int Status { get; set; }
		public int RetryCount { get; set; }
		public string? ErrorCode { get; set; }
		public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
		public IReadOnlyList<string> Requirements { get; set; } = [];

		public Stack<MethodState> Chains { get; set; } = new Stack<MethodState>();
		public List<string> Histories { get; set; } = new List<string>();

		public abstract void Approve(MethodState state);
		public abstract void Reverse(MethodState state);
		public abstract void Timeout(MethodState state);
	}

	public class TemplateDraftItemState : MethodState
	{
		public string Data { get; set; } = "Draft data";

		public override void Approve(MethodState state)
		{
			state.Status = MethodStatus.Draft;
			state.Timestamp = DateTimeOffset.UtcNow;

			state.Chains.Push(this);
			state.Histories.Add("Draft.Approve");
		}

		public override void Reverse(MethodState state)
		{
			state.Status = MethodStatus.Cancelled;
			state.Timestamp = DateTimeOffset.UtcNow;

			var previous = state.Chains.Pop();
			previous?.Reverse(state);
			state.Histories.Add("Draft.Reverse");
		}

		public override void Timeout(MethodState state)
		{
			state.Status = MethodStatus.Cancelled;
			state.RetryCount++;
			state.Timestamp = DateTimeOffset.UtcNow;
			state.Histories.Add("Draft.Timeout");
		}
	}

	public class TemplatePendingItemState : MethodState
	{
		public string Data { get; set; } = "Pending data";

		public override void Approve(MethodState state)
		{
			state.Status = MethodStatus.Settled;
			state.Timestamp = DateTimeOffset.UtcNow;

			state.Chains.Push(this);
			state.Histories.Add("Pending.Approve");
		}

		public override void Reverse(MethodState state)
		{
			state.Status = MethodStatus.Cancelled;
			state.Timestamp = DateTimeOffset.UtcNow;

			var previous = state.Chains.Pop();
			previous?.Reverse(state);
			state.Histories.Add("Pending.Reverse");
		}

		public override void Timeout(MethodState state)
		{
			state.Status = MethodStatus.Cancelled;
			state.RetryCount++;
			state.Timestamp = DateTimeOffset.UtcNow;
			
			state.Histories.Add("Pending.Timeout");
		}
	}
}
