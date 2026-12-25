Imports System.Data
Imports System.Data.SQLite

Public Class FormPembelianObat

    Private idDipilih As Integer = 0
    Private kodeObatLama As String = ""
    Private statusLama As String = ""
    Private qtyLama As Integer = 0
    Private tanggalReceiveLama As Object = DBNull.Value
    Private sedangMemuatObat As Boolean = False

    Private Sub FormPembelianObat_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Setup ComboBox Nama Obat (hanya pilih dari data Obat yang ada)
        cmbNamaObat.DropDownStyle = ComboBoxStyle.DropDownList

        ' Setup format DateTimePicker Tanggal Request
        dtpTanggalRequest.Format = DateTimePickerFormat.Custom
        dtpTanggalRequest.CustomFormat = "dd/MM/yyyy"

        ' Isi pilihan Status
        Cmbstatus.Items.Clear()
        Cmbstatus.Items.Add("Requested")
        Cmbstatus.Items.Add("Receive")
        Cmbstatus.SelectedIndex = 0

        ' Vendor boleh diketik manual oleh user
        cmbVendor.DropDownStyle = ComboBoxStyle.DropDown

        ' Isi pilihan tipe pencarian
        cmbTipe.Items.Clear()
        cmbTipe.Items.Add("Semua")
        cmbTipe.Items.Add("KodeObat")
        cmbTipe.Items.Add("NamaObat")
        cmbTipe.Items.Add("Vendor")
        cmbTipe.Items.Add("Status")
        cmbTipe.SelectedIndex = 0

        GayakanGrid()
        MuatDaftarObat()
        TampilkanData()
        BersihkanInput()
    End Sub

    ' Mengambil data obat dari tabel Obat ke cmbNamaObat
    Private Sub MuatDaftarObat()
        sedangMemuatObat = True
        Try
            Using conn As SQLiteConnection = KoneksiDB.BuatKoneksi()
                Using cmd As New SQLiteCommand(
                    "SELECT KodeObat, NamaObat, Vendor FROM Obat ORDER BY NamaObat ASC", conn)

                    Dim dtObat As New DataTable()
                    Using da As New SQLiteDataAdapter(cmd)
                        da.Fill(dtObat)
                    End Using

                    cmbNamaObat.DataSource = dtObat
                    cmbNamaObat.DisplayMember = "NamaObat"
                    cmbNamaObat.ValueMember = "KodeObat"
                    cmbNamaObat.SelectedIndex = -1
                End Using
            End Using
        Finally
            sedangMemuatObat = False
        End Try
    End Sub

    ' Opsional: otomatis isi Vendor sesuai data Obat jika Vendor masih kosong
    Private Sub cmbNamaObat_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbNamaObat.SelectedIndexChanged
        If sedangMemuatObat OrElse cmbNamaObat.SelectedIndex < 0 Then Return

        Dim barisObat As DataRowView = TryCast(cmbNamaObat.SelectedItem, DataRowView)
        If barisObat IsNot Nothing AndAlso cmbVendor.Text.Trim() = "" Then
            cmbVendor.Text = barisObat("Vendor").ToString()
        End If
    End Sub

    Private Sub GayakanGrid()
        With dgvRequest
            .BorderStyle = BorderStyle.FixedSingle
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            .GridColor = Color.FromArgb(220, 224, 228)
            .BackgroundColor = Color.White
            .RowHeadersVisible = False
            .AllowUserToAddRows = False
            .AllowUserToResizeRows = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .ReadOnly = True
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            .RowTemplate.Height = 28

            .EnableHeadersVisualStyles = False
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            .ColumnHeadersHeight = 34
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 122, 110)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.5!, FontStyle.Bold)
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 122, 110)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White

            .DefaultCellStyle.BackColor = Color.White
            .DefaultCellStyle.ForeColor = Color.FromArgb(33, 37, 41)
            .DefaultCellStyle.Font = New Font("Segoe UI", 9.0!, FontStyle.Regular)
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 243, 236)
            .DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42)
            .DefaultCellStyle.Padding = New Padding(6, 0, 6, 0)
        End With
    End Sub

    Private Sub TampilkanData(Optional kataCari As String = "", Optional tipe As String = "Semua")
        Dim sql As String =
            "SELECT Id, KodeObat, NamaObat, Vendor, QTY, Harga, Status, TanggalRequest, TanggalReceive " &
            "FROM RequestPembelianObat "

        If kataCari <> "" Then
            If tipe = "KodeObat" OrElse tipe = "NamaObat" OrElse tipe = "Vendor" OrElse tipe = "Status" Then
                sql &= "WHERE " & tipe & " LIKE @cari "
            Else
                sql &= "WHERE KodeObat LIKE @cari OR NamaObat LIKE @cari OR Vendor LIKE @cari OR Status LIKE @cari "
            End If
        End If

        sql &= "ORDER BY Id DESC"

        Using conn As SQLiteConnection = KoneksiDB.BuatKoneksi()
            Using cmd As New SQLiteCommand(sql, conn)
                If kataCari <> "" Then
                    cmd.Parameters.AddWithValue("@cari", "%" & kataCari.Trim() & "%")
                End If

                Dim dt As New DataTable()
                Using da As New SQLiteDataAdapter(cmd)
                    da.Fill(dt)
                End Using

                dgvRequest.DataSource = dt
            End Using
        End Using

        FormatKolomGrid()
    End Sub

    Private Sub FormatKolomGrid()
        For Each col As DataGridViewColumn In dgvRequest.Columns
            col.HeaderText = col.HeaderText.ToUpper()
        Next

        If dgvRequest.Columns.Contains("Id") Then
            dgvRequest.Columns("Id").HeaderText = "ID"
            dgvRequest.Columns("Id").HeaderCell.Style.Font = New Font("Segoe UI", 9.5!, FontStyle.Bold)
            dgvRequest.Columns("Id").FillWeight = 45
        End If

        If dgvRequest.Columns.Contains("QTY") Then
            dgvRequest.Columns("QTY").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            dgvRequest.Columns("QTY").FillWeight = 55
        End If

        If dgvRequest.Columns.Contains("Harga") Then
            dgvRequest.Columns("Harga").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            dgvRequest.Columns("Harga").DefaultCellStyle.Format = "N0"
            dgvRequest.Columns("Harga").FillWeight = 80
        End If

        If dgvRequest.Columns.Contains("TanggalRequest") Then
            dgvRequest.Columns("TanggalRequest").FillWeight = 75
        End If

        If dgvRequest.Columns.Contains("TanggalReceive") Then
            dgvRequest.Columns("TanggalReceive").FillWeight = 75
        End If
    End Sub

    Private Sub UpdateStokObat(conn As SQLiteConnection, trx As SQLiteTransaction, kodeObat As String, selisihQty As Integer)
        If selisihQty = 0 Then Return

        Dim sql As String = "UPDATE Obat SET QTY = QTY + @selisih WHERE KodeObat = @kode"
        Using cmd As New SQLiteCommand(sql, conn, trx)
            cmd.Parameters.AddWithValue("@selisih", selisihQty)
            cmd.Parameters.AddWithValue("@kode", kodeObat)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ' SIMPAN data baru
    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If cmbNamaObat.SelectedIndex < 0 OrElse cmbNamaObat.SelectedValue Is Nothing Then
            MessageBox.Show("Pilih Nama Obat terlebih dahulu.")
            Return
        End If
        If cmbVendor.Text.Trim() = "" Then
            MessageBox.Show("Vendor wajib diisi.")
            Return
        End If

        Dim qty As Integer
        Dim harga As Double
        If Not Integer.TryParse(txtQty.Text.Trim(), qty) OrElse qty <= 0 Then
            MessageBox.Show("QTY harus angka lebih dari 0.")
            Return
        End If
        If Not Double.TryParse(TxtHarga.Text.Trim(), harga) OrElse harga < 0 Then
            MessageBox.Show("Harga harus angka valid.")
            Return
        End If

        Dim kodeObat As String = cmbNamaObat.SelectedValue.ToString()
        Dim namaObat As String = cmbNamaObat.Text.Trim()
        Dim tglRequest As String = dtpTanggalRequest.Value.ToString("yyyy-MM-dd")
        Dim tglReceive As Object = If(Cmbstatus.Text = "Receive",
                                       CObj(DateTime.Now.ToString("yyyy-MM-dd")),
                                       CObj(DBNull.Value))

        Using conn As SQLiteConnection = KoneksiDB.BuatKoneksi()
            conn.Open()
            Using trx As SQLiteTransaction = conn.BeginTransaction()
                Try
                    Dim sql As String =
                        "INSERT INTO RequestPembelianObat (KodeObat, NamaObat, Vendor, QTY, Harga, Status, TanggalRequest, TanggalReceive) " &
                        "VALUES (@kode, @nama, @vendor, @qty, @harga, @status, @tglReq, @tglRec)"

                    Using cmd As New SQLiteCommand(sql, conn, trx)
                        cmd.Parameters.AddWithValue("@kode", kodeObat)
                        cmd.Parameters.AddWithValue("@nama", namaObat)
                        cmd.Parameters.AddWithValue("@vendor", cmbVendor.Text.Trim())
                        cmd.Parameters.AddWithValue("@qty", qty)
                        cmd.Parameters.AddWithValue("@harga", harga)
                        cmd.Parameters.AddWithValue("@status", Cmbstatus.Text)
                        cmd.Parameters.AddWithValue("@tglReq", tglRequest)
                        cmd.Parameters.AddWithValue("@tglRec", tglReceive)
                        cmd.ExecuteNonQuery()
                    End Using

                    If Cmbstatus.Text = "Receive" Then
                        UpdateStokObat(conn, trx, kodeObat, qty)
                    End If

                    trx.Commit()
                    MessageBox.Show("Data berhasil disimpan.")
                    TampilkanData()
                    BersihkanInput()
                Catch ex As Exception
                    trx.Rollback()
                    MessageBox.Show("Gagal simpan: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    ' UBAH data yang dipilih di GridView
    Private Sub btnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        If idDipilih = 0 Then
            MessageBox.Show("Klik dulu baris data di tabel.")
            Return
        End If
        If cmbNamaObat.SelectedIndex < 0 OrElse cmbNamaObat.SelectedValue Is Nothing Then
            MessageBox.Show("Pilih Nama Obat terlebih dahulu.")
            Return
        End If

        Dim qtyBaru As Integer
        Dim hargaBaru As Double
        If Not Integer.TryParse(txtQty.Text.Trim(), qtyBaru) OrElse qtyBaru <= 0 Then
            MessageBox.Show("QTY harus angka lebih dari 0.")
            Return
        End If
        If Not Double.TryParse(TxtHarga.Text.Trim(), hargaBaru) OrElse hargaBaru < 0 Then
            MessageBox.Show("Harga harus angka valid.")
            Return
        End If

        Dim kodeObatBaru As String = cmbNamaObat.SelectedValue.ToString()
        Dim namaObatBaru As String = cmbNamaObat.Text.Trim()
        Dim tglRequestBaru As String = dtpTanggalRequest.Value.ToString("yyyy-MM-dd")
        Dim tglReceiveBaru As Object

        If Cmbstatus.Text = "Receive" Then
            Dim tglLamaStr As String = If(tanggalReceiveLama Is Nothing OrElse tanggalReceiveLama Is DBNull.Value,
                                          "", tanggalReceiveLama.ToString().Trim())
            tglReceiveBaru = If(tglLamaStr <> "", CObj(tglLamaStr), CObj(DateTime.Now.ToString("yyyy-MM-dd")))
        Else
            tglReceiveBaru = DBNull.Value
        End If

        Using conn As SQLiteConnection = KoneksiDB.BuatKoneksi()
            conn.Open()
            Using trx As SQLiteTransaction = conn.BeginTransaction()
                Try
                    If statusLama = "Receive" Then
                        UpdateStokObat(conn, trx, kodeObatLama, -qtyLama)
                    End If

                    Dim sql As String =
                        "UPDATE RequestPembelianObat " &
                        "SET KodeObat=@kode, NamaObat=@nama, Vendor=@vendor, QTY=@qty, Harga=@harga, " &
                        "Status=@status, TanggalRequest=@tglReq, TanggalReceive=@tglRec " &
                        "WHERE Id=@id"

                    Using cmd As New SQLiteCommand(sql, conn, trx)
                        cmd.Parameters.AddWithValue("@kode", kodeObatBaru)
                        cmd.Parameters.AddWithValue("@nama", namaObatBaru)
                        cmd.Parameters.AddWithValue("@vendor", cmbVendor.Text.Trim())
                        cmd.Parameters.AddWithValue("@qty", qtyBaru)
                        cmd.Parameters.AddWithValue("@harga", hargaBaru)
                        cmd.Parameters.AddWithValue("@status", Cmbstatus.Text)
                        cmd.Parameters.AddWithValue("@tglReq", tglRequestBaru)
                        cmd.Parameters.AddWithValue("@tglRec", tglReceiveBaru)
                        cmd.Parameters.AddWithValue("@id", idDipilih)
                        cmd.ExecuteNonQuery()
                    End Using

                    If Cmbstatus.Text = "Receive" Then
                        UpdateStokObat(conn, trx, kodeObatBaru, qtyBaru)
                    End If

                    trx.Commit()
                    MessageBox.Show("Data berhasil diubah.")
                    TampilkanData()
                    BersihkanInput()
                Catch ex As Exception
                    trx.Rollback()
                    MessageBox.Show("Gagal ubah: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    ' HAPUS data yang dipilih di GridView
    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If idDipilih = 0 Then
            MessageBox.Show("Klik dulu baris data di tabel.")
            Return
        End If

        If MessageBox.Show("Yakin hapus data ini?", "Konfirmasi", MessageBoxButtons.YesNo) <> DialogResult.Yes Then
            Return
        End If

        Using conn As SQLiteConnection = KoneksiDB.BuatKoneksi()
            conn.Open()
            Using trx As SQLiteTransaction = conn.BeginTransaction()
                Try
                    If statusLama = "Receive" Then
                        UpdateStokObat(conn, trx, kodeObatLama, -qtyLama)
                    End If

                    Using cmd As New SQLiteCommand("DELETE FROM RequestPembelianObat WHERE Id=@id", conn, trx)
                        cmd.Parameters.AddWithValue("@id", idDipilih)
                        cmd.ExecuteNonQuery()
                    End Using

                    trx.Commit()
                    MessageBox.Show("Data berhasil dihapus.")
                    TampilkanData()
                    BersihkanInput()
                Catch ex As Exception
                    trx.Rollback()
                    MessageBox.Show("Gagal hapus: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    Private Sub btnCari_Click(sender As Object, e As EventArgs) Handles btnCari.Click
        TampilkanData(txtCari.Text, cmbTipe.Text)
    End Sub

    Private Sub btnBersih_Click(sender As Object, e As EventArgs) Handles btnBersih.Click
        BersihkanInput()
    End Sub

    Private Sub dgvRequest_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRequest.CellClick
        If e.RowIndex < 0 Then Return

        Dim baris As DataGridViewRow = dgvRequest.Rows(e.RowIndex)
        idDipilih = Convert.ToInt32(baris.Cells("Id").Value)
        kodeObatLama = baris.Cells("KodeObat").Value.ToString()
        cmbNamaObat.SelectedValue = kodeObatLama
        cmbVendor.Text = baris.Cells("Vendor").Value.ToString()
        txtQty.Text = baris.Cells("QTY").Value.ToString()
        TxtHarga.Text = baris.Cells("Harga").Value.ToString()
        Cmbstatus.Text = baris.Cells("Status").Value.ToString()

        statusLama = Cmbstatus.Text
        qtyLama = Convert.ToInt32(baris.Cells("QTY").Value)

        If dgvRequest.Columns.Contains("TanggalReceive") Then
            tanggalReceiveLama = baris.Cells("TanggalReceive").Value
        Else
            tanggalReceiveLama = DBNull.Value
        End If

        If dgvRequest.Columns.Contains("TanggalRequest") Then
            Dim nilaiTgl = baris.Cells("TanggalRequest").Value
            Dim tglParsed As DateTime
            If nilaiTgl IsNot Nothing AndAlso nilaiTgl IsNot DBNull.Value AndAlso
               DateTime.TryParse(nilaiTgl.ToString(), tglParsed) Then
                dtpTanggalRequest.Value = tglParsed
            Else
                dtpTanggalRequest.Value = DateTime.Today
            End If
        End If
    End Sub

    Private Sub BersihkanInput()
        idDipilih = 0
        kodeObatLama = ""
        statusLama = ""
        qtyLama = 0
        tanggalReceiveLama = DBNull.Value
        cmbNamaObat.SelectedIndex = -1
        cmbVendor.Text = ""
        txtQty.Clear()
        TxtHarga.Clear()
        Cmbstatus.SelectedIndex = 0
        dtpTanggalRequest.Value = DateTime.Today
        cmbNamaObat.Focus()
    End Sub

End Class