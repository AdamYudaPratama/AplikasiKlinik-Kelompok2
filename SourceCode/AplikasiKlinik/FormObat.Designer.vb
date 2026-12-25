<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormObat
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
        pnlHeader = New Panel()
        lblJudul = New Label()
        lblKodeObat = New Label()
        txtKodeObat = New TextBox()
        lblNamaObat = New Label()
        txtNamaObat = New TextBox()
        lblTipeObat = New Label()
        cbTipe = New ComboBox()
        lblVendor = New Label()
        cbVendor = New ComboBox()
        lblQty = New Label()
        txtQty = New TextBox()
        btnSimpan = New Button()
        btnUbah = New Button()
        btnHapus = New Button()
        btnBersih = New Button()
        lblCari = New Label()
        txtCari = New TextBox()
        lblFilter = New Label()
        cbFilterTipe = New ComboBox()
        btnCari = New Button()
        dgvObat = New DataGridView()
        pnlHeader.SuspendLayout()
        CType(dgvObat, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' pnlHeader
        '
        pnlHeader.BackColor = Color.FromArgb(CByte(15), CByte(118), CByte(110))
        pnlHeader.Controls.Add(lblJudul)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(880, 60)
        pnlHeader.TabIndex = 21
        '
        ' lblJudul
        '
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudul.ForeColor = Color.White
        lblJudul.Location = New Point(20, 14)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(305, 30)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Pencatatan Stok Obat Masuk"
        '
        ' lblKodeObat
        '
        lblKodeObat.AutoSize = True
        lblKodeObat.Location = New Point(24, 76)
        lblKodeObat.Name = "lblKodeObat"
        lblKodeObat.Size = New Size(62, 15)
        lblKodeObat.TabIndex = 0
        lblKodeObat.Text = "Kode Obat"
        '
        ' txtKodeObat
        '
        txtKodeObat.Location = New Point(24, 96)
        txtKodeObat.Name = "txtKodeObat"
        txtKodeObat.Size = New Size(260, 23)
        txtKodeObat.TabIndex = 1
        '
        ' lblNamaObat
        '
        lblNamaObat.AutoSize = True
        lblNamaObat.Location = New Point(310, 76)
        lblNamaObat.Name = "lblNamaObat"
        lblNamaObat.Size = New Size(68, 15)
        lblNamaObat.TabIndex = 2
        lblNamaObat.Text = "Nama Obat"
        '
        ' txtNamaObat
        '
        txtNamaObat.Location = New Point(310, 96)
        txtNamaObat.Name = "txtNamaObat"
        txtNamaObat.Size = New Size(260, 23)
        txtNamaObat.TabIndex = 3
        '
        ' lblTipeObat
        '
        lblTipeObat.AutoSize = True
        lblTipeObat.Location = New Point(596, 76)
        lblTipeObat.Name = "lblTipeObat"
        lblTipeObat.Size = New Size(58, 15)
        lblTipeObat.TabIndex = 4
        lblTipeObat.Text = "Tipe Obat"
        '
        ' cbTipe
        '
        cbTipe.FormattingEnabled = True
        cbTipe.Items.AddRange(New Object() {"Tablet", "Kapsul", "Sirup", "Salep", "Injeksi", "Tetes"})
        cbTipe.Location = New Point(596, 96)
        cbTipe.Name = "cbTipe"
        cbTipe.Size = New Size(260, 23)
        cbTipe.TabIndex = 5
        '
        ' lblVendor
        '
        lblVendor.AutoSize = True
        lblVendor.Location = New Point(24, 134)
        lblVendor.Name = "lblVendor"
        lblVendor.Size = New Size(44, 15)
        lblVendor.TabIndex = 6
        lblVendor.Text = "Vendor"
        '
        ' cbVendor
        '
        cbVendor.DropDownWidth = 360
        cbVendor.FormattingEnabled = True
        cbVendor.Items.AddRange(New Object() {"PT Enseval Putera Megatrading Tbk (EPMT)", "PT Anugerah Pharmindo Lestari (APL)", "PT Anugrah Argon Medica (AAM)", "PT Kimia Farma Trading & Distribution (KFTD)", "PT Bina San Prima (BSP)", "PT Dos Ni Roha (DNR).", "PT Antarmitra Sembada (AMS)", "PT Penta Valent Tbk.", "PT Mensa Binasukses (MBS)", "PT Parit Padang Global (PPG)", "PT Millenium Pharmacon International Tbk (MPI)", "PT Rajawali Nusindo", "PT Indofarma Global Medika (IGM)"})
        cbVendor.Location = New Point(24, 154)
        cbVendor.Name = "cbVendor"
        cbVendor.Size = New Size(260, 23)
        cbVendor.TabIndex = 7
        '
        ' lblQty
        '
        lblQty.AutoSize = True
        lblQty.Location = New Point(310, 134)
        lblQty.Name = "lblQty"
        lblQty.Size = New Size(28, 15)
        lblQty.TabIndex = 8
        lblQty.Text = "QTY"
        '
        ' txtQty
        '
        txtQty.Location = New Point(310, 154)
        txtQty.Name = "txtQty"
        txtQty.Size = New Size(260, 23)
        txtQty.TabIndex = 9
        '
        ' btnSimpan
        '
        btnSimpan.BackColor = Color.FromArgb(CByte(22), CByte(163), CByte(74))
        btnSimpan.Cursor = Cursors.Hand
        btnSimpan.FlatAppearance.BorderSize = 0
        btnSimpan.FlatStyle = FlatStyle.Flat
        btnSimpan.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSimpan.ForeColor = Color.White
        btnSimpan.Location = New Point(24, 196)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(110, 34)
        btnSimpan.TabIndex = 10
        btnSimpan.Text = "Simpan"
        btnSimpan.UseVisualStyleBackColor = False
        '
        ' btnUbah
        '
        btnUbah.BackColor = Color.FromArgb(CByte(37), CByte(99), CByte(235))
        btnUbah.Cursor = Cursors.Hand
        btnUbah.FlatAppearance.BorderSize = 0
        btnUbah.FlatStyle = FlatStyle.Flat
        btnUbah.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnUbah.ForeColor = Color.White
        btnUbah.Location = New Point(144, 196)
        btnUbah.Name = "btnUbah"
        btnUbah.Size = New Size(110, 34)
        btnUbah.TabIndex = 11
        btnUbah.Text = "Ubah"
        btnUbah.UseVisualStyleBackColor = False
        '
        ' btnHapus
        '
        btnHapus.BackColor = Color.FromArgb(CByte(220), CByte(38), CByte(38))
        btnHapus.Cursor = Cursors.Hand
        btnHapus.FlatAppearance.BorderSize = 0
        btnHapus.FlatStyle = FlatStyle.Flat
        btnHapus.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnHapus.ForeColor = Color.White
        btnHapus.Location = New Point(264, 196)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(110, 34)
        btnHapus.TabIndex = 12
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = False
        '
        ' btnBersih
        '
        btnBersih.BackColor = Color.FromArgb(CByte(107), CByte(114), CByte(128))
        btnBersih.Cursor = Cursors.Hand
        btnBersih.FlatAppearance.BorderSize = 0
        btnBersih.FlatStyle = FlatStyle.Flat
        btnBersih.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBersih.ForeColor = Color.White
        btnBersih.Location = New Point(384, 196)
        btnBersih.Name = "btnBersih"
        btnBersih.Size = New Size(110, 34)
        btnBersih.TabIndex = 13
        btnBersih.Text = "Bersih"
        btnBersih.UseVisualStyleBackColor = False
        '
        ' lblCari
        '
        lblCari.AutoSize = True
        lblCari.Location = New Point(24, 254)
        lblCari.Name = "lblCari"
        lblCari.Size = New Size(28, 15)
        lblCari.TabIndex = 14
        lblCari.Text = "Cari"
        '
        ' txtCari
        '
        txtCari.Location = New Point(66, 250)
        txtCari.Name = "txtCari"
        txtCari.PlaceholderText = "Kode atau nama obat"
        txtCari.Size = New Size(250, 23)
        txtCari.TabIndex = 15
        '
        ' lblFilter
        '
        lblFilter.AutoSize = True
        lblFilter.Location = New Point(336, 254)
        lblFilter.Name = "lblFilter"
        lblFilter.Size = New Size(30, 15)
        lblFilter.TabIndex = 16
        lblFilter.Text = "Tipe"
        '
        ' cbFilterTipe
        '
        cbFilterTipe.DropDownStyle = ComboBoxStyle.DropDownList
        cbFilterTipe.FormattingEnabled = True
        cbFilterTipe.Items.AddRange(New Object() {"Semua Tipe", "Tablet", "Kapsul", "Sirup", "Salep", "Injeksi", "Tetes"})
        cbFilterTipe.Location = New Point(376, 250)
        cbFilterTipe.Name = "cbFilterTipe"
        cbFilterTipe.Size = New Size(170, 23)
        cbFilterTipe.TabIndex = 17
        '
        ' btnCari
        '
        btnCari.BackColor = Color.FromArgb(CByte(15), CByte(118), CByte(110))
        btnCari.Cursor = Cursors.Hand
        btnCari.FlatAppearance.BorderSize = 0
        btnCari.FlatStyle = FlatStyle.Flat
        btnCari.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnCari.ForeColor = Color.White
        btnCari.Location = New Point(562, 247)
        btnCari.Name = "btnCari"
        btnCari.Size = New Size(90, 30)
        btnCari.TabIndex = 18
        btnCari.Text = "Cari"
        btnCari.UseVisualStyleBackColor = False
        '
        ' dgvObat
        '
        dgvObat.AllowUserToAddRows = False
        dgvObat.AllowUserToDeleteRows = False
        dgvObat.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvObat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvObat.BackgroundColor = Color.White
        dgvObat.BorderStyle = BorderStyle.None
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(15), CByte(118), CByte(110))
        DataGridViewCellStyle1.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle1.ForeColor = Color.White
        DataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(CByte(15), CByte(118), CByte(110))
        DataGridViewCellStyle1.SelectionForeColor = Color.White
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvObat.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvObat.ColumnHeadersHeight = 34
        dgvObat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle2.BackColor = Color.White
        DataGridViewCellStyle2.ForeColor = Color.FromArgb(CByte(31), CByte(41), CByte(55))
        DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(CByte(204), CByte(251), CByte(241))
        DataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(CByte(31), CByte(41), CByte(55))
        dgvObat.DefaultCellStyle = DataGridViewCellStyle2
        dgvObat.EnableHeadersVisualStyles = False
        dgvObat.GridColor = Color.FromArgb(CByte(229), CByte(231), CByte(235))
        dgvObat.Location = New Point(24, 292)
        dgvObat.MultiSelect = False
        dgvObat.Name = "dgvObat"
        dgvObat.ReadOnly = True
        dgvObat.RowHeadersVisible = False
        dgvObat.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvObat.Size = New Size(832, 284)
        dgvObat.TabIndex = 19
        '
        ' FormObat
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(244), CByte(246), CByte(250))
        ClientSize = New Size(880, 600)
        Controls.Add(dgvObat)
        Controls.Add(btnCari)
        Controls.Add(cbFilterTipe)
        Controls.Add(lblFilter)
        Controls.Add(txtCari)
        Controls.Add(lblCari)
        Controls.Add(btnBersih)
        Controls.Add(btnHapus)
        Controls.Add(btnUbah)
        Controls.Add(btnSimpan)
        Controls.Add(txtQty)
        Controls.Add(lblQty)
        Controls.Add(cbVendor)
        Controls.Add(lblVendor)
        Controls.Add(cbTipe)
        Controls.Add(lblTipeObat)
        Controls.Add(txtNamaObat)
        Controls.Add(lblNamaObat)
        Controls.Add(txtKodeObat)
        Controls.Add(lblKodeObat)
        Controls.Add(pnlHeader)
        MinimumSize = New Size(896, 639)
        Name = "FormObat"
        Text = "Data Obat"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        CType(dgvObat, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblJudul As Label
    Friend WithEvents lblKodeObat As Label
    Friend WithEvents txtKodeObat As TextBox
    Friend WithEvents lblNamaObat As Label
    Friend WithEvents txtNamaObat As TextBox
    Friend WithEvents lblTipeObat As Label
    Friend WithEvents cbTipe As ComboBox
    Friend WithEvents lblVendor As Label
    Friend WithEvents cbVendor As ComboBox
    Friend WithEvents lblQty As Label
    Friend WithEvents txtQty As TextBox
    Friend WithEvents btnSimpan As Button
    Friend WithEvents btnUbah As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnBersih As Button
    Friend WithEvents lblCari As Label
    Friend WithEvents txtCari As TextBox
    Friend WithEvents lblFilter As Label
    Friend WithEvents cbFilterTipe As ComboBox
    Friend WithEvents btnCari As Button
    Friend WithEvents dgvObat As DataGridView
End Class
