UPDATE pmo_ms.task
SET
    status = CASE
        WHEN status = 'in_progress' THEN 'completed'
        WHEN status = 'pending'     THEN 'cancelled'
        ELSE status
    END,
    completed_at = CASE
        WHEN status = 'in_progress' THEN NOW()
        ELSE completed_at
    END,
    updated_at = NOW()
WHERE task_type IN (
    'preventive_maintenance_1',
    'preventive_maintenance_3',
    'preventive_maintenance_6'
)
AND created_at >= TIMESTAMPTZ '2026-01-01 00:00:00+00'
AND created_at <  TIMESTAMPTZ '2026-06-01 00:00:00+00'
AND status IN ('pending', 'in_progress');