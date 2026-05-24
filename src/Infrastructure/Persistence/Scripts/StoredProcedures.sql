-- =====================================================================
-- Crear esquemas si no existen
-- =====================================================================
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'SEG')
    EXEC('CREATE SCHEMA SEG');
GO
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'PAR')
    EXEC('CREATE SCHEMA PAR');
GO
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'OPE')
    EXEC('CREATE SCHEMA OPE');
GO
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'AUD')
    EXEC('CREATE SCHEMA AUD');
GO

-- =====================================================================
-- SP 1: Habitaciones disponibles en un rango de fechas
-- =====================================================================
CREATE OR ALTER PROCEDURE sp_HabitacionesDisponibles
    @FechaInicio DATE,
    @FechaFin    DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        h.Id            AS HabitacionId,
        h.Nombre        AS NombreHabitacion,
        h.Numero        AS NumeroHabitacion,
        h.Descripcion,
        h.CapacidadPersonas,
        a.Id            AS AlojamientoId,
        a.Nombre        AS NombreAlojamiento,
        a.Numero        AS NumeroAlojamiento,
        a.TipoAlojamiento,
        s.Id            AS SedeId,
        s.Nombre        AS NombreSede,
        s.Ciudad
    FROM OPE.Habitaciones h
    INNER JOIN OPE.Alojamientos a ON a.Id = h.AlojamientoId
    INNER JOIN OPE.Sedes        s ON s.Id = a.SedeId
    WHERE h.IsActive = 1
      AND a.IsActive = 1
      AND s.IsActive = 1
      AND h.Id NOT IN (
            SELECT dr.HabitacionId
            FROM OPE.DetallesReserva dr
            INNER JOIN OPE.Reservas r ON r.Id = dr.ReservaId
            WHERE r.Estado != 3  -- 3 = Cancelada
              AND r.IsActive = 1
              AND (
                    r.FechaInicio < @FechaFin
                AND r.FechaFin   > @FechaInicio
              )
      );
END;
GO

-- =====================================================================
-- SP 2: Habitaciones disponibles en un rango de fechas y numero de personas
-- =====================================================================
CREATE OR ALTER PROCEDURE sp_HabitacionesDisponiblesPorPersonas
    @FechaInicio   DATE,
    @FechaFin      DATE,
    @NumPersonas   INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        h.Id            AS HabitacionId,
        h.Nombre        AS NombreHabitacion,
        h.Numero        AS NumeroHabitacion,
        h.Descripcion,
        h.CapacidadPersonas,
        a.Id            AS AlojamientoId,
        a.Nombre        AS NombreAlojamiento,
        a.Numero        AS NumeroAlojamiento,
        a.TipoAlojamiento,
        a.CapacidadMaxima AS CapacidadAlojamiento,
        s.Id            AS SedeId,
        s.Nombre        AS NombreSede,
        s.Ciudad
    FROM OPE.Habitaciones h
    INNER JOIN OPE.Alojamientos a ON a.Id = h.AlojamientoId
    INNER JOIN OPE.Sedes        s ON s.Id = a.SedeId
    WHERE h.IsActive = 1
      AND a.IsActive = 1
      AND s.IsActive = 1
      AND a.CapacidadMaxima >= @NumPersonas
      AND h.Id NOT IN (
            SELECT dr.HabitacionId
            FROM OPE.DetallesReserva dr
            INNER JOIN OPE.Reservas r ON r.Id = dr.ReservaId
            WHERE r.Estado != 3
              AND r.IsActive = 1
              AND (
                    r.FechaInicio < @FechaFin
                AND r.FechaFin   > @FechaInicio
              )
      );
END;
GO

-- =====================================================================
-- SP 3: Ver tarifas segun sitio, temporada, personas y alojamiento
-- =====================================================================
CREATE OR ALTER PROCEDURE sp_VerTarifas
    @SedeId         INT  = NULL,
    @TemporadaId    INT  = NULL,
    @NumPersonas    INT  = NULL,
    @AlojamientoId  INT  = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        t.Id                    AS TarifaId,
        s.Id                    AS SedeId,
        s.Nombre                AS NombreSede,
        s.Ciudad,
        a.Id                    AS AlojamientoId,
        a.Nombre                AS NombreAlojamiento,
        a.Numero                AS NumeroAlojamiento,
        a.TipoAlojamiento,
        tp.Id                   AS TemporadaId,
        tp.Nombre               AS NombreTemporada,
        tp.Tipo                 AS TipoTemporada,
        tp.FechaInicio          AS TemporadaInicio,
        tp.FechaFin             AS TemporadaFin,
        t.NumeroPersonasMin,
        t.NumeroPersonasMax,
        t.PrecioNoche,
        t.PrecioPersonaAdicional
    FROM OPE.Tarifas t
    INNER JOIN OPE.Sedes        s  ON s.Id  = t.SedeId
    INNER JOIN OPE.Alojamientos a  ON a.Id  = t.AlojamientoId
    INNER JOIN OPE.Temporadas   tp ON tp.Id = t.TemporadaId
    WHERE t.IsActive  = 1
      AND s.IsActive  = 1
      AND a.IsActive  = 1
      AND tp.IsActive = 1
      AND (@SedeId        IS NULL OR t.SedeId        = @SedeId)
      AND (@TemporadaId   IS NULL OR t.TemporadaId   = @TemporadaId)
      AND (@AlojamientoId IS NULL OR t.AlojamientoId = @AlojamientoId)
      AND (@NumPersonas   IS NULL OR (
                @NumPersonas BETWEEN t.NumeroPersonasMin AND t.NumeroPersonasMax
           ))
    ORDER BY s.Nombre, a.Numero, tp.Tipo;
END;
GO

-- =====================================================================
-- SP 4: Calcular tarifa total de una reserva
-- =====================================================================
CREATE OR ALTER PROCEDURE sp_CalcularTarifa
    @SedeId           INT,
    @AlojamientoId    INT,
    @NumHabitaciones  INT,
    @NumPersonas      INT,
    @FechaInicio      DATE,
    @FechaFin         DATE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @NumNoches         INT;
    DECLARE @TemporadaId       INT;
    DECLARE @PrecioNoche       DECIMAL(18,2);
    DECLARE @PrecioAdicional   DECIMAL(18,2);
    DECLARE @PersonasBase      INT;
    DECLARE @PersonasExtra     INT;
    DECLARE @TotalBase         DECIMAL(18,2);
    DECLARE @TotalAdicional    DECIMAL(18,2);
    DECLARE @TotalFinal        DECIMAL(18,2);

    SET @NumNoches = DATEDIFF(DAY, @FechaInicio, @FechaFin);

    -- Buscar la temporada activa que contenga el rango de fechas
    SELECT TOP 1 @TemporadaId = Id
    FROM OPE.Temporadas
    WHERE IsActive = 1
      AND @FechaInicio >= FechaInicio
      AND @FechaFin    <= FechaFin
    ORDER BY Tipo DESC; -- prioridad: Alta > Especial > Baja

    -- Obtener tarifa correspondiente
    SELECT TOP 1
        @PrecioNoche     = t.PrecioNoche,
        @PrecioAdicional = t.PrecioPersonaAdicional,
        @PersonasBase    = t.NumeroPersonasMax
    FROM OPE.Tarifas t
    WHERE t.IsActive       = 1
      AND t.SedeId         = @SedeId
      AND t.AlojamientoId  = @AlojamientoId
      AND t.TemporadaId    = @TemporadaId
      AND @NumPersonas BETWEEN t.NumeroPersonasMin AND t.NumeroPersonasMax;

    IF @PrecioNoche IS NULL
    BEGIN
        SELECT
            NULL AS TarifaId,
            0    AS TotalBase,
            0    AS TotalAdicional,
            0    AS TotalFinal,
            0    AS NumNoches,
            'No se encontro tarifa para los parametros indicados' AS Mensaje;
        RETURN;
    END;

    SET @PersonasExtra   = CASE WHEN @NumPersonas > @PersonasBase THEN @NumPersonas - @PersonasBase ELSE 0 END;
    SET @TotalBase       = @PrecioNoche * @NumHabitaciones * @NumNoches;
    SET @TotalAdicional  = @PrecioAdicional * @PersonasExtra * @NumNoches;
    SET @TotalFinal      = @TotalBase + @TotalAdicional;

    SELECT
        @TemporadaId     AS TemporadaId,
        @NumNoches       AS NumNoches,
        @NumHabitaciones AS NumHabitaciones,
        @NumPersonas     AS NumPersonas,
        @PersonasExtra   AS PersonasAdicionales,
        @PrecioNoche     AS PrecioNochePorHabitacion,
        @PrecioAdicional AS PrecioPersonaAdicional,
        @TotalBase       AS TotalBase,
        @TotalAdicional  AS TotalAdicional,
        @TotalFinal      AS TotalFinal,
        'OK'             AS Mensaje;
END;
GO
