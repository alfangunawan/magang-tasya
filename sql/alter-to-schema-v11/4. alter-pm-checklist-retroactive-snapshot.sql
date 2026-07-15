UPDATE pmo_ms.preventive_maintenance pm
SET checklist_snapshot = new_snapshot.snapshot
FROM (
    SELECT
        src.id,
        (
            SELECT jsonb_agg(
                jsonb_strip_nulls(
                    jsonb_build_object(
                        'step', item->>'step',
                        'subSteps',
                        CASE
                            WHEN jsonb_typeof(item->'subSteps') = 'array'
                                 AND jsonb_array_length(item->'subSteps') > 0
                            THEN (
                                SELECT jsonb_agg(
                                    jsonb_build_object(
                                        'step', sub_item->>'step'
                                    )
                                    ORDER BY sub_ordinality
                                )
                                FROM jsonb_array_elements(item->'subSteps')
                                    WITH ORDINALITY AS s(sub_item, sub_ordinality)
                            )
                        END
                    )
                )
                ORDER BY ordinality
            )
            FROM jsonb_array_elements(src.maintenance_details)
                WITH ORDINALITY AS t(item, ordinality)
        ) AS snapshot
    FROM pmo_ms.preventive_maintenance src
) new_snapshot
WHERE pm.id = new_snapshot.id
  AND pm.checklist_snapshot IS DISTINCT FROM new_snapshot.snapshot;