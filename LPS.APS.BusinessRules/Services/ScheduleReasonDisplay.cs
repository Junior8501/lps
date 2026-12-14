namespace LPS.APS.BusinessRules.Services;

/// <summary>
/// 12-14 乙案（Owner 批准，2号位《ReasonCode转正回执》定稿）：**存储码不动、用户可读名在读面映射**——
/// 本表是排产解释账（`ScheduleExplanationFact`）原因码的**唯一显示映射源**（P02 概要列/P08 详情/导出共用）。
/// 码集=13（正式 2＋1号位 B8 出口 11，其中 3 码本版未触发按 12-14《回1号位函》补记并入）；
/// `RESOURCE_CAPACITY_WAIT`/`PRECEDENCE_WAIT` 走正式列，其余 11 码现由 `EvidenceJson.$.UpstreamReasonCode` 承载（§5.3 闸设计）。
/// ⚠ `PHASE5_MATERIAL_INSUFFICIENT` 与 15 码 `MATERIAL_SHORTAGE` **语义不同**（前者=任务被剔转未排，后者=已排任务延期），
///   显示名刻意区隔，勿合并。未知码⇒回显原码（不空不猜）。
/// </summary>
public static class ScheduleReasonDisplay
{
    /// <summary>主因优先级（越靠前越先展示；未列码排最后按频次）。</summary>
    public static readonly string[] Priority =
    {
        "PHASE2_INITIAL_SCHEDULE_FAILED",
        "BATCH_POLICY_CONFLICT",
        "BATCH_POLICY_MISSING",
        "BATCH_POLICY_STATE_UNAVAILABLE",
        "STAGE_SEQUENCE_CONFLICT",
        "PHASE4_REPAIR_FAILED",
        "PHASE4_PARTIAL_BATCH_UNSCHEDULED",
        "PHASE5_MATERIAL_INSUFFICIENT",
        "MISSING_PRODUCTION_DEPARTMENT_CONTEXT",
        "CALENDAR_COVERAGE_INSUFFICIENT",
        "PI_LEGAL_QTY_OVER_LIMIT",
        "RESOURCE_CAPACITY_WAIT",
        "PRECEDENCE_WAIT",
    };

    private static readonly Dictionary<string, string> DisplayMap = new(StringComparer.Ordinal)
    {
        ["PHASE2_INITIAL_SCHEDULE_FAILED"] = "初次排产未安置",
        ["BATCH_POLICY_CONFLICT"] = "拆批策略冲突",
        ["BATCH_POLICY_MISSING"] = "拆批策略缺失",
        ["BATCH_POLICY_STATE_UNAVAILABLE"] = "拆批策略状态不可用",
        ["STAGE_SEQUENCE_CONFLICT"] = "工序顺序冲突",
        ["PHASE4_REPAIR_FAILED"] = "补排修复失败",
        ["PHASE4_PARTIAL_BATCH_UNSCHEDULED"] = "部分批次未排",
        ["PHASE5_MATERIAL_INSUFFICIENT"] = "物料不足被剔除",
        ["MISSING_PRODUCTION_DEPARTMENT_CONTEXT"] = "生产部门上下文缺失",
        ["CALENDAR_COVERAGE_INSUFFICIENT"] = "资源日历覆盖不足",
        ["PI_LEGAL_QTY_OVER_LIMIT"] = "生产指示量超上限",
        ["RESOURCE_CAPACITY_WAIT"] = "资源容量等待",
        ["PRECEDENCE_WAIT"] = "前序工序等待",
    };

    /// <summary>存储码→用户可读名（未知码回显原码，禁空禁猜）。</summary>
    public static string Map(string? code)
        => string.IsNullOrWhiteSpace(code) ? string.Empty
            : DisplayMap.TryGetValue(code.Trim(), out var name) ? name : code.Trim();

    /// <summary>多码取主因：先按 <see cref="Priority"/>，同档按出现次数降序、码名字典序兜底（确定性）。</summary>
    public static string? PickPrimary(IEnumerable<(string Code, int Count)> codes)
    {
        string? best = null;
        var bestRank = int.MaxValue;
        var bestCount = -1;
        foreach (var (code, count) in codes)
        {
            var rank = Array.IndexOf(Priority, code);
            if (rank < 0) rank = Priority.Length;
            if (rank < bestRank || (rank == bestRank && count > bestCount)
                || (rank == bestRank && count == bestCount && (best is null || string.CompareOrdinal(code, best) < 0)))
            {
                best = code; bestRank = rank; bestCount = count;
            }
        }
        return best;
    }
}
