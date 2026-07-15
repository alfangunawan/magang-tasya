ALTER TABLE pmo_ms.preventive_maintenance
ADD COLUMN IF NOT EXISTS checklist_snapshot jsonb;