<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormUtama
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        MenuStrip1 = New MenuStrip()
        mnFile = New ToolStripMenuItem()
        mnKeluar = New ToolStripMenuItem()
        mnMasterData = New ToolStripMenuItem()
        mnDataObat = New ToolStripMenuItem()
        mnLaporan = New ToolStripMenuItem()
        mnLaporanObat = New ToolStripMenuItem()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.ImageScalingSize = New Size(24, 24)
        MenuStrip1.Items.AddRange(New ToolStripItem() {mnFile, mnMasterData, mnLaporan})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Padding = New Padding(9, 3, 0, 3)
        MenuStrip1.Size = New Size(1429, 35)
        MenuStrip1.TabIndex = 0
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' mnFile
        ' 
        mnFile.DropDownItems.AddRange(New ToolStripItem() {mnKeluar})
        mnFile.Name = "mnFile"
        mnFile.Size = New Size(54, 29)
        mnFile.Text = "File"
        ' 
        ' mnKeluar
        ' 
        mnKeluar.Name = "mnKeluar"
        mnKeluar.Size = New Size(162, 34)
        mnKeluar.Text = "Keluar"
        ' 
        ' mnMasterData
        ' 
        mnMasterData.DropDownItems.AddRange(New ToolStripItem() {mnDataObat})
        mnMasterData.Name = "mnMasterData"
        mnMasterData.Size = New Size(124, 29)
        mnMasterData.Text = "Master Data"
        ' 
        ' mnDataObat
        ' 
        mnDataObat.Name = "mnDataObat"
        mnDataObat.Size = New Size(270, 34)
        mnDataObat.Text = "Data Obat"
        ' 
        ' mnLaporan
        ' 
        mnLaporan.DropDownItems.AddRange(New ToolStripItem() {mnLaporanObat})
        mnLaporan.Name = "mnLaporan"
        mnLaporan.Size = New Size(92, 29)
        mnLaporan.Text = "Laporan"
        ' 
        ' mnLaporanObat
        ' 
        mnLaporanObat.Name = "mnLaporanObat"
        mnLaporanObat.Size = New Size(270, 34)
        mnLaporanObat.Text = "Laporan Obat"
        ' 
        ' FormUtama
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1429, 1050)
        Controls.Add(MenuStrip1)
        IsMdiContainer = True
        MainMenuStrip = MenuStrip1
        Margin = New Padding(4, 5, 4, 5)
        Name = "FormUtama"
        Text = "Aplikasi Klinik"
        WindowState = FormWindowState.Maximized
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents mnFile As ToolStripMenuItem
    Friend WithEvents mnKeluar As ToolStripMenuItem
    Friend WithEvents mnMasterData As ToolStripMenuItem
    Friend WithEvents mnDataObat As ToolStripMenuItem
    Friend WithEvents mnLaporan As ToolStripMenuItem
    Friend WithEvents mnLaporanObat As ToolStripMenuItem
End Class
