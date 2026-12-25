<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormLaporan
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
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        pnlAtas = New Panel()
        lblJudul = New Label()
        btnExportPDF = New Button()
        dgvLaporan = New DataGridView()
        pnlAtas.SuspendLayout()
        CType(dgvLaporan, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' pnlAtas
        '
        pnlAtas.BackColor = Color.FromArgb(CByte(15), CByte(118), CByte(110))
        pnlAtas.Controls.Add(btnExportPDF)
        pnlAtas.Controls.Add(lblJudul)
        pnlAtas.Dock = DockStyle.Top
        pnlAtas.Location = New Point(0, 0)
        pnlAtas.Name = "pnlAtas"
        pnlAtas.Size = New Size(760, 56)
        pnlAtas.TabIndex = 1
        '
        ' lblJudul
        '
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudul.ForeColor = Color.White
        lblJudul.Location = New Point(20, 12)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(185, 28)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Laporan Data Obat"
        '
        ' btnExportPDF
        '
        btnExportPDF.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnExportPDF.BackColor = Color.White
        btnExportPDF.Cursor = Cursors.Hand
        btnExportPDF.FlatAppearance.BorderSize = 0
        btnExportPDF.FlatStyle = FlatStyle.Flat
        btnExportPDF.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnExportPDF.ForeColor = Color.FromArgb(CByte(15), CByte(118), CByte(110))
        btnExportPDF.Location = New Point(624, 11)
        btnExportPDF.Name = "btnExportPDF"
        btnExportPDF.Size = New Size(116, 34)
        btnExportPDF.TabIndex = 1
        btnExportPDF.Text = "Export PDF"
        btnExportPDF.UseVisualStyleBackColor = False
        '
        ' dgvLaporan
        '
        dgvLaporan.AllowUserToAddRows = False
        dgvLaporan.AllowUserToDeleteRows = False
        dgvLaporan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvLaporan.BackgroundColor = Color.White
        dgvLaporan.BorderStyle = BorderStyle.None
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(15), CByte(118), CByte(110))
        DataGridViewCellStyle1.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle1.ForeColor = Color.White
        DataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(CByte(15), CByte(118), CByte(110))
        DataGridViewCellStyle1.SelectionForeColor = Color.White
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvLaporan.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvLaporan.ColumnHeadersHeight = 34
        dgvLaporan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle2.BackColor = Color.White
        DataGridViewCellStyle2.ForeColor = Color.FromArgb(CByte(31), CByte(41), CByte(55))
        DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(CByte(204), CByte(251), CByte(241))
        DataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(CByte(31), CByte(41), CByte(55))
        dgvLaporan.DefaultCellStyle = DataGridViewCellStyle2
        dgvLaporan.Dock = DockStyle.Fill
        dgvLaporan.EnableHeadersVisualStyles = False
        dgvLaporan.GridColor = Color.FromArgb(CByte(229), CByte(231), CByte(235))
        dgvLaporan.Location = New Point(0, 56)
        dgvLaporan.MultiSelect = False
        dgvLaporan.Name = "dgvLaporan"
        dgvLaporan.ReadOnly = True
        dgvLaporan.RowHeadersVisible = False
        dgvLaporan.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvLaporan.Size = New Size(760, 424)
        dgvLaporan.TabIndex = 0
        '
        ' FormLaporan
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(760, 480)
        Controls.Add(dgvLaporan)
        Controls.Add(pnlAtas)
        Name = "FormLaporan"
        Text = "Laporan Obat"
        pnlAtas.ResumeLayout(False)
        pnlAtas.PerformLayout()
        CType(dgvLaporan, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlAtas As Panel
    Friend WithEvents lblJudul As Label
    Friend WithEvents btnExportPDF As Button
    Friend WithEvents dgvLaporan As DataGridView
End Class
