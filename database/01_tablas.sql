USE PracticaDb;
GO

/* ===== TABLAS ===== */

IF OBJECT_ID('dbo.Clientes') IS NULL
CREATE TABLE dbo.Clientes (
    Id      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Clientes PRIMARY KEY,
    Nombre  NVARCHAR(100) NOT NULL,
    Email   NVARCHAR(150) NOT NULL,
    Activo  BIT NOT NULL CONSTRAINT DF_Clientes_Activo DEFAULT 1
);
GO

IF OBJECT_ID('dbo.Promociones') IS NULL
CREATE TABLE dbo.Promociones (
    Id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Promociones PRIMARY KEY,
    Nombre      NVARCHAR(100) NOT NULL,
    Descuento   DECIMAL(5,2) NOT NULL
        CONSTRAINT CK_Promociones_Descuento CHECK (Descuento > 0 AND Descuento <= 100),
    FechaInicio DATE NOT NULL,
    FechaFin    DATE NOT NULL,
    CONSTRAINT CK_Promociones_Fechas CHECK (FechaFin >= FechaInicio)
);
GO

IF OBJECT_ID('dbo.ClientePromocion') IS NULL
CREATE TABLE dbo.ClientePromocion (
    ClienteId       INT NOT NULL
        CONSTRAINT FK_ClientePromocion_Clientes REFERENCES dbo.Clientes(Id),
    PromocionId     INT NOT NULL
        CONSTRAINT FK_ClientePromocion_Promociones REFERENCES dbo.Promociones(Id),
    FechaAsignacion DATETIME2 NOT NULL
        CONSTRAINT DF_ClientePromocion_Fecha DEFAULT SYSDATETIME(),
    CONSTRAINT PK_ClientePromocion PRIMARY KEY (ClienteId, PromocionId)
);
GO

/* ===== INDICES ===== */

-- Regla de negocio: el correo no se repite
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Clientes_Email')
    CREATE UNIQUE INDEX UX_Clientes_Email ON dbo.Clientes(Email);
GO

-- Filtro por inicio del nombre y orden por nombre
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Clientes_Nombre')
    CREATE INDEX IX_Clientes_Nombre ON dbo.Clientes(Nombre) INCLUDE (Email, Activo);
GO

-- Consulta de promociones vigentes
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Promociones_Vigencia')
    CREATE INDEX IX_Promociones_Vigencia
        ON dbo.Promociones(FechaFin, FechaInicio) INCLUDE (Nombre, Descuento);
GO

-- Buscar los clientes de una promocion
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_ClientePromocion_PromocionId')
    CREATE INDEX IX_ClientePromocion_PromocionId ON dbo.ClientePromocion(PromocionId);
GO

/* ===== DATOS DE EJEMPLO ===== */

INSERT INTO dbo.Clientes (Nombre, Email, Activo)
SELECT v.Nombre, v.Email, v.Activo
FROM (VALUES
    (N'Ana Torres', N'ana@example.com', 1),
    (N'Luis Mora',  N'luis@example.com', 1),
    (N'Carla Vera', N'carla@example.com', 0),
    (N'Pedro Ruiz', N'pedro@example.com', 1)
) AS v(Nombre, Email, Activo)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Clientes c WHERE c.Email = v.Email);

IF NOT EXISTS (SELECT 1 FROM dbo.Promociones)
INSERT INTO dbo.Promociones (Nombre, Descuento, FechaInicio, FechaFin) VALUES
    (N'Navidad',     20, '20261101', '20261231'),  -- vigente
    (N'Verano',      15, '20260101', '20260228'),  -- vencida
    (N'Aniversario', 10, '20270101', '20270131');  -- futura

IF NOT EXISTS (SELECT 1 FROM dbo.ClientePromocion)
INSERT INTO dbo.ClientePromocion (ClienteId, PromocionId)
SELECT c.Id, p.Id
FROM dbo.Clientes c
CROSS JOIN dbo.Promociones p
WHERE c.Email IN (N'ana@example.com', N'luis@example.com')
  AND p.Nombre = N'Navidad';
GO
