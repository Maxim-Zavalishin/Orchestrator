namespace Orchestrator.Domain.Enum;

/// <summary>
/// Возможные статусы задачи индексации.
/// </summary>
public enum JobStatus
{
	Queued,
	Running,
	Completed,
	Failed,
	Cancelled
}