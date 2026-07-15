-- =========================================
-- task polymorphic association migration
-- site (preventive / corrective maintenance)
-- isp_acquisition_area (audit_isp_acquisition)
-- =========================================

BEGIN;

-- 1. add column for isp acquisition area
ALTER TABLE pmo_ms.task
ADD COLUMN IF NOT EXISTS isp_acquisition_area_id uuid;

-- 2. allow site_id to be nullable
ALTER TABLE pmo_ms.task
ALTER COLUMN site_id DROP NOT NULL;

-- 3. foreign key to isp_acquisition_area
DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM pg_constraint
        WHERE conname = 'fk_task_isp_acquisition_area'
        AND conrelid = 'pmo_ms.task'::regclass
    ) THEN
        ALTER TABLE pmo_ms.task
        ADD CONSTRAINT fk_task_isp_acquisition_area
        FOREIGN KEY (isp_acquisition_area_id)
        REFERENCES pmo_ms.isp_acquisition_area(id)
        ON DELETE CASCADE;
    END IF;
END
$$;

-- 4. polymorphic constraint
DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM pg_constraint
        WHERE conname = 'chk_task_target'
        AND conrelid = 'pmo_ms.task'::regclass
    ) THEN
        ALTER TABLE pmo_ms.task
        ADD CONSTRAINT chk_task_target
        CHECK (
            (
                task_type = 'audit_isp_acquisition'
                AND isp_acquisition_area_id IS NOT NULL
                AND site_id IS NULL
            )
            OR
            (
                task_type <> 'audit_isp_acquisition'
                AND site_id IS NOT NULL
                AND isp_acquisition_area_id IS NULL
            )
        );
    END IF;
END
$$;

-- 5. index for isp acquisition joins
CREATE INDEX IF NOT EXISTS idx_task_isp_acquisition_area
ON pmo_ms.task (isp_acquisition_area_id);

COMMIT;