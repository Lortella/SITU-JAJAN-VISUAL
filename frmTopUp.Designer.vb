<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmTopUp
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.pnlCard = New System.Windows.Forms.Panel()
        Me.lblRp = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtNominal = New System.Windows.Forms.TextBox()
        Me.GroupBoxMetode = New System.Windows.Forms.GroupBox()
        Me.rbEWallet = New System.Windows.Forms.RadioButton()
        Me.rbVA = New System.Windows.Forms.RadioButton()
        Me.cmbBank = New System.Windows.Forms.ComboBox()
        Me.pnlDetailBayar = New System.Windows.Forms.Panel()
        Me.lblDeadline = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.lblNoVA = New System.Windows.Forms.Label()
        Me.lblKetMetode = New System.Windows.Forms.Label()
        Me.btnKonfirmasi = New System.Windows.Forms.Button()
        Me.pnlLoading = New System.Windows.Forms.Panel()
        Me.PanelLoadingBox = New System.Windows.Forms.Panel()
        Me.lblLoadingStatus = New System.Windows.Forms.Label()
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar()
        Me.TimerLoading = New System.Windows.Forms.Timer(Me.components)
        Me.pnlHeader.SuspendLayout()
        Me.pnlCard.SuspendLayout()
        Me.GroupBoxMetode.SuspendLayout()
        Me.pnlDetailBayar.SuspendLayout()
        Me.pnlLoading.SuspendLayout()
        Me.PanelLoadingBox.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.RoyalBlue
        Me.pnlHeader.Controls.Add(Me.btnClose)
        Me.pnlHeader.Controls.Add(Me.lblTitle)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(450, 60)
        Me.pnlHeader.TabIndex = 0
        '
        'btnClose
        '
        Me.btnClose.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClose.FlatAppearance.BorderSize = 0
        Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClose.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.btnClose.ForeColor = System.Drawing.Color.White
        Me.btnClose.Location = New System.Drawing.Point(398, 9)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(40, 40)
        Me.btnClose.TabIndex = 1
        Me.btnClose.Text = "X"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(15, 17)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(170, 25)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Isi Saldo / Top Up"
        '
        'pnlCard
        '
        Me.pnlCard.BackColor = System.Drawing.Color.White
        Me.pnlCard.Controls.Add(Me.lblRp)
        Me.pnlCard.Controls.Add(Me.Label1)
        Me.pnlCard.Controls.Add(Me.txtNominal)
        Me.pnlCard.Controls.Add(Me.GroupBoxMetode)
        Me.pnlCard.Controls.Add(Me.pnlDetailBayar)
        Me.pnlCard.Controls.Add(Me.btnKonfirmasi)
        Me.pnlCard.Location = New System.Drawing.Point(20, 80)
        Me.pnlCard.Name = "pnlCard"
        Me.pnlCard.Padding = New System.Windows.Forms.Padding(20)
        Me.pnlCard.Size = New System.Drawing.Size(410, 500)
        Me.pnlCard.TabIndex = 7
        '
        'lblRp
        '
        Me.lblRp.AutoSize = True
        Me.lblRp.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblRp.ForeColor = System.Drawing.Color.DimGray
        Me.lblRp.Location = New System.Drawing.Point(20, 53)
        Me.lblRp.Name = "lblRp"
        Me.lblRp.Size = New System.Drawing.Size(30, 21)
        Me.lblRp.TabIndex = 6
        Me.lblRp.Text = "Rp"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.Color.DimGray
        Me.Label1.Location = New System.Drawing.Point(20, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(124, 17)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Masukkan Nominal"
        '
        'txtNominal
        '
        Me.txtNominal.BackColor = System.Drawing.Color.WhiteSmoke
        Me.txtNominal.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtNominal.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNominal.ForeColor = System.Drawing.Color.Black
        Me.txtNominal.Location = New System.Drawing.Point(56, 50)
        Me.txtNominal.Name = "txtNominal"
        Me.txtNominal.Size = New System.Drawing.Size(331, 28)
        Me.txtNominal.TabIndex = 2
        '
        'GroupBoxMetode
        '
        Me.GroupBoxMetode.Controls.Add(Me.rbEWallet)
        Me.GroupBoxMetode.Controls.Add(Me.rbVA)
        Me.GroupBoxMetode.Controls.Add(Me.cmbBank)
        Me.GroupBoxMetode.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold)
        Me.GroupBoxMetode.ForeColor = System.Drawing.Color.DimGray
        Me.GroupBoxMetode.Location = New System.Drawing.Point(23, 100)
        Me.GroupBoxMetode.Name = "GroupBoxMetode"
        Me.GroupBoxMetode.Size = New System.Drawing.Size(364, 120)
        Me.GroupBoxMetode.TabIndex = 3
        Me.GroupBoxMetode.TabStop = False
        Me.GroupBoxMetode.Text = "Metode Pembayaran"
        '
        'rbEWallet
        '
        Me.rbEWallet.AutoSize = True
        Me.rbEWallet.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rbEWallet.Location = New System.Drawing.Point(170, 35)
        Me.rbEWallet.Name = "rbEWallet"
        Me.rbEWallet.Size = New System.Drawing.Size(127, 21)
        Me.rbEWallet.TabIndex = 1
        Me.rbEWallet.TabStop = True
        Me.rbEWallet.Text = "E-Wallet (QRIS)"
        Me.rbEWallet.UseVisualStyleBackColor = True
        '
        'rbVA
        '
        Me.rbVA.AutoSize = True
        Me.rbVA.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rbVA.Location = New System.Drawing.Point(20, 35)
        Me.rbVA.Name = "rbVA"
        Me.rbVA.Size = New System.Drawing.Size(139, 21)
        Me.rbVA.TabIndex = 0
        Me.rbVA.TabStop = True
        Me.rbVA.Text = "Virtual Account"
        Me.rbVA.UseVisualStyleBackColor = True
        '
        'cmbBank
        '
        Me.cmbBank.BackColor = System.Drawing.Color.WhiteSmoke
        Me.cmbBank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbBank.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbBank.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbBank.FormattingEnabled = True
        Me.cmbBank.Location = New System.Drawing.Point(20, 75)
        Me.cmbBank.Name = "cmbBank"
        Me.cmbBank.Size = New System.Drawing.Size(325, 25)
        Me.cmbBank.TabIndex = 2
        '
        'pnlDetailBayar
        '
        Me.pnlDetailBayar.BackColor = System.Drawing.Color.AliceBlue
        Me.pnlDetailBayar.Controls.Add(Me.lblDeadline)
        Me.pnlDetailBayar.Controls.Add(Me.Label4)
        Me.pnlDetailBayar.Controls.Add(Me.lblNoVA)
        Me.pnlDetailBayar.Controls.Add(Me.lblKetMetode)
        Me.pnlDetailBayar.Location = New System.Drawing.Point(23, 240)
        Me.pnlDetailBayar.Name = "pnlDetailBayar"
        Me.pnlDetailBayar.Size = New System.Drawing.Size(364, 150)
        Me.pnlDetailBayar.TabIndex = 4
        Me.pnlDetailBayar.Visible = False
        '
        'lblDeadline
        '
        Me.lblDeadline.AutoSize = True
        Me.lblDeadline.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblDeadline.ForeColor = System.Drawing.Color.Crimson
        Me.lblDeadline.Location = New System.Drawing.Point(15, 120)
        Me.lblDeadline.Name = "lblDeadline"
        Me.lblDeadline.Size = New System.Drawing.Size(125, 15)
        Me.lblDeadline.TabIndex = 3
        Me.lblDeadline.Text = "Bayar sebelum: 12:00"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.Label4.ForeColor = System.Drawing.Color.SteelBlue
        Me.Label4.Location = New System.Drawing.Point(15, 15)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(107, 13)
        Me.Label4.TabIndex = 2
        Me.Label4.Text = "Detail Pembayaran"
        '
        'lblNoVA
        '
        Me.lblNoVA.AutoSize = True
        Me.lblNoVA.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblNoVA.ForeColor = System.Drawing.Color.RoyalBlue
        Me.lblNoVA.Location = New System.Drawing.Point(15, 65)
        Me.lblNoVA.Name = "lblNoVA"
        Me.lblNoVA.Size = New System.Drawing.Size(217, 32)
        Me.lblNoVA.TabIndex = 1
        Me.lblNoVA.Text = "8800 0000 0000"
        '
        'lblKetMetode
        '
        Me.lblKetMetode.AutoSize = True
        Me.lblKetMetode.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblKetMetode.ForeColor = System.Drawing.Color.Black
        Me.lblKetMetode.Location = New System.Drawing.Point(15, 40)
        Me.lblKetMetode.Name = "lblKetMetode"
        Me.lblKetMetode.Size = New System.Drawing.Size(130, 19)
        Me.lblKetMetode.TabIndex = 0
        Me.lblKetMetode.Text = "Nomor VA Mandiri:"
        '
        'btnKonfirmasi
        '
        Me.btnKonfirmasi.BackColor = System.Drawing.Color.RoyalBlue
        Me.btnKonfirmasi.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnKonfirmasi.Enabled = False
        Me.btnKonfirmasi.FlatAppearance.BorderSize = 0
        Me.btnKonfirmasi.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnKonfirmasi.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold)
        Me.btnKonfirmasi.ForeColor = System.Drawing.Color.White
        Me.btnKonfirmasi.Location = New System.Drawing.Point(23, 420)
        Me.btnKonfirmasi.Name = "btnKonfirmasi"
        Me.btnKonfirmasi.Size = New System.Drawing.Size(364, 50)
        Me.btnKonfirmasi.TabIndex = 5
        Me.btnKonfirmasi.Text = "KONFIRMASI SUDAH BAYAR"
        Me.btnKonfirmasi.UseVisualStyleBackColor = False
        '
        'pnlLoading
        '
        Me.pnlLoading.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.pnlLoading.Controls.Add(Me.PanelLoadingBox)
        Me.pnlLoading.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlLoading.Location = New System.Drawing.Point(0, 0)
        Me.pnlLoading.Name = "pnlLoading"
        Me.pnlLoading.Size = New System.Drawing.Size(450, 600)
        Me.pnlLoading.TabIndex = 6
        Me.pnlLoading.Visible = False
        '
        'PanelLoadingBox
        '
        Me.PanelLoadingBox.BackColor = System.Drawing.Color.White
        Me.PanelLoadingBox.Controls.Add(Me.lblLoadingStatus)
        Me.PanelLoadingBox.Controls.Add(Me.ProgressBar1)
        Me.PanelLoadingBox.Location = New System.Drawing.Point(75, 220)
        Me.PanelLoadingBox.Name = "PanelLoadingBox"
        Me.PanelLoadingBox.Size = New System.Drawing.Size(300, 120)
        Me.PanelLoadingBox.TabIndex = 2
        '
        'lblLoadingStatus
        '
        Me.lblLoadingStatus.AutoSize = True
        Me.lblLoadingStatus.BackColor = System.Drawing.Color.Transparent
        Me.lblLoadingStatus.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblLoadingStatus.ForeColor = System.Drawing.Color.DimGray
        Me.lblLoadingStatus.Location = New System.Drawing.Point(65, 30)
        Me.lblLoadingStatus.Name = "lblLoadingStatus"
        Me.lblLoadingStatus.Size = New System.Drawing.Size(169, 20)
        Me.lblLoadingStatus.TabIndex = 1
        Me.lblLoadingStatus.Text = "Memproses Transaksi..."
        '
        'ProgressBar1
        '
        Me.ProgressBar1.Location = New System.Drawing.Point(25, 65)
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(250, 23)
        Me.ProgressBar1.TabIndex = 0
        '
        'TimerLoading
        '
        Me.TimerLoading.Interval = 500
        '
        'frmTopUp
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Gainsboro
        Me.ClientSize = New System.Drawing.Size(450, 600)
        Me.Controls.Add(Me.pnlLoading)
        Me.Controls.Add(Me.pnlCard)
        Me.Controls.Add(Me.pnlHeader)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmTopUp"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Top Up"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlCard.ResumeLayout(False)
        Me.pnlCard.PerformLayout()
        Me.GroupBoxMetode.ResumeLayout(False)
        Me.GroupBoxMetode.PerformLayout()
        Me.pnlDetailBayar.ResumeLayout(False)
        Me.pnlDetailBayar.PerformLayout()
        Me.pnlLoading.ResumeLayout(False)
        Me.PanelLoadingBox.ResumeLayout(False)
        Me.PanelLoadingBox.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents btnClose As Button
    Friend WithEvents pnlCard As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents txtNominal As TextBox
    Friend WithEvents GroupBoxMetode As GroupBox
    Friend WithEvents rbEWallet As RadioButton
    Friend WithEvents rbVA As RadioButton
    Friend WithEvents cmbBank As ComboBox
    Friend WithEvents pnlDetailBayar As Panel
    Friend WithEvents lblNoVA As Label
    Friend WithEvents lblKetMetode As Label
    Friend WithEvents btnKonfirmasi As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents lblDeadline As Label
    Friend WithEvents pnlLoading As Panel
    Friend WithEvents PanelLoadingBox As Panel
    Friend WithEvents ProgressBar1 As ProgressBar
    Friend WithEvents lblLoadingStatus As Label
    Friend WithEvents TimerLoading As Timer
    Friend WithEvents lblRp As Label
End Class