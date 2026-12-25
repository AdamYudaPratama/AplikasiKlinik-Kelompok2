CREATE TABLE IF NOT EXISTS Obat (
    KodeObat TEXT NOT NULL PRIMARY KEY,
    NamaObat TEXT NOT NULL,
    TipeObat TEXT NOT NULL,
    Vendor TEXT NOT NULL,
    QTY INTEGER NOT NULL DEFAULT 0 CHECK (QTY >= 0)
);

CREATE TABLE IF NOT EXISTS RequestPembelianObat (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    KodeObat TEXT NOT NULL,
    NamaObat TEXT NOT NULL,
    Vendor TEXT NOT NULL,
    QTY INTEGER NOT NULL CHECK (QTY > 0),
    Harga REAL NOT NULL DEFAULT 0 CHECK (Harga >= 0),
    Status TEXT NOT NULL DEFAULT 'Requested' CHECK (Status IN ('Requested', 'Receive')),
    TanggalRequest TEXT,
    TanggalReceive TEXT,
    FOREIGN KEY (KodeObat) REFERENCES Obat (KodeObat)
);

-- Contoh data awal tabel Obat
INSERT OR IGNORE INTO Obat (KodeObat, NamaObat, TipeObat, Vendor, QTY) VALUES
('OBT001', 'Paracetamol', 'Analgesik-antipiretik', 'Kimia Farma', 100),
('OBT002', 'Amoxicillin', 'Antibiotik penisilin', 'Kalbe Farma', 75),
('OBT003', 'Cetirizine', 'Antihistamin generasi kedua', 'Dexa Medica', 50);

-- Contoh data awal tabel RequestPembelianObat (format tanggal yyyy-MM-dd)
INSERT INTO RequestPembelianObat
(KodeObat, NamaObat, Vendor, QTY, Harga, Status, TanggalRequest, TanggalReceive) VALUES
('OBT001', 'Paracetamol', 'Kimia Farma', 20, 5000, 'Receive', '2026-12-20', '2026-12-22'),
('OBT002', 'Amoxicillin', 'Kalbe Farma', 15, 12000, 'Requested', '2026-12-25', NULL);