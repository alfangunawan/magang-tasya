-- 1. Drop existing check constraint
ALTER TABLE pmo_ms.preventive_maintenance
DROP CONSTRAINT IF EXISTS chk_pm_approval_status;

-- 2. Recreate check constraint including 'drafting'
ALTER TABLE pmo_ms.preventive_maintenance
ADD CONSTRAINT chk_pm_approval_status
CHECK (
    approval_status IN ('drafting','pending','rejected','approved')
);