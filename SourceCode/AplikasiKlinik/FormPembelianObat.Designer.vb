<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormPembelianObat
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        pnlHeader = New Panel()
        lblJudul = New Label()
        lblKodeObat = New Label()
        cmbVendor = New ComboBox()
        lblVendor = New Label()
        txtQty = New TextBox()
        lblQty = New Label()
        TxtHarga = New TextBox()
        Label1 = New Label()
        Cmbstatus = New ComboBox()
        Label2 = New Label()
        btnBersih = New Button()
        btnHapus = New Button()
        btnUbah = New Button()
        btnSimpan = New Button()
        dgvRequest = New DataGridView()
        btnCari = New Button()
        cmbTipe = New ComboBox()
        lblFilter = New Label()
        txtCari = New TextBox()
        lblCari = New Label()
        cmbNamaObat = New ComboBox()
        dtpTanggalRequest = New DateTimePicker()
        Label3 = New Label()
        pnlHeader.SuspendLayout()
        CType(dgvRequest, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.FromArgb(CByte(15), CByte(118), CByte(110))
        pnlHeader.Controls.Add(lblJudul)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1107, 60)
        pnlHeader.TabIndex = 22
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudul.ForeColor = Color.White
        lblJudul.Location = New Point(20, 14)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(258, 30)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Request Pembelian Obat"
        ' 
        ' lblKodeObat
        ' 
        lblKodeObat.AutoSize = True
        lblKodeObat.Location = New Point(12, 148)
        lblKodeObat.Name = "lblKodeObat"
        lblKodeObat.Size = New Size(68, 15)
        lblKodeObat.TabIndex = 2
        lblKodeObat.Text = "Nama Obat"
        ' 
        ' cmbVendor
        ' 
        cmbVendor.DropDownWidth = 360
        cmbVendor.FormattingEnabled = True
        cmbVendor.Items.AddRange(New Object() {"PT Enseval Putera Megatrading Tbk (EPMT)", "PT Anugerah Pharmindo Lestari (APL)", "PT Anugrah Argon Medica (AAM)", "PT Kimia Farma Trading & Distribution (KFTD)", "PT Bina San Prima (BSP)", "PT Dos Ni Roha (DNR).", "PT Antarmitra Sembada (AMS)", "PT Penta Valent Tbk.", "PT Mensa Binasukses (MBS)", "PT Parit Padang Global (PPG)", "PT Millenium Pharmacon International Tbk (MPI)", "PT Rajawali Nusindo", "PT Indofarma Global Medika (IGM)"})
        cmbVendor.Location = New Point(320, 166)
        cmbVendor.Name = "cmbVendor"
        cmbVendor.Size = New Size(260, 23)
        cmbVendor.TabIndex = 24
        ' 
        ' lblVendor
        ' 
        lblVendor.AutoSize = True
        lblVendor.Location = New Point(320, 146)
        lblVendor.Name = "lblVendor"
        lblVendor.Size = New Size(44, 15)
        lblVendor.TabIndex = 23
        lblVendor.Text = "Vendor"
        ' 
        ' txtQty
        ' 
        txtQty.Location = New Point(625, 166)
        txtQty.Name = "txtQty"
        txtQty.Size = New Size(260, 23)
        txtQty.TabIndex = 26
        ' 
        ' lblQty
        ' 
        lblQty.AutoSize = True
        lblQty.Location = New Point(625, 146)
        lblQty.Name = "lblQty"
        lblQty.Size = New Size(29, 15)
        lblQty.TabIndex = 25
        lblQty.Text = "QTY"
        ' 
        ' TxtHarga
        ' 
        TxtHarga.Location = New Point(320, 94)
        TxtHarga.Name = "TxtHarga"
        TxtHarga.Size = New Size(260, 23)
        TxtHarga.TabIndex = 28
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(320, 76)
        Label1.Name = "Label1"
        Label1.Size = New Size(39, 15)
        Label1.TabIndex = 27
        Label1.Text = "Harga"
        ' 
        ' Cmbstatus
        ' 
        Cmbstatus.FormattingEnabled = True
        Cmbstatus.Location = New Point(625, 94)
        Cmbstatus.Name = "Cmbstatus"
        Cmbstatus.Size = New Size(260, 23)
        Cmbstatus.TabIndex = 29
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(630, 76)
        Label2.Name = "Label2"
        Label2.Size = New Size(39, 15)
        Label2.TabIndex = 30
        Label2.Text = "Status"
        ' 
        ' btnBersih
        ' 
        btnBersih.BackColor = Color.FromArgb(CByte(107), CByte(114), CByte(128))
        btnBersih.Cursor = Cursors.Hand
        btnBersih.FlatAppearance.BorderSize = 0
        btnBersih.FlatStyle = FlatStyle.Flat
        btnBersih.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBersih.ForeColor = Color.White
        btnBersih.Location = New Point(641, 258)
        btnBersih.Name = "btnBersih"
        btnBersih.Size = New Size(110, 34)
        btnBersih.TabIndex = 34
        btnBersih.Text = "Bersih"
        btnBersih.UseVisualStyleBackColor = False
        ' 
        ' btnHapus
        ' 
        btnHapus.BackColor = Color.FromArgb(CByte(220), CByte(38), CByte(38))
        btnHapus.Cursor = Cursors.Hand
        btnHapus.FlatAppearance.BorderSize = 0
        btnHapus.FlatStyle = FlatStyle.Flat
        btnHapus.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnHapus.ForeColor = Color.White
        btnHapus.Location = New Point(483, 258)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(110, 34)
        btnHapus.TabIndex = 33
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = False
        ' 
        ' btnUbah
        ' 
        btnUbah.BackColor = Color.FromArgb(CByte(37), CByte(99), CByte(235))
        btnUbah.Cursor = Cursors.Hand
        btnUbah.FlatAppearance.BorderSize = 0
        btnUbah.FlatStyle = FlatStyle.Flat
        btnUbah.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnUbah.ForeColor = Color.White
        btnUbah.Location = New Point(294, 258)
        btnUbah.Name = "btnUbah"
        btnUbah.Size = New Size(110, 34)
        btnUbah.TabIndex = 32
        btnUbah.Text = "Ubah"
        btnUbah.UseVisualStyleBackColor = False
        ' 
        ' btnSimpan
        ' 
        btnSimpan.BackColor = Color.FromArgb(CByte(22), CByte(163), CByte(74))
        btnSimpan.Cursor = Cursors.Hand
        btnSimpan.FlatAppearance.BorderSize = 0
        btnSimpan.FlatStyle = FlatStyle.Flat
        btnSimpan.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSimpan.ForeColor = Color.White
        btnSimpan.Location = New Point(116, 258)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(110, 34)
        btnSimpan.TabIndex = 31
        btnSimpan.Text = "Simpan"
        btnSimpan.UseVisualStyleBackColor = False
        ' 
        ' dgvRequest
        ' 
        dgvRequest.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        dgvRequest.BackgroundColor = Color.White
        dgvRequest.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvRequest.Location = New Point(12, 396)
        dgvRequest.Name = "dgvRequest"
        dgvRequest.Size = New Size(1068, 282)
        dgvRequest.TabIndex = 35
        ' 
        ' btnCari
        ' 
        btnCari.BackColor = Color.FromArgb(CByte(15), CByte(118), CByte(110))
        btnCari.Cursor = Cursors.Hand
        btnCari.FlatAppearance.BorderSize = 0
        btnCari.FlatStyle = FlatStyle.Flat
        btnCari.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnCari.ForeColor = Color.White
        btnCari.Location = New Point(564, 339)
        btnCari.Name = "btnCari"
        btnCari.Size = New Size(90, 30)
        btnCari.TabIndex = 40
        btnCari.Text = "Cari"
        btnCari.UseVisualStyleBackColor = False
        ' 
        ' cmbTipe
        ' 
        cmbTipe.DropDownStyle = ComboBoxStyle.DropDownList
        cmbTipe.FormattingEnabled = True
        cmbTipe.Items.AddRange(New Object() {"Semua Tipe", "Tablet", "Kapsul", "Sirup", "Salep", "Injeksi", "Tetes"})
        cmbTipe.Location = New Point(378, 342)
        cmbTipe.Name = "cmbTipe"
        cmbTipe.Size = New Size(170, 23)
        cmbTipe.TabIndex = 39
        ' 
        ' lblFilter
        ' 
        lblFilter.AutoSize = True
        lblFilter.Location = New Point(338, 346)
        lblFilter.Name = "lblFilter"
        lblFilter.Size = New Size(30, 15)
        lblFilter.TabIndex = 38
        lblFilter.Text = "Tipe"
        ' 
        ' txtCari
        ' 
        txtCari.Location = New Point(68, 342)
        txtCari.Name = "txtCari"
        txtCari.PlaceholderText = "Kode atau nama obat"
        txtCari.Size = New Size(250, 23)
        txtCari.TabIndex = 37
        ' 
        ' lblCari
        ' 
        lblCari.AutoSize = True
        lblCari.Location = New Point(26, 346)
        lblCari.Name = "lblCari"
        lblCari.Size = New Size(28, 15)
        lblCari.TabIndex = 36
        lblCari.Text = "Cari"
        ' 
        ' cmbNamaObat
        ' 
        cmbNamaObat.FormattingEnabled = True
        cmbNamaObat.Location = New Point(12, 166)
        cmbNamaObat.Name = "cmbNamaObat"
        cmbNamaObat.Size = New Size(260, 23)
        cmbNamaObat.TabIndex = 41
        ' 
        ' dtpTanggalRequest
        ' 
        dtpTanggalRequest.Location = New Point(12, 94)
        dtpTanggalRequest.Name = "dtpTanggalRequest"
        dtpTanggalRequest.Size = New Size(260, 23)
        dtpTanggalRequest.TabIndex = 42
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(15, 73)
        Label3.Name = "Label3"
        Label3.Size = New Size(108, 15)
        Label3.TabIndex = 43
        Label3.Text = "Tanggal Pembelian"
        ' 
        ' FormPembelianObat
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1107, 623)
        Controls.Add(Label3)
        Controls.Add(dtpTanggalRequest)
        Controls.Add(cmbNamaObat)
        Controls.Add(btnCari)
        Controls.Add(cmbTipe)
        Controls.Add(lblFilter)
        Controls.Add(txtCari)
        Controls.Add(lblCari)
        Controls.Add(dgvRequest)
        Controls.Add(btnBersih)
        Controls.Add(btnHapus)
        Controls.Add(btnUbah)
        Controls.Add(btnSimpan)
        Controls.Add(Label2)
        Controls.Add(Cmbstatus)
        Controls.Add(TxtHarga)
        Controls.Add(Label1)
        Controls.Add(txtQty)
        Controls.Add(lblQty)
        Controls.Add(cmbVendor)
        Controls.Add(lblVendor)
        Controls.Add(lblKodeObat)
        Controls.Add(pnlHeader)
        Name = "FormPembelianObat"
        Text = "Form Pembelian Obat"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        CType(dgvRequest, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblJudul As Label
    Friend WithEvents lblKodeObat As Label
    Friend WithEvents cmbVendor As ComboBox
    Friend WithEvents lblVendor As Label
    Friend WithEvents txtQty As TextBox
    Friend WithEvents lblQty As Label
    Friend WithEvents TxtHarga As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Cmbstatus As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents btnBersih As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnUbah As Button
    Friend WithEvents btnSimpan As Button
    Friend WithEvents dgvRequest As DataGridView
    Friend WithEvents btnCari As Button
    Friend WithEvents cmbTipe As ComboBox
    Friend WithEvents lblFilter As Label
    Friend WithEvents txtCari As TextBox
    Friend WithEvents lblCari As Label
    Friend WithEvents cmbNamaObat As ComboBox
    Friend WithEvents dtpTanggalRequest As DateTimePicker
    Friend WithEvents Label3 As Label
End Class
