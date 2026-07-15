BEGIN;

-- 1. Add column if it doesn't exist
ALTER TABLE pmo_ms.pm_checklist
ADD COLUMN IF NOT EXISTS is_deleted boolean;

-- 2. Ensure default is set for future inserts
ALTER TABLE pmo_ms.pm_checklist
ALTER COLUMN is_deleted SET DEFAULT false;

-- 3. Backfill existing rows (only where NULL)
UPDATE pmo_ms.pm_checklist
SET is_deleted = false
WHERE is_deleted IS NULL;

-- 4. Enforce NOT NULL
ALTER TABLE pmo_ms.pm_checklist
ALTER COLUMN is_deleted SET NOT NULL;

COMMIT;