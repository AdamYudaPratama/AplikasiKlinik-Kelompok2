Imports System.Data.SQLite
Imports System.IO

Module KoneksiDB

    Private ReadOnly NamaFileDatabase As String = "klinik.db"

    ' Database selalu dibaca dari folder aplikasi berjalan, bukan bergantung
    ' pada Current Directory Visual Studio atau shortcut aplikasi.
    Public Function BuatKoneksi() As SQLiteConnection
        Dim lokasiDatabase As String = Path.Combine(AppContext.BaseDirectory, NamaFileDatabase)
        Dim connectionString As String = "Data Source=" & lokasiDatabase & ";Version=3;"
        Return New SQLiteConnection(connectionString)
    End Function

    Public Sub InisialisasiDatabase()
        Using conn As SQLiteConnection = BuatKoneksi()
            conn.Open()

            Using cmd As New SQLiteCommand(
                "CREATE TABLE IF NOT EXISTS Obat (" &
                "KodeObat TEXT NOT NULL PRIMARY KEY, " &
                "NamaObat TEXT NOT NULL, " &
                "TipeObat TEXT NOT NULL, " &
                "Vendor TEXT NOT NULL, " &
                "QTY INTEGER NOT NULL DEFAULT 0 CHECK (QTY >= 0))", conn)
                cmd.ExecuteNonQuery()
            End Using

            MigrasiKolomQtyJikaDiperlukan(conn)
        End Using
    End Sub

    ' Versi database lama menyimpan QTY sebagai TEXT. Migrasi ini mengubahnya
    ' menjadi INTEGER tanpa menghapus data yang sudah ada.
    Private Sub MigrasiKolomQtyJikaDiperlukan(conn As SQLiteConnection)
        Dim tipeQty As String = ""

        Using cmd As New SQLiteCommand("PRAGMA table_info(Obat);", conn)
            Using reader = cmd.ExecuteReader()
                While reader.Read()
                    If String.Equals(Convert.ToString(reader("name")), "QTY", StringComparison.OrdinalIgnoreCase) Then
                        tipeQty = Convert.ToString(reader("type"))
                        Exit While
                    End If
                End While
            End Using
        End Using

        If String.Equals(tipeQty, "INTEGER", StringComparison.OrdinalIgnoreCase) Then Return
        If tipeQty = "" Then
            Throw New InvalidOperationException("Kolom QTY tidak ditemukan pada tabel Obat.")
        End If

        Dim jumlahQtyTidakValid As Integer
        Dim sqlValidasi As String =
            "SELECT COUNT(*) FROM Obat " &
            "WHERE QTY IS NULL " &
            "OR TRIM(CAST(QTY AS TEXT)) = '' " &
            "OR TRIM(CAST(QTY AS TEXT)) GLOB '*[^0-9]*' " &
            "OR CAST(TRIM(CAST(QTY AS TEXT)) AS INTEGER) > 2147483647;"

        Using cmd As New SQLiteCommand(sqlValidasi, conn)
            jumlahQtyTidakValid = Convert.ToInt32(cmd.ExecuteScalar())
        End Using

        If jumlahQtyTidakValid > 0 Then
            Throw New InvalidOperationException(
                "Migrasi QTY dibatalkan karena terdapat nilai stok yang kosong, negatif, atau bukan angka. " &
                "Periksa data lama terlebih dahulu agar tidak ada data yang berubah.")
        End If

        Using transaksi As SQLiteTransaction = conn.BeginTransaction()
            Try
                JalankanPerintah(conn, transaksi, "ALTER TABLE Obat RENAME TO Obat_Lama_Migrasi;")
                JalankanPerintah(conn, transaksi,
                    "CREATE TABLE Obat (" &
                    "KodeObat TEXT NOT NULL PRIMARY KEY, " &
                    "NamaObat TEXT NOT NULL, " &
                    "TipeObat TEXT NOT NULL, " &
                    "Vendor TEXT NOT NULL, " &
                    "QTY INTEGER NOT NULL DEFAULT 0 CHECK (QTY >= 0));")

                JalankanPerintah(conn, transaksi,
                    "INSERT INTO Obat (KodeObat, NamaObat, TipeObat, Vendor, QTY) " &
                    "SELECT KodeObat, NamaObat, TipeObat, Vendor, " &
                    "CAST(TRIM(CAST(QTY AS TEXT)) AS INTEGER) " &
                    "FROM Obat_Lama_Migrasi;")

                JalankanPerintah(conn, transaksi, "DROP TABLE Obat_Lama_Migrasi;")
                transaksi.Commit()
            Catch
                transaksi.Rollback()
                Throw
            End Try
        End Using
    End Sub

    Private Sub JalankanPerintah(conn As SQLiteConnection, transaksi As SQLiteTransaction, sql As String)
        Using cmd As New SQLiteCommand(sql, conn, transaksi)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

End Module
