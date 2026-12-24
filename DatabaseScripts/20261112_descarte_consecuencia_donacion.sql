USE [ClinicaBancoSangre];
GO

/*
    Registra el descarte por consecuencias de la donación en Evaluacion.
    Nivel: 1 = Reacción Vasovagal Leve,
           2 = Reacción Vasovagal Moderado,
           3 = Reacción Vasovagal Severo.
    El script es idempotente: puede ejecutarse más de una vez sin duplicar columnas.
*/
IF COL_LENGTH(N'dbo.Evaluacion', N'DescarteDonacionNivelId') IS NULL
BEGIN
    ALTER TABLE dbo.Evaluacion
        ADD DescarteDonacionNivelId INT NULL;
END;
GO

IF COL_LENGTH(N'dbo.Evaluacion', N'DescarteDonacionObservacion') IS NULL
BEGIN
    ALTER TABLE dbo.Evaluacion
        ADD DescarteDonacionObservacion NVARCHAR(1000) NULL;
END;
GO

IF COL_LENGTH(N'dbo.Evaluacion', N'DescarteDonacionFecha') IS NULL
BEGIN
    ALTER TABLE dbo.Evaluacion
        ADD DescarteDonacionFecha DATETIME NULL;
END;
GO

IF COL_LENGTH(N'dbo.Evaluacion', N'DescarteDonacionUsuario') IS NULL
BEGIN
    ALTER TABLE dbo.Evaluacion
        ADD DescarteDonacionUsuario VARCHAR(100) NULL;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.check_constraints
    WHERE name = N'CK_Evaluacion_DescarteDonacionNivel'
      AND parent_object_id = OBJECT_ID(N'dbo.Evaluacion')
)
BEGIN
    ALTER TABLE dbo.Evaluacion
        ADD CONSTRAINT CK_Evaluacion_DescarteDonacionNivel
        CHECK (DescarteDonacionNivelId IS NULL OR DescarteDonacionNivelId BETWEEN 1 AND 3);
END;
GO
