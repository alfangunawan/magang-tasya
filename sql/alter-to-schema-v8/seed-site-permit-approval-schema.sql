INSERT INTO pmo_ms.site_permit_approval_schema (
    permit_category,
    approval_line
)
VALUES
(
    'ms_persada',
    ARRAY[
        '019e463e-d52e-7922-ae9b-8d1323aee3d3'::uuid
    ]
),
(
    'project_rollout',
    ARRAY[
        '019e5a0c-a42e-71da-9684-4b378b56af97'::uuid,
        '019e463e-d52e-7922-ae9b-8d1323aee3d3'::uuid
    ]
),
(
    'ms_osp',
    ARRAY[
        '019e5a0d-50c1-7d38-bc73-6227066e3b68'::uuid,
        '019e463e-d52e-7922-ae9b-8d1323aee3d3'::uuid
    ]
),
(
    'ftth_pmo',
    ARRAY[
        '019e5a19-721b-77a7-8b8e-0bc71b8c8a4e'::uuid,
        '019e463e-d52e-7922-ae9b-8d1323aee3d3'::uuid
    ]
)

-- DEBUG APPROVAL LINE:
-- ON CONFLICT (permit_category)
-- DO UPDATE SET
--     approval_line = EXCLUDED.approval_line;


-- SELECT
--     spas.id,
--     spas.permit_category,
--     approver.user_id,
--     approver.full_name,
--     approver.ordinal_position
-- FROM pmo_ms.site_permit_approval_schema AS spas
-- CROSS JOIN LATERAL (
--     SELECT
--         ua.id AS user_id,
--         ua.full_name,
--         ordinality AS ordinal_position
--     FROM unnest(spas.approval_line)
--         WITH ORDINALITY AS approval(user_id, ordinality)
--     INNER JOIN pmo_ms.user_account AS ua
--         ON ua.id = approval.user_id
-- ) AS approver
-- ORDER BY
--     spas.permit_category,
--     approver.ordinal_position;