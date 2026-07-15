ALTER TABLE pmo_ms.pm_checklist
ADD COLUMN IF NOT EXISTS step_reference_id uuid;

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM pg_constraint
        WHERE conname = 'fk_pm_checklist_step_reference_id'
    ) THEN
        ALTER TABLE pmo_ms.pm_checklist
        ADD CONSTRAINT fk_pm_checklist_step_reference_id
            FOREIGN KEY (step_reference_id)
            REFERENCES pmo_ms.pm_checklist(id);
    END IF;
END $$;