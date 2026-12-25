Imports System.Collections.Generic

Public Class FormUtama

    Private _databaseSiap As Boolean = False
    Private _prosesTutupDisetujui As Boolean = False

    Private Sub FormUtama_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            InisialisasiDatabase()
            _databaseSiap = True
        Catch ex As Exception
            MessageBox.Show(
                "Database tidak dapat disiapkan." & Environment.NewLine &
                "Pastikan file database dapat diakses. Detail: " & ex.Message,
                "Kesalahan Database",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            mnMasterData.Enabled = False
            mnLaporan.Enabled = False
        End Try
    End Sub

    ' Satu form anak saja yang boleh aktif pada satu waktu.
    Private Sub BukaFormAnak(Of T As {Form, New})(namaForm As String)
        If Not _databaseSiap Then
            MessageBox.Show(
                "Menu belum dapat digunakan karena database belum siap.",
                "Database Belum Siap",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning)
            Return
        End If

        ' Jangan membuat form yang sama berulang kali.
        Dim formTujuanSudahTerbuka As T = Nothing
        For Each formAnak As Form In Me.MdiChildren
            If formAnak.GetType() Is GetType(T) Then
                formTujuanSudahTerbuka = DirectCast(formAnak, T)
                Exit For
            End If
        Next

        If formTujuanSudahTerbuka IsNot Nothing Then
            ' Jika ada form lain yang masih terbuka, tutup hanya form yang berbeda.
            Dim daftarFormLain As New List(Of Form)
            Dim namaFormLain As String = ""

            For Each formAnak As Form In Me.MdiChildren
                If Not Object.ReferenceEquals(formAnak, formTujuanSudahTerbuka) Then
                    daftarFormLain.Add(formAnak)
                    If namaFormLain <> "" Then namaFormLain &= ", "
                    namaFormLain &= formAnak.Text
                End If
            Next

            If daftarFormLain.Count > 0 Then
                Dim jawaban As DialogResult = MessageBox.Show(
                    "Form yang masih terbuka: " & namaFormLain & Environment.NewLine &
                    "Tutup form tersebut dan kembali ke " & namaForm & "?" & Environment.NewLine &
                    "Pastikan input yang belum disimpan sudah disimpan terlebih dahulu.",
                    "Konfirmasi Pindah Form",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2)

                If jawaban <> DialogResult.Yes Then Return

                For Each formAnak As Form In daftarFormLain
                    formAnak.Close()
                Next

                If daftarFormLain.Exists(Function(f) Not f.IsDisposed) Then
                    MessageBox.Show("Form lain belum berhasil ditutup. Silakan tutup terlebih dahulu.",
                                    "Form Belum Tertutup", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End If

            formTujuanSudahTerbuka.Activate()
            Return
        End If

        If Me.MdiChildren.Length > 0 Then
            If Not KonfirmasiTutupFormAnak(namaForm) Then Return
        End If

        Dim formBaru As New T()
        formBaru.MdiParent = Me
        formBaru.WindowState = FormWindowState.Maximized
        formBaru.Show()
    End Sub

    Private Function KonfirmasiTutupFormAnak(namaFormTujuan As String) As Boolean
        Dim daftarForm As String = ""

        For Each formAnak As Form In Me.MdiChildren
            If daftarForm <> "" Then daftarForm &= ", "
            daftarForm &= formAnak.Text
        Next

        Dim pesan As String =
            "Form yang sedang terbuka: " & daftarForm & Environment.NewLine & Environment.NewLine &
            "Tutup form tersebut dan buka " & namaFormTujuan & "?" & Environment.NewLine &
            "Pastikan input yang belum disimpan sudah disimpan terlebih dahulu."

        Dim jawaban As DialogResult = MessageBox.Show(
            pesan,
            "Konfirmasi Pindah Form",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2)

        If jawaban <> DialogResult.Yes Then Return False

        ' Salin daftar terlebih dahulu karena koleksi MdiChildren berubah saat Close().
        Dim formYangAkanDitutup() As Form = Me.MdiChildren
        For Each formAnak As Form In formYangAkanDitutup
            formAnak.Close()
        Next

        If Me.MdiChildren.Length > 0 Then
            MessageBox.Show(
                "Form sebelumnya belum berhasil ditutup. Form baru tidak jadi dibuka.",
                "Form Belum Tertutup",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning)
            Return False
        End If

        Return True
    End Function

    Private Sub mnDataObat_Click(sender As Object, e As EventArgs) Handles mnDataObat.Click
        BukaFormAnak(Of FormObat)("Data Obat")
    End Sub

    Private Sub mnLaporanObat_Click(sender As Object, e As EventArgs) Handles mnLaporanObat.Click
        BukaFormAnak(Of FormLaporan)("Laporan Obat")
    End Sub

    Private Sub mnKeluar_Click(sender As Object, e As EventArgs) Handles mnKeluar.Click
        ' Semua proses keluar ditangani satu tempat melalui FormClosing.
        Me.Close()
    End Sub

    Private Sub FormUtama_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If _prosesTutupDisetujui Then Return

        If Me.MdiChildren.Length > 0 Then
            Dim daftarForm As String = ""
            For Each formAnak As Form In Me.MdiChildren
                If daftarForm <> "" Then daftarForm &= ", "
                daftarForm &= formAnak.Text
            Next

            Dim jawaban As DialogResult = MessageBox.Show(
                "Masih ada form yang terbuka: " & daftarForm & "." & Environment.NewLine &
                "Tutup semua form tersebut dan keluar dari aplikasi?" & Environment.NewLine &
                "Pastikan input yang belum disimpan sudah disimpan terlebih dahulu.",
                "Konfirmasi Keluar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2)

            If jawaban <> DialogResult.Yes Then
                e.Cancel = True
                Return
            End If

            Dim formYangAkanDitutup() As Form = Me.MdiChildren
            For Each formAnak As Form In formYangAkanDitutup
                formAnak.Close()
            Next

            If Me.MdiChildren.Length > 0 Then
                e.Cancel = True
                MessageBox.Show(
                    "Aplikasi tidak dapat ditutup karena masih ada form yang belum tertutup.",
                    "Gagal Menutup Form",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning)
                Return
            End If
        Else
            Dim jawaban As DialogResult = MessageBox.Show(
                "Apakah Anda yakin ingin keluar dari Aplikasi Klinik?",
                "Konfirmasi Keluar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2)

            If jawaban <> DialogResult.Yes Then
                e.Cancel = True
                Return
            End If
        End If

        _prosesTutupDisetujui = True
    End Sub

End Class
