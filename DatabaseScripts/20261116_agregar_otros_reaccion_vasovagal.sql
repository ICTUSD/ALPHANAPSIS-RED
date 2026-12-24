USE [ClinicaBancoSangre];
GO

/*
  Habilita "Otros" en las reacciones vasovagales de Evaluacion.
  Valores permitidos: 1 = Leve, 2 = Moderado, 3 = Severo, 4 = Otros.
*/
DECLARE @NombreConstraint SYSNAME;

SELECT @NombreConstraint = name
FROM sys.check_constraints
WHERE parent_object_id = OBJECT_ID(N'dbo.Evaluacion')
  AND definition LIKE N'%DescarteDonacionNivelId%';

IF @NombreConstraint IS NOT NULL
    EXEC(N'ALTER TABLE dbo.Evaluacion DROP CONSTRAINT ' + QUOTENAME(@NombreConstraint) + N';');

ALTER TABLE dbo.Evaluacion
    ADD CONSTRAINT CK_Evaluacion_DescarteDonacionNivel
    CHECK (DescarteDonacionNivelId IS NULL OR DescarteDonacionNivelId BETWEEN 1 AND 4);
GO
