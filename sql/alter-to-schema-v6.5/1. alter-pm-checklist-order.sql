BEGIN;

-- 1. Add column if it doesn't exist
ALTER TABLE pmo_ms.pm_checklist
ADD COLUMN IF NOT EXISTS display_order integer;

-- 2. Ensure default is set for future inserts
ALTER TABLE pmo_ms.pm_checklist
ALTER COLUMN display_order SET DEFAULT 0;

-- 3. Backfill ONLY rows that don't have a value
UPDATE pmo_ms.pm_checklist
SET display_order = 0
WHERE display_order IS NULL;

-- 4. Enforce NOT NULL (safe after backfill)
ALTER TABLE pmo_ms.pm_checklist
ALTER COLUMN display_order SET NOT NULL;

COMMIT;