USE gestion_comercial;

SELECT
    COMPONENTE,
    ACTUAL,
    ESPERADO,

    CASE
        WHEN ACTUAL = ESPERADO THEN 'OK'
        ELSE 'REVISAR'
    END AS ESTADO

FROM (

    SELECT
        'TABLAS' AS COMPONENTE,
        COUNT(*) AS ACTUAL,
        3 AS ESPERADO
    FROM information_schema.TABLES
    WHERE TABLE_SCHEMA = 'gestion_comercial'
    AND TABLE_TYPE = 'BASE TABLE'

    UNION ALL

    SELECT 'CAMPOS', COUNT(*), 29
    FROM information_schema.COLUMNS
    WHERE TABLE_SCHEMA = 'gestion_comercial'

    UNION ALL

    SELECT 'FUNCIONES', COUNT(*), 2
    FROM information_schema.ROUTINES
    WHERE ROUTINE_SCHEMA = 'gestion_comercial'
    AND ROUTINE_TYPE = 'FUNCTION'

    UNION ALL

    SELECT 'TRIGGERS', COUNT(*), 2
    FROM information_schema.TRIGGERS
    WHERE TRIGGER_SCHEMA = 'gestion_comercial'

    UNION ALL

    SELECT 'CLAVES PRIMARIAS', COUNT(*), 3
    FROM information_schema.TABLE_CONSTRAINTS
    WHERE TABLE_SCHEMA = 'gestion_comercial'
    AND CONSTRAINT_TYPE = 'PRIMARY KEY'

    UNION ALL

    SELECT 'CLAVES FORANEAS', COUNT(*), 2
    FROM information_schema.TABLE_CONSTRAINTS
    WHERE TABLE_SCHEMA = 'gestion_comercial'
    AND CONSTRAINT_TYPE = 'FOREIGN KEY'

) AS auditoria;