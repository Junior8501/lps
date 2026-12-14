-- =========================================================
-- 5号位 dev DB seed：DemandProtection 释放联调测试数据
-- 数据库：APS_Production
-- 用途：让 4号位 verify-integration.mjs [E] 段能跑完端到端 release 流程
-- 日期：2026-09-15
--
-- 说明：
--   1. DemandSupplyHardLock 表当前 0 行，需 seed 数据供 release 联调
--   2. 按 31-0 裁决：释放只作用于 LockType='DEMAND_PROTECTION' 且 Status='ACTIVE' 的锁
--      STRICT_BINDING 锁不可释放（用于验证 partial failure）
--   3. SourcePlanVersionId 取当前已有 PlanVersion（实测最大 Id=340），仅作来源追溯，非 FK 强约束
-- =========================================================

-- 防御：避免重复 seed（按 DemandKey 判重，已存在则不重复插入）
IF NOT EXISTS (
    SELECT 1 FROM dbo.DemandSupplyHardLock
    WHERE DemandKey = 'ORDER_TEST_001_MAT001_F01'
)
BEGIN
    -- 2 条可释放的 DEMAND_PROTECTION（验证逐 lock partial success）
    INSERT INTO dbo.DemandSupplyHardLock
        (LockType, DemandType, DemandKey, SupplyType, SupplyKey, LockedQty,
         SourcePlanVersionId, Status, CreatedAt, CreatedBy)
    VALUES
        (N'DEMAND_PROTECTION', N'ORDER', N'ORDER_TEST_001_MAT001_F01', N'INVENTORY', N'INV_TEST_001_WH01', 50, 340, N'ACTIVE', SYSUTCDATETIME(), N'seed'),
        (N'DEMAND_PROTECTION', N'ORDER', N'ORDER_TEST_001_MAT001_F01', N'PI',        N'PI_TEST_001_WH01',    30, 340, N'ACTIVE', SYSUTCDATETIME(), N'seed');

    -- 1 条不可释放的 STRICT_BINDING（验证 partial failure 分支）
    INSERT INTO dbo.DemandSupplyHardLock
        (LockType, DemandType, DemandKey, SupplyType, SupplyKey, LockedQty,
         SourcePlanVersionId, Status, CreatedAt, CreatedBy)
    VALUES
        (N'STRICT_BINDING', N'ORDER', N'ORDER_TEST_002_MAT002_F01', N'PI', N'PI_TEST_002_WH01', 20, 340, N'ACTIVE', SYSUTCDATETIME(), N'seed');
END

-- 验证
SELECT
    Id, LockType, DemandKey, SupplyKey, LockedQty, Status, SourcePlanVersionId
FROM dbo.DemandSupplyHardLock
ORDER BY Id;
