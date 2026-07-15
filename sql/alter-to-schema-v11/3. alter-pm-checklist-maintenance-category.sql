UPDATE pmo_ms.pm_checklist
SET maintenance_scopes = array_append(maintenance_scopes, 'POP')
WHERE cardinality(maintenance_scopes) = 0;