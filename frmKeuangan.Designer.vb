<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmKeuangan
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.pnlSaldo = New System.Windows.Forms.Panel()
        Me.btnTopUp = New System.Windows.Forms.Button()
        Me.lblSaldoVal = New System.Windows.Forms.Label()
        Me.lblSaldoTitle = New System.Windows.Forms.Label()
        Me.pnlHistory = New System.Windows.Forms.Panel()
        Me.dgvHistory = New System.Windows.Forms.DataGridView()
        Me.lblHistoryTitle = New System.Windows.Forms.Label()
        Me.pnlHeader.SuspendLayout()
        Me.pnlSaldo.SuspendLayout()
        Me.pnlHistory.SuspendLayout()
        CType(Me.dgvHistory, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.White
        Me.pnlHeader.Controls.Add(Me.btnBack)
        Me.pnlHeader.Controls.Add(Me.lblTitle)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Margin = New System.Windows.Forms.Padding(4)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(533, 74)
        Me.pnlHeader.TabIndex = 0
        '
        'btnBack
        '
        Me.btnBack.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBack.FlatAppearance.BorderSize = 0
        Me.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBack.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBack.ForeColor = System.Drawing.Color.DimGray
        Me.btnBack.Location = New System.Drawing.Point(7, 12)
        Me.btnBack.Margin = New System.Windows.Forms.Padding(4)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(53, 49)
        Me.btnBack.TabIndex = 1
        Me.btnBack.Text = "<"
        Me.btnBack.UseVisualStyleBackColor = True
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.DimGray
        Me.lblTitle.Location = New System.Drawing.Point(68, 25)
        Me.lblTitle.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(186, 28)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Keuangan Sekolah"
        '
        'pnlSaldo
        '
        Me.pnlSaldo.BackColor = System.Drawing.Color.RoyalBlue
        Me.pnlSaldo.Controls.Add(Me.btnTopUp)
        Me.pnlSaldo.Controls.Add(Me.lblSaldoVal)
        Me.pnlSaldo.Controls.Add(Me.lblSaldoTitle)
        Me.pnlSaldo.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlSaldo.Location = New System.Drawing.Point(0, 74)
        Me.pnlSaldo.Margin = New System.Windows.Forms.Padding(4)
        Me.pnlSaldo.Name = "pnlSaldo"
        Me.pnlSaldo.Size = New System.Drawing.Size(533, 222)
        Me.pnlSaldo.TabIndex = 1
        '
        'btnTopUp
        '
        Me.btnTopUp.BackColor = System.Drawing.Color.White
        Me.btnTopUp.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTopUp.FlatAppearance.BorderSize = 0
        Me.btnTopUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTopUp.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTopUp.ForeColor = System.Drawing.Color.RoyalBlue
        Me.btnTopUp.Location = New System.Drawing.Point(33, 142)
        Me.btnTopUp.Margin = New System.Windows.Forms.Padding(4)
        Me.btnTopUp.Name = "btnTopUp"
        Me.btnTopUp.Size = New System.Drawing.Size(160, 49)
        Me.btnTopUp.TabIndex = 2
        Me.btnTopUp.Text = "+ ISI SALDO"
        Me.btnTopUp.UseVisualStyleBackColor = False
        '
        'lblSaldoVal
        '
        Me.lblSaldoVal.AutoSize = True
        Me.lblSaldoVal.BackColor = System.Drawing.Color.Transparent
        Me.lblSaldoVal.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSaldoVal.ForeColor = System.Drawing.Color.White
        Me.lblSaldoVal.Location = New System.Drawing.Point(23, 68)
        Me.lblSaldoVal.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblSaldoVal.Name = "lblSaldoVal"
        Me.lblSaldoVal.Size = New System.Drawing.Size(108, 54)
        Me.lblSaldoVal.TabIndex = 1
        Me.lblSaldoVal.Text = "Rp 0"
        '
        'lblSaldoTitle
        '
        Me.lblSaldoTitle.AutoSize = True
        Me.lblSaldoTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblSaldoTitle.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSaldoTitle.ForeColor = System.Drawing.Color.Lavender
        Me.lblSaldoTitle.Location = New System.Drawing.Point(29, 34)
        Me.lblSaldoTitle.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblSaldoTitle.Name = "lblSaldoTitle"
        Me.lblSaldoTitle.Size = New System.Drawing.Size(132, 23)
        Me.lblSaldoTitle.TabIndex = 0
        Me.lblSaldoTitle.Text = "Total Saldo Aktif"
        '
        'pnlHistory
        '
        Me.pnlHistory.BackColor = System.Drawing.Color.White
        Me.pnlHistory.Controls.Add(Me.dgvHistory)
        Me.pnlHistory.Controls.Add(Me.lblHistoryTitle)
        Me.pnlHistory.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlHistory.Location = New System.Drawing.Point(0, 296)
        Me.pnlHistory.Margin = New System.Windows.Forms.Padding(4)
        Me.pnlHistory.Name = "pnlHistory"
        Me.pnlHistory.Padding = New System.Windows.Forms.Padding(27, 25, 27, 25)
        Me.pnlHistory.Size = New System.Drawing.Size(533, 394)
        Me.pnlHistory.TabIndex = 2
        '
        'dgvHistory
        '
        Me.dgvHistory.AllowUserToAddRows = False
        Me.dgvHistory.AllowUserToDeleteRows = False
        Me.dgvHistory.AllowUserToResizeColumns = False
        Me.dgvHistory.AllowUserToResizeRows = False
        Me.dgvHistory.BackgroundColor = System.Drawing.Color.White
        Me.dgvHistory.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvHistory.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvHistory.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Gray
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.White
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Gray
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvHistory.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvHistory.ColumnHeadersHeight = 30
        Me.dgvHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.AliceBlue
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvHistory.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvHistory.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvHistory.EnableHeadersVisualStyles = False
        Me.dgvHistory.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgvHistory.Location = New System.Drawing.Point(27, 62)
        Me.dgvHistory.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvHistory.MultiSelect = False
        Me.dgvHistory.Name = "dgvHistory"
        Me.dgvHistory.ReadOnly = True
        Me.dgvHistory.RowHeadersVisible = False
        Me.dgvHistory.RowHeadersWidth = 51
        Me.dgvHistory.RowTemplate.Height = 40
        Me.dgvHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvHistory.Size = New System.Drawing.Size(479, 307)
        Me.dgvHistory.TabIndex = 1
        '
        'lblHistoryTitle
        '
        Me.lblHistoryTitle.AutoSize = True
        Me.lblHistoryTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblHistoryTitle.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHistoryTitle.ForeColor = System.Drawing.Color.DimGray
        Me.lblHistoryTitle.Location = New System.Drawing.Point(27, 25)
        Me.lblHistoryTitle.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblHistoryTitle.Name = "lblHistoryTitle"
        Me.lblHistoryTitle.Padding = New System.Windows.Forms.Padding(0, 0, 0, 12)
        Me.lblHistoryTitle.Size = New System.Drawing.Size(222, 37)
        Me.lblHistoryTitle.TabIndex = 0
        Me.lblHistoryTitle.Text = "Riwayat Pesanan / Jajan"
        '
        'frmKeuangan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(533, 690)
        Me.Controls.Add(Me.pnlHistory)
        Me.Controls.Add(Me.pnlSaldo)
        Me.Controls.Add(Me.pnlHeader)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "frmKeuangan"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Keuangan"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlSaldo.ResumeLayout(False)
        Me.pnlSaldo.PerformLayout()
        Me.pnlHistory.ResumeLayout(False)
        Me.pnlHistory.PerformLayout()
        CType(Me.dgvHistory, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents btnBack As System.Windows.Forms.Button
    Friend WithEvents pnlSaldo As System.Windows.Forms.Panel
    Friend WithEvents lblSaldoTitle As System.Windows.Forms.Label
    Friend WithEvents lblSaldoVal As System.Windows.Forms.Label
    Friend WithEvents btnTopUp As System.Windows.Forms.Button
    Friend WithEvents pnlHistory As System.Windows.Forms.Panel
    Friend WithEvents lblHistoryTitle As System.Windows.Forms.Label
    Friend WithEvents dgvHistory As System.Windows.Forms.DataGridView
End Class