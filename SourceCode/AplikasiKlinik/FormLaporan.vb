Imports System.Data
Imports System.Data.SQLite
Imports System.Globalization
Imports PdfSharpCore.Pdf
Imports PdfSharpCore.Drawing

Public Class FormLaporan

    Private Sub FormLaporan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TampilLaporan()
    End Sub

    Private Sub TampilLaporan()
        Try
            Dim dt As New DataTable()
            Using conn As SQLiteConnection = BuatKoneksi()
                conn.Open()
                Dim sql As String =
                    "SELECT KodeObat, NamaObat, TipeObat, Vendor, QTY " &
                    "FROM Obat ORDER BY NamaObat COLLATE NOCASE"
                Using da As New SQLiteDataAdapter(sql, conn)
                    da.Fill(dt)
                End Using
            End Using

            dgvLaporan.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Gagal memuat laporan: " & ex.Message,
                            "Kesalahan Laporan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnExportPDF_Click(sender As Object, e As EventArgs) Handles btnExportPDF.Click
        Dim dt As DataTable = TryCast(dgvLaporan.DataSource, DataTable)
        If dt Is Nothing OrElse dt.Rows.Count = 0 Then
            MessageBox.Show("Tidak ada data untuk diekspor.", "Data Kosong",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Using dialog As New SaveFileDialog()
            dialog.Filter = "File PDF (*.pdf)|*.pdf"
            dialog.DefaultExt = "pdf"
            dialog.AddExtension = True
            dialog.FileName = "Laporan_Obat.pdf"
            If dialog.ShowDialog() <> DialogResult.OK Then Return

            Try
                Using doc As New PdfDocument()
                    doc.Info.Title = "Laporan Data Obat"

                    Dim fontJudul As New XFont("Arial", 16, XFontStyle.Bold)
                    Dim fontHeader As New XFont("Arial", 10, XFontStyle.Bold)
                    Dim fontIsi As New XFont("Arial", 9, XFontStyle.Regular)
                    Dim judulKolom() As String = {"Kode Obat", "Nama Obat", "Tipe", "Vendor", "QTY"}
                    Dim lebarKolom() As Double = {65, 135, 60, 190, 45}
                    Dim marginKiri As Double = 40
                    Dim tinggiBaris As Double = 20

                    Dim page = doc.AddPage()
                    Dim gfx = XGraphics.FromPdfPage(page)
                    GambarJudulLaporan(gfx, fontJudul, fontIsi, marginKiri)

                    Dim y As Double = 85
                    GambarHeaderTabel(gfx, fontHeader, judulKolom, lebarKolom, marginKiri, y, tinggiBaris)
                    y += tinggiBaris

                    For Each baris As DataRow In dt.Rows
                        If y + tinggiBaris > page.Height.Point - 50 Then
                            gfx.Dispose()
                            page = doc.AddPage()
                            gfx = XGraphics.FromPdfPage(page)
                            y = 50
                            GambarHeaderTabel(gfx, fontHeader, judulKolom, lebarKolom, marginKiri, y, tinggiBaris)
                            y += tinggiBaris
                        End If

                        Dim x As Double = marginKiri
                        For i As Integer = 0 To lebarKolom.Length - 1
                            gfx.DrawRectangle(XPens.Black, x, y, lebarKolom(i), tinggiBaris)
                            Dim teks As String = PotongTeks(gfx, Convert.ToString(baris(i)), fontIsi, lebarKolom(i) - 8)
                            gfx.DrawString(teks, fontIsi, XBrushes.Black,
                                           New XRect(x + 4, y, lebarKolom(i) - 8, tinggiBaris), XStringFormats.CenterLeft)
                            x += lebarKolom(i)
                        Next
                        y += tinggiBaris
                    Next

                    gfx.DrawString("Total data: " & dt.Rows.Count.ToString(), fontIsi,
                                   XBrushes.Black, marginKiri, Math.Min(y + 18, page.Height.Point - 25))
                    gfx.Dispose()
                    doc.Save(dialog.FileName)
                End Using

                MessageBox.Show("Laporan berhasil diekspor ke:" & Environment.NewLine & dialog.FileName,
                                "Export Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Gagal mengekspor PDF: " & ex.Message,
                                "Export Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub GambarJudulLaporan(gfx As XGraphics, fontJudul As XFont, fontIsi As XFont, marginKiri As Double)
        gfx.DrawString("LAPORAN DATA OBAT", fontJudul, XBrushes.Black, marginKiri, 50)
        gfx.DrawString("Dicetak: " & DateTime.Now.ToString("dd MMMM yyyy HH:mm", New CultureInfo("id-ID")),
                       fontIsi, XBrushes.Black, marginKiri, 68)
    End Sub

    Private Sub GambarHeaderTabel(gfx As XGraphics, fontHeader As XFont, judul() As String,
                                  lebar() As Double, marginKiri As Double, y As Double, tinggi As Double)
        Dim x As Double = marginKiri
        For i As Integer = 0 To judul.Length - 1
            gfx.DrawRectangle(XPens.Black, XBrushes.LightGray, x, y, lebar(i), tinggi)
            gfx.DrawString(judul(i), fontHeader, XBrushes.Black,
                           New XRect(x + 4, y, lebar(i) - 8, tinggi), XStringFormats.CenterLeft)
            x += lebar(i)
        Next
    End Sub

    Private Function PotongTeks(gfx As XGraphics, teks As String, font As XFont, lebarMaks As Double) As String
        If gfx.MeasureString(teks, font).Width <= lebarMaks Then Return teks
        While teks.Length > 1 AndAlso gfx.MeasureString(teks & "...", font).Width > lebarMaks
            teks = teks.Substring(0, teks.Length - 1)
        End While
        Return teks & "..."
    End Function

End Class
