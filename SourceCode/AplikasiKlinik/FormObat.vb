
Imports System.Data
Imports System.Data.SQLite

Public Class FormObat

    Private Sub FormObat_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            cbFilterTipe.SelectedIndex = 0
            TampilData()
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data obat: " & ex.Message,
                            "Kesalahan Data", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TampilData()
        MuatData("", "")
    End Sub

    ' Satu prosedur untuk pencarian, filter, dan tampilan seluruh data.
    ' Penggunaan parameter mencegah kesalahan query dan SQL injection.
    Private Sub MuatData(kataKunci As String, tipeObat As String)
        Dim sql As String = "SELECT KodeObat, NamaObat, TipeObat, Vendor, QTY FROM Obat WHERE 1=1"

        If kataKunci.Trim() <> "" Then
            sql &= " AND (KodeObat LIKE @cari OR NamaObat LIKE @cari)"
        End If

        If tipeObat.Trim() <> "" AndAlso tipeObat <> "Semua Tipe" Then
            sql &= " AND TipeObat = @tipe COLLATE NOCASE"
        End If

        Dim dt As New DataTable()
        Using conn As SQLiteConnection = BuatKoneksi()
            conn.Open()
            Using cmd As New SQLiteCommand(sql, conn)
                If kataKunci.Trim() <> "" Then
                    cmd.Parameters.AddWithValue("@cari", "%" & kataKunci.Trim() & "%")
                End If
                If tipeObat.Trim() <> "" AndAlso tipeObat <> "Semua Tipe" Then
                    cmd.Parameters.AddWithValue("@tipe", tipeObat.Trim())
                End If

                Using da As New SQLiteDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
        End Using

        dgvObat.DataSource = dt
    End Sub

    Private Sub dgvObat_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvObat.CellClick
        If e.RowIndex < 0 Then Return

        Dim baris As DataGridViewRow = dgvObat.Rows(e.RowIndex)
        txtKodeObat.Text = Convert.ToString(baris.Cells("KodeObat").Value)
        txtNamaObat.Text = Convert.ToString(baris.Cells("NamaObat").Value)
        cbTipe.Text = Convert.ToString(baris.Cells("TipeObat").Value)
        cbVendor.Text = Convert.ToString(baris.Cells("Vendor").Value)
        txtQty.Text = Convert.ToString(baris.Cells("QTY").Value)
    End Sub

    Private Sub Bersih()
        txtKodeObat.Clear()
        txtNamaObat.Clear()
        cbTipe.SelectedIndex = -1
        cbTipe.Text = ""
        cbVendor.SelectedIndex = -1
        cbVendor.Text = ""
        txtQty.Clear()
        txtKodeObat.Focus()
    End Sub

    Private Function ValidasiInput(ByRef jumlah As Integer) As Boolean
        jumlah = 0

        If txtKodeObat.Text.Trim() = "" Then
            MessageBox.Show("Kode obat harus diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtKodeObat.Focus()
            Return False
        End If

        If txtNamaObat.Text.Trim() = "" Then
            MessageBox.Show("Nama obat harus diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNamaObat.Focus()
            Return False
        End If

        If cbTipe.Text.Trim() = "" Then
            MessageBox.Show("Tipe obat harus dipilih.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cbTipe.Focus()
            Return False
        End If

        If cbVendor.Text.Trim() = "" Then
            MessageBox.Show("Vendor harus dipilih.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cbVendor.Focus()
            Return False
        End If

        If Not Integer.TryParse(txtQty.Text.Trim(), jumlah) OrElse jumlah < 0 Then
            MessageBox.Show("QTY harus berupa angka bulat dan tidak boleh negatif.",
                            "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtQty.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        Dim jumlah As Integer
        If Not ValidasiInput(jumlah) Then Return

        Try
            Using conn As SQLiteConnection = BuatKoneksi()
                conn.Open()
                Dim sql As String =
                    "INSERT INTO Obat (KodeObat, NamaObat, TipeObat, Vendor, QTY) " &
                    "VALUES (@kode, @nama, @tipe, @vendor, @qty)"

                Using cmd As New SQLiteCommand(sql, conn)
                    IsiParameterObat(cmd, jumlah)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Data obat berhasil disimpan.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            TampilData()
            Bersih()
        Catch ex As SQLiteException When ex.Message.IndexOf("UNIQUE", StringComparison.OrdinalIgnoreCase) >= 0
            MessageBox.Show("Kode obat sudah terdaftar. Gunakan kode obat yang berbeda.",
                            "Kode Duplikat", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtKodeObat.Focus()
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan data obat: " & ex.Message,
                            "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        Dim jumlah As Integer
        If Not ValidasiInput(jumlah) Then Return

        Try
            Dim jumlahDiubah As Integer
            Using conn As SQLiteConnection = BuatKoneksi()
                conn.Open()
                Dim sql As String =
                    "UPDATE Obat SET NamaObat=@nama, TipeObat=@tipe, Vendor=@vendor, QTY=@qty " &
                    "WHERE KodeObat=@kode"

                Using cmd As New SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@nama", txtNamaObat.Text.Trim())
                    cmd.Parameters.AddWithValue("@tipe", cbTipe.Text.Trim())
                    cmd.Parameters.AddWithValue("@vendor", cbVendor.Text.Trim())
                    cmd.Parameters.AddWithValue("@qty", jumlah)
                    cmd.Parameters.AddWithValue("@kode", txtKodeObat.Text.Trim())
                    jumlahDiubah = cmd.ExecuteNonQuery()
                End Using
            End Using

            If jumlahDiubah = 0 Then
                MessageBox.Show("Data dengan kode obat tersebut tidak ditemukan.",
                                "Data Tidak Ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            MessageBox.Show("Data obat berhasil diubah.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            TampilData()
            Bersih()
        Catch ex As Exception
            MessageBox.Show("Gagal mengubah data obat: " & ex.Message,
                            "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub IsiParameterObat(cmd As SQLiteCommand, jumlah As Integer)
        cmd.Parameters.AddWithValue("@kode", txtKodeObat.Text.Trim())
        cmd.Parameters.AddWithValue("@nama", txtNamaObat.Text.Trim())
        cmd.Parameters.AddWithValue("@tipe", cbTipe.Text.Trim())
        cmd.Parameters.AddWithValue("@vendor", cbVendor.Text.Trim())
        cmd.Parameters.AddWithValue("@qty", jumlah)
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If txtKodeObat.Text.Trim() = "" Then
            MessageBox.Show("Pilih data obat dari tabel yang akan dihapus.",
                            "Pilih Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim jawaban As DialogResult = MessageBox.Show(
            "Apakah Anda yakin ingin menghapus obat dengan kode " & txtKodeObat.Text.Trim() & "?",
            "Konfirmasi Hapus",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2)

        If jawaban <> DialogResult.Yes Then Return

        Try
            Dim jumlahDihapus As Integer
            Using conn As SQLiteConnection = BuatKoneksi()
                conn.Open()
                Using cmd As New SQLiteCommand("DELETE FROM Obat WHERE KodeObat=@kode", conn)
                    cmd.Parameters.AddWithValue("@kode", txtKodeObat.Text.Trim())
                    jumlahDihapus = cmd.ExecuteNonQuery()
                End Using
            End Using

            If jumlahDihapus = 0 Then
                MessageBox.Show("Data obat tidak ditemukan.", "Data Tidak Ditemukan",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            MessageBox.Show("Data obat berhasil dihapus.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            TampilData()
            Bersih()
        Catch ex As Exception
            MessageBox.Show("Gagal menghapus data obat: " & ex.Message,
                            "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBersih_Click(sender As Object, e As EventArgs) Handles btnBersih.Click
        Bersih()
    End Sub

    ' Pencarian obat dan notifikasi jika data tidak ditemukan.
    Private Sub btnCari_Click(sender As Object, e As EventArgs) Handles btnCari.Click
        Try
            Dim kataKunci As String = txtCari.Text.Trim()
            Dim tipe As String = ""

            If cbFilterTipe.SelectedIndex > 0 Then
                tipe = cbFilterTipe.Text
            End If

            ' Menjalankan pencarian berdasarkan kata kunci dan tipe obat.
            MuatData(kataKunci, tipe)

            ' Memeriksa apakah data ditemukan.
            If dgvObat.Rows.Count = 0 Then

                Dim pesan As String =
                    "Data obat yang Anda cari tidak ditemukan." &
                    vbCrLf & vbCrLf &
                    "Kata kunci: " & If(kataKunci = "", "-", kataKunci)

                If tipe <> "" Then
                    pesan &= vbCrLf & "Tipe obat: " & tipe
                End If

                pesan &= vbCrLf & vbCrLf &
                    "Apakah Anda ingin menambahkan data obat tersebut sekarang?"

                Dim jawaban As DialogResult = MessageBox.Show(
                    pesan,
                    "Obat Tidak Ditemukan",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button1
                )

                If jawaban = DialogResult.Yes Then

                    ' Membersihkan form input terlebih dahulu.
                    Bersih()

                    ' Mengidentifikasi apakah kata kunci merupakan kode atau nama obat.
                    Dim mengandungAngka As Boolean = False
                    Dim mengandungSpasi As Boolean = False

                    For Each karakter As Char In kataKunci
                        If Char.IsDigit(karakter) Then
                            mengandungAngka = True
                        End If

                        If Char.IsWhiteSpace(karakter) Then
                            mengandungSpasi = True
                        End If
                    Next

                    ' Kata kunci berisi angka tanpa spasi dianggap sebagai kode obat.
                    If kataKunci <> "" Then
                        If mengandungAngka AndAlso Not mengandungSpasi Then
                            txtKodeObat.Text = kataKunci
                            txtNamaObat.Focus()
                        Else
                            txtNamaObat.Text = kataKunci
                            txtKodeObat.Focus()
                        End If
                    End If

                    ' Memasukkan tipe obat dari filter pencarian.
                    If tipe <> "" Then
                        cbTipe.Text = tipe
                    End If

                    ' Mengembalikan bagian pencarian ke kondisi awal.
                    txtCari.Clear()
                    cbFilterTipe.SelectedIndex = 0

                    ' Menampilkan kembali seluruh data obat.
                    TampilData()

                ElseIf jawaban = DialogResult.No Then

                    ' Membersihkan seluruh input dan pencarian.
                    Bersih()
                    txtCari.Clear()
                    cbFilterTipe.SelectedIndex = 0

                    ' Mengembalikan tabel ke tampilan seluruh data.
                    TampilData()
                    txtCari.Focus()

                End If

            End If

        Catch ex As Exception
            MessageBox.Show("Pencarian data gagal: " & ex.Message,
                            "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
