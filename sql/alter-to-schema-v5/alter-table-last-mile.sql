-- Rename table
ALTER TABLE pmo_ms.last_mile_audit
RENAME TO last_mile;

-- Rename constraints
ALTER TABLE pmo_ms.last_mile
RENAME CONSTRAINT fk_last_mile_audit_task TO fk_last_mile_task;

ALTER TABLE pmo_ms.last_mile
RENAME CONSTRAINT fk_last_mile_audit_device_audit TO fk_last_mile_device_audit;

ALTER TABLE pmo_ms.last_mile
RENAME CONSTRAINT fk_last_mile_audit_created_by TO fk_last_mile_created_by;

-- Rename indexes
ALTER INDEX IF EXISTS pmo_ms.idx_last_mile_audit_task_id
RENAME TO idx_last_mile_task_id;

ALTER INDEX IF EXISTS pmo_ms.idx_last_mile_audit_device_audit_id
RENAME TO idx_last_mile_device_audit_id;

ALTER INDEX IF EXISTS pmo_ms.idx_last_mile_audit_created_by
RENAME TO idx_last_mile_created_by;

ALTER INDEX IF EXISTS pmo_ms.idx_last_mile_audit_home_coordinate
RENAME TO idx_last_mile_home_coordinate;