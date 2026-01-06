<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmBayar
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
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblTotalTagihan = New System.Windows.Forms.Label()
        Me.pnlMetode = New System.Windows.Forms.Panel()
        Me.rbEWallet = New System.Windows.Forms.RadioButton()
        Me.rbVA = New System.Windows.Forms.RadioButton()
        Me.lblSaldoInfo = New System.Windows.Forms.Label()
        Me.rbSaldo = New System.Windows.Forms.RadioButton()
        Me.btnBayar = New System.Windows.Forms.Button()
        Me.btnTopUp = New System.Windows.Forms.Button()
        Me.btnBatal = New System.Windows.Forms.Button()
        Me.pnlLoading = New System.Windows.Forms.Panel()
        Me.PanelLoadingBox = New System.Windows.Forms.Panel()
        Me.lblLoadingStatus = New System.Windows.Forms.Label()
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar()
        Me.TimerLoading = New System.Windows.Forms.Timer(Me.components)
        Me.pnlMetode.SuspendLayout()
        Me.pnlLoading.SuspendLayout()
        Me.PanelLoadingBox.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.DimGray
        Me.lblTitle.Location = New System.Drawing.Point(20, 20)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(156, 21)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Konfirmasi Bayar"
        '
        'lblTotalTagihan
        '
        Me.lblTotalTagihan.AutoSize = True
        Me.lblTotalTagihan.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalTagihan.ForeColor = System.Drawing.Color.RoyalBlue
        Me.lblTotalTagihan.Location = New System.Drawing.Point(20, 50)
        Me.lblTotalTagihan.Name = "lblTotalTagihan"
        Me.lblTotalTagihan.Size = New System.Drawing.Size(86, 45)
        Me.lblTotalTagihan.TabIndex = 1
        Me.lblTotalTagihan.Text = "Rp 0"
        '
        'pnlMetode
        '
        Me.pnlMetode.BackColor = System.Drawing.Color.WhiteSmoke
        Me.pnlMetode.Controls.Add(Me.rbEWallet)
        Me.pnlMetode.Controls.Add(Me.rbVA)
        Me.pnlMetode.Controls.Add(Me.lblSaldoInfo)
        Me.pnlMetode.Controls.Add(Me.rbSaldo)
        Me.pnlMetode.Location = New System.Drawing.Point(24, 110)
        Me.pnlMetode.Name = "pnlMetode"
        Me.pnlMetode.Padding = New System.Windows.Forms.Padding(10)
        Me.pnlMetode.Size = New System.Drawing.Size(330, 160)
        Me.pnlMetode.TabIndex = 2
        '
        'rbEWallet
        '
        Me.rbEWallet.AutoSize = True
        Me.rbEWallet.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rbEWallet.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rbEWallet.Location = New System.Drawing.Point(15, 115)
        Me.rbEWallet.Name = "rbEWallet"
        Me.rbEWallet.Size = New System.Drawing.Size(117, 23)
        Me.rbEWallet.TabIndex = 3
        Me.rbEWallet.Text = "E-Wallet (QRIS)"
        Me.rbEWallet.UseVisualStyleBackColor = True
        '
        'rbVA
        '
        Me.rbVA.AutoSize = True
        Me.rbVA.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rbVA.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rbVA.Location = New System.Drawing.Point(15, 80)
        Me.rbVA.Name = "rbVA"
        Me.rbVA.Size = New System.Drawing.Size(117, 23)
        Me.rbVA.TabIndex = 2
        Me.rbVA.Text = "Virtual Account"
        Me.rbVA.UseVisualStyleBackColor = True
        '
        'lblSaldoInfo
        '
        Me.lblSaldoInfo.AutoSize = True
        Me.lblSaldoInfo.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSaldoInfo.ForeColor = System.Drawing.Color.Gray
        Me.lblSaldoInfo.Location = New System.Drawing.Point(35, 40)
        Me.lblSaldoInfo.Name = "lblSaldoInfo"
        Me.lblSaldoInfo.Size = New System.Drawing.Size(100, 15)
        Me.lblSaldoInfo.TabIndex = 1
        Me.lblSaldoInfo.Text = "(Sisa Saldo: Rp 0)"
        '
        'rbSaldo
        '
        Me.rbSaldo.AutoSize = True
        Me.rbSaldo.Checked = True
        Me.rbSaldo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rbSaldo.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rbSaldo.Location = New System.Drawing.Point(15, 15)
        Me.rbSaldo.Name = "rbSaldo"
        Me.rbSaldo.Size = New System.Drawing.Size(111, 23)
        Me.rbSaldo.TabIndex = 0
        Me.rbSaldo.TabStop = True
        Me.rbSaldo.Text = "Saldo Aplikasi"
        Me.rbSaldo.UseVisualStyleBackColor = True
        '
        'btnBayar
        '
        Me.btnBayar.BackColor = System.Drawing.Color.SeaGreen
        Me.btnBayar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBayar.FlatAppearance.BorderSize = 0
        Me.btnBayar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBayar.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnBayar.ForeColor = System.Drawing.Color.White
        Me.btnBayar.Location = New System.Drawing.Point(24, 290)
        Me.btnBayar.Name = "btnBayar"
        Me.btnBayar.Size = New System.Drawing.Size(330, 45)
        Me.btnBayar.TabIndex = 3
        Me.btnBayar.Text = "BAYAR SEKARANG"
        Me.btnBayar.UseVisualStyleBackColor = False
        '
        'btnTopUp
        '
        Me.btnTopUp.BackColor = System.Drawing.Color.Orange
        Me.btnTopUp.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTopUp.FlatAppearance.BorderSize = 0
        Me.btnTopUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTopUp.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnTopUp.ForeColor = System.Drawing.Color.White
        Me.btnTopUp.Location = New System.Drawing.Point(24, 290)
        Me.btnTopUp.Name = "btnTopUp"
        Me.btnTopUp.Size = New System.Drawing.Size(330, 45)
        Me.btnTopUp.TabIndex = 4
        Me.btnTopUp.Text = "SALDO TIDAK CUKUP - ISI SALDO"
        Me.btnTopUp.UseVisualStyleBackColor = False
        Me.btnTopUp.Visible = False
        '
        'btnBatal
        '
        Me.btnBatal.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBatal.FlatAppearance.BorderSize = 0
        Me.btnBatal.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBatal.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnBatal.ForeColor = System.Drawing.Color.DimGray
        Me.btnBatal.Location = New System.Drawing.Point(24, 345)
        Me.btnBatal.Name = "btnBatal"
        Me.btnBatal.Size = New System.Drawing.Size(330, 35)
        Me.btnBatal.TabIndex = 5
        Me.btnBatal.Text = "Batal / Kembali"
        Me.btnBatal.UseVisualStyleBackColor = True
        '
        'pnlLoading
        '
        Me.pnlLoading.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.pnlLoading.Controls.Add(Me.PanelLoadingBox)
        Me.pnlLoading.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlLoading.Location = New System.Drawing.Point(0, 0)
        Me.pnlLoading.Name = "pnlLoading"
        Me.pnlLoading.Size = New System.Drawing.Size(380, 390)
        Me.pnlLoading.TabIndex = 6
        Me.pnlLoading.Visible = False
        '
        'PanelLoadingBox
        '
        Me.PanelLoadingBox.BackColor = System.Drawing.Color.White
        Me.PanelLoadingBox.Controls.Add(Me.lblLoadingStatus)
        Me.PanelLoadingBox.Controls.Add(Me.ProgressBar1)
        Me.PanelLoadingBox.Location = New System.Drawing.Point(40, 135)
        Me.PanelLoadingBox.Name = "PanelLoadingBox"
        Me.PanelLoadingBox.Size = New System.Drawing.Size(300, 120)
        Me.PanelLoadingBox.TabIndex = 0
        '
        'lblLoadingStatus
        '
        Me.lblLoadingStatus.AutoSize = True
        Me.lblLoadingStatus.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblLoadingStatus.ForeColor = System.Drawing.Color.DimGray
        Me.lblLoadingStatus.Location = New System.Drawing.Point(60, 30)
        Me.lblLoadingStatus.Name = "lblLoadingStatus"
        Me.lblLoadingStatus.Size = New System.Drawing.Size(183, 20)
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
        'frmBayar
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(380, 390)
        Me.Controls.Add(Me.pnlLoading)
        Me.Controls.Add(Me.btnBatal)
        Me.Controls.Add(Me.btnTopUp)
        Me.Controls.Add(Me.btnBayar)
        Me.Controls.Add(Me.pnlMetode)
        Me.Controls.Add(Me.lblTotalTagihan)
        Me.Controls.Add(Me.lblTitle)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmBayar"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Pembayaran"
        Me.pnlMetode.ResumeLayout(False)
        Me.pnlMetode.PerformLayout()
        Me.pnlLoading.ResumeLayout(False)
        Me.PanelLoadingBox.ResumeLayout(False)
        Me.PanelLoadingBox.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblTotalTagihan As Label
    Friend WithEvents pnlMetode As Panel
    Friend WithEvents rbSaldo As RadioButton
    Friend WithEvents lblSaldoInfo As Label
    Friend WithEvents btnBayar As Button
    Friend WithEvents btnTopUp As Button
    Friend WithEvents btnBatal As Button
    Friend WithEvents rbEWallet As RadioButton
    Friend WithEvents rbVA As RadioButton
    Friend WithEvents pnlLoading As Panel
    Friend WithEvents PanelLoadingBox As Panel
    Friend WithEvents ProgressBar1 As ProgressBar
    Friend WithEvents lblLoadingStatus As Label
    Friend WithEvents TimerLoading As Timer
End Class