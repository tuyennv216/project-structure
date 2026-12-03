namespace Core.Monitor.Cases.Workflows
{
	internal class WorkflowNeedState
	{
		public bool NeedState(string Workflow, string NextState, string TargetState)
		{
			if (string.IsNullOrEmpty(NextState))
				return true;

			return Workflow.IndexOf(NextState) == Workflow.IndexOf(TargetState);
		}
	}
}
