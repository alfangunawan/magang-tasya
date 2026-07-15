ALTER TABLE pmo_ms.task
DROP CONSTRAINT IF EXISTS chk_task_completed_status;

ALTER TABLE pmo_ms.task
ADD CONSTRAINT chk_task_completed_status
CHECK (
    completed_at IS NULL
    OR status IN ('completed', 'in_progress')
);