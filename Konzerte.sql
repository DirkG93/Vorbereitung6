-- Datenbank erstellen
CREATE DATABASE KonzertDB;
GO

-- Tabelle erstellen (5 Attribute + ID)
USE KonzertDB;
GO

CREATE TABLE Konzert (
    KonzertID INT IDENTITY(1,1) PRIMARY KEY,
    Kuenstler VARCHAR(80) NOT NULL,
    Ort VARCHAR(60) NOT NULL,
    Datum DATE NOT NULL,
    TicketPreisCHF DECIMAL(10,2) NOT NULL,
    Ausverkauft BIT NOT NULL
);
GO

-- Select
SELECT * FROM Konzert;

-- 10 fiktive Beispiele einfügen
INSERT INTO Konzert (Kuenstler, Ort, Datum, TicketPreisCHF, Ausverkauft)
VALUES
('Nova Lights',      'Zürich',     '2025-03-14',  89.00, 0),
('Alpine Echo',      'Bern',       '2025-04-02',  75.00, 1),
('Midnight Avenue',  'Basel',      '2025-05-10',  99.00, 0),
('Silver Horizon',   'Luzern',     '2025-06-01',  65.00, 0),
('Neon Rivers',      'Genf',       '2025-06-18', 110.00, 1),
('The Paper Planes', 'St. Gallen', '2025-07-05',  59.00, 0),
('Crimson Pulse',    'Lausanne',   '2025-08-22',  95.00, 0),
('Urban Static',     'Winterthur', '2025-09-09',  72.00, 0),
('Velvet Comet',     'Chur',       '2025-10-11',  49.00, 0),
('Golden District',  'Thun',       '2025-11-20',  79.00, 1);
GO