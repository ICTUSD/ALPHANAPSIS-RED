/*
   PRONAHEBAS - Cuadros XII/XIII: uso de hemocomponentes.
   Corrige el conteo de pacientes y consolida las salidas por fecha de movimiento.
*/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[sp_ReporteCuadro_XII_XIII_UsoHemo]
    @Year INT,
    @Month INT,
    @Day INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Desde DATE = DATEFROMPARTS(@Year, @Month, 1);
    DECLARE @Hasta DATE = DATEADD(MONTH, 1, @Desde);

    ;WITH RangosEdad AS
    (
        SELECT 1 AS RangoEdadId, '<5 a' AS Descripcion UNION ALL
        SELECT 2, '5-9 a' UNION ALL
        SELECT 3, '10-19 a' UNION ALL
        SELECT 4, '20-34 a' UNION ALL
        SELECT 5, '35-49 a' UNION ALL
        SELECT 6, '50-64 a' UNION ALL
        SELECT 7, '>64 a'
    ),
    Uso AS
    (
        SELECT
            CASE
                WHEN ISNULL(rmov.Edad, 0) > 0 THEN CONVERT(INT, rmov.Edad)
                ELSE ISNULL(dbo.CalcEdad(rec.FechaNacimiento, ev.FechaCreacion), 0)
            END AS Edad,
            rmov.ReceptorId,
            bsf.HemocomponenteId,
            hemo.Nombre AS HemocomponenteNombre
        FROM ReceptorMovimiento rmov
        INNER JOIN AlmacenMovimiento alm ON rmov.AlmacenMovimientoId = alm.AlmacenMovimientoId
        INNER JOIN AlmacenRegistro almr ON alm.AlmacenRegistroId = almr.AlmacenRegistroId
        INNER JOIN BSFraccionamiento bsf ON almr.BSFraccionamientoId = bsf.BSFraccionamientoId
        INNER JOIN BSAnalisis bs ON bsf.BSAnalisisId = bs.BSAnalisisId
        INNER JOIN Evaluacion ev ON bs.EvaluacionId = ev.EvaluacionId
        INNER JOIN Receptor rec ON rmov.ReceptorId = rec.ReceptorId
        LEFT JOIN Hemocomponente hemo ON bsf.HemocomponenteId = hemo.HemocomponenteId
        WHERE alm.TipoAlmacenMovimientoId = 2
          AND alm.FechaMovimiento >= @Desde
          AND alm.FechaMovimiento < @Hasta
          AND (@Day = 0 OR DAY(alm.FechaMovimiento) = @Day)
          AND rec.InstitucionId IS NULL
    ),
    UsoPorRango AS
    (
        SELECT
            CASE
                WHEN Edad < 5 THEN 1
                WHEN Edad BETWEEN 5 AND 9 THEN 2
                WHEN Edad BETWEEN 10 AND 19 THEN 3
                WHEN Edad BETWEEN 20 AND 34 THEN 4
                WHEN Edad BETWEEN 35 AND 49 THEN 5
                WHEN Edad BETWEEN 50 AND 64 THEN 6
                WHEN Edad >= 65 THEN 7
            END AS RangoEdadId,
            ReceptorId,
            HemocomponenteId,
            HemocomponenteNombre
        FROM Uso
    ),
    Agregado AS
    (
        SELECT
            RangoEdadId,
            COUNT(DISTINCT ReceptorId) AS NroPaciente,
            SUM(CASE WHEN HemocomponenteId = 8 THEN 1 ELSE 0 END) AS SangreTotal,
            SUM(CASE WHEN HemocomponenteId IN (1, 9) THEN 1 ELSE 0 END) AS GR,
            SUM(CASE WHEN HemocomponenteId = 2 THEN 1 ELSE 0 END) AS PLASMA,
            SUM(CASE WHEN HemocomponenteId = 4 THEN 1 ELSE 0 END) AS CRIO,
            SUM(CASE WHEN HemocomponenteId = 3 THEN 1 ELSE 0 END) AS PLQ,
            SUM(CASE WHEN HemocomponenteId IN (6, 7) THEN 1 ELSE 0 END) AS AFEPLQ,
            SUM(CASE WHEN HemocomponenteNombre LIKE '%AFERESIS%' AND HemocomponenteNombre LIKE '%GLOBULO%' THEN 1 ELSE 0 END) AS AFEGR
        FROM UsoPorRango
        WHERE RangoEdadId IS NOT NULL
        GROUP BY RangoEdadId
    ),
    Detalle AS
    (
        SELECT
            rango.RangoEdadId AS Orden,
            rango.Descripcion,
            ISNULL(agregado.NroPaciente, 0) AS NroPaciente,
            ISNULL(agregado.SangreTotal, 0) AS SangreTotal,
            ISNULL(agregado.GR, 0) AS GR,
            ISNULL(agregado.PLASMA, 0) AS PLASMA,
            ISNULL(agregado.CRIO, 0) AS CRIO,
            ISNULL(agregado.PLQ, 0) AS PLQ,
            ISNULL(agregado.AFEPLQ, 0) AS AFEPLQ,
            ISNULL(agregado.AFEGR, 0) AS AFEGR
        FROM RangosEdad rango
        LEFT JOIN Agregado agregado ON rango.RangoEdadId = agregado.RangoEdadId
    ),
    Resultado AS
    (
        SELECT Orden, Descripcion, NroPaciente, SangreTotal, GR, PLASMA, CRIO, PLQ, AFEPLQ, AFEGR, CAST(0 AS BIT) AS FilaTotal,
               SangreTotal + GR + PLASMA + CRIO + PLQ + AFEPLQ + AFEGR AS Total
        FROM Detalle
        UNION ALL
        SELECT 8, 'TOTAL', SUM(NroPaciente), SUM(SangreTotal), SUM(GR), SUM(PLASMA), SUM(CRIO), SUM(PLQ), SUM(AFEPLQ), SUM(AFEGR), CAST(1 AS BIT),
               SUM(SangreTotal + GR + PLASMA + CRIO + PLQ + AFEPLQ + AFEGR)
        FROM Detalle
    )
    SELECT Descripcion, NroPaciente, SangreTotal, GR, PLASMA, CRIO, PLQ, AFEPLQ, AFEGR, FilaTotal, Total
    FROM Resultado
    ORDER BY Orden;
END
GO
