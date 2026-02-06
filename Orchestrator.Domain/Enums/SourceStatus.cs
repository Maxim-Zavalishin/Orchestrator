namespace Orchestrator.Domain.Enum;

/// <summary>
/// Возможные статусы источника.
/// </summary>
public enum SourceStatus
{
	NeverIndexed,
	Indexing,
	Indexed,
	Failed
}