<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMenu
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
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblRole = New System.Windows.Forms.Label()
        Me.lblNamaUser = New System.Windows.Forms.Label()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.flowMenu = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnSituJajan = New System.Windows.Forms.Button()
        Me.btnKeuangan = New System.Windows.Forms.Button()
        Me.btnAbsen = New System.Windows.Forms.Button()
        Me.btnNilai = New System.Windows.Forms.Button()
        Me.btnInfo = New System.Windows.Forms.Button()
        Me.btnKalender = New System.Windows.Forms.Button()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.lblFooter = New System.Windows.Forms.Label()
        Me.pnlHeader.SuspendLayout()
        Me.flowMenu.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        ' Kita set warna dasar dulu (nanti ditimpa gradasi di Logic)
        Me.pnlHeader.BackColor = System.Drawing.Color.RoyalBlue
        Me.pnlHeader.Controls.Add(Me.lblRole)
        Me.pnlHeader.Controls.Add(Me.lblNamaUser)
        Me.pnlHeader.Controls.Add(Me.lblTitle)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(400, 170) ' Agak ditinggikan biar lega
        Me.pnlHeader.TabIndex = 0
        '
        'lblRole
        '
        Me.lblRole.AutoSize = True
        Me.lblRole.BackColor = System.Drawing.Color.Transparent ' Supaya background gradasi terlihat
        Me.lblRole.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRole.ForeColor = System.Drawing.Color.Lavender
        Me.lblRole.Location = New System.Drawing.Point(25, 125)
        Me.lblRole.Name = "lblRole"
        Me.lblRole.Size = New System.Drawing.Size(139, 17)
        Me.lblRole.TabIndex = 2
        Me.lblRole.Text = "Siswa - Orang Tua Wali"
        '
        'lblNamaUser
        '
        Me.lblNamaUser.AutoSize = True
        Me.lblNamaUser.BackColor = System.Drawing.Color.Transparent
        Me.lblNamaUser.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNamaUser.ForeColor = System.Drawing.Color.White
        Me.lblNamaUser.Location = New System.Drawing.Point(23, 95)
        Me.lblNamaUser.Name = "lblNamaUser"
        Me.lblNamaUser.Size = New System.Drawing.Size(126, 25)
        Me.lblNamaUser.TabIndex = 1
        Me.lblNamaUser.Text = "NAMA USER"
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(120, 20)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(161, 19)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Madani School System"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'flowMenu
        '
        ' Ganti warna background container jadi agak abu biar tombol putih menonjol
        Me.flowMenu.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.flowMenu.Controls.Add(Me.btnSituJajan)
        Me.flowMenu.Controls.Add(Me.btnKeuangan)
        Me.flowMenu.Controls.Add(Me.btnAbsen)
        Me.flowMenu.Controls.Add(Me.btnNilai)
        Me.flowMenu.Controls.Add(Me.btnInfo)
        Me.flowMenu.Controls.Add(Me.btnKalender)
        Me.flowMenu.Controls.Add(Me.btnLogout)
        Me.flowMenu.Dock = System.Windows.Forms.DockStyle.Fill
        Me.flowMenu.Location = New System.Drawing.Point(0, 170)
        Me.flowMenu.Name = "flowMenu"
        Me.flowMenu.Padding = New System.Windows.Forms.Padding(25, 20, 0, 0)
        Me.flowMenu.Size = New System.Drawing.Size(400, 391)
        Me.flowMenu.TabIndex = 1
        '
        'btnSituJajan
        '
        Me.btnSituJajan.BackColor = System.Drawing.Color.White
        Me.btnSituJajan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSituJajan.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro
        Me.btnSituJajan.FlatAppearance.BorderSize = 1
        Me.btnSituJajan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.AliceBlue ' Efek Hover Biru Muda
        Me.btnSituJajan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSituJajan.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSituJajan.ForeColor = System.Drawing.Color.RoyalBlue
        Me.btnSituJajan.Location = New System.Drawing.Point(28, 23)
        Me.btnSituJajan.Margin = New System.Windows.Forms.Padding(3, 3, 20, 20)
        Me.btnSituJajan.Name = "btnSituJajan"
        Me.btnSituJajan.Size = New System.Drawing.Size(95, 95)
        Me.btnSituJajan.TabIndex = 0
        Me.btnSituJajan.Text = "🍔" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "SITU JAJAN"
        Me.btnSituJajan.UseVisualStyleBackColor = False
        '
        'btnKeuangan
        '
        Me.btnKeuangan.BackColor = System.Drawing.Color.White
        Me.btnKeuangan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnKeuangan.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro
        Me.btnKeuangan.FlatAppearance.BorderSize = 1
        Me.btnKeuangan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.AliceBlue
        Me.btnKeuangan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnKeuangan.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnKeuangan.ForeColor = System.Drawing.Color.SeaGreen
        Me.btnKeuangan.Location = New System.Drawing.Point(146, 23)
        Me.btnKeuangan.Margin = New System.Windows.Forms.Padding(3, 3, 20, 20)
        Me.btnKeuangan.Name = "btnKeuangan"
        Me.btnKeuangan.Size = New System.Drawing.Size(95, 95)
        Me.btnKeuangan.TabIndex = 6
        Me.btnKeuangan.Text = "💰" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Keuangan"
        Me.btnKeuangan.UseVisualStyleBackColor = False
        '
        'btnAbsen
        '
        Me.btnAbsen.BackColor = System.Drawing.Color.White
        Me.btnAbsen.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAbsen.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro
        Me.btnAbsen.FlatAppearance.BorderSize = 1
        Me.btnAbsen.FlatAppearance.MouseOverBackColor = System.Drawing.Color.AliceBlue
        Me.btnAbsen.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAbsen.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAbsen.ForeColor = System.Drawing.Color.DimGray
        Me.btnAbsen.Location = New System.Drawing.Point(264, 23)
        Me.btnAbsen.Margin = New System.Windows.Forms.Padding(3, 3, 20, 20)
        Me.btnAbsen.Name = "btnAbsen"
        Me.btnAbsen.Size = New System.Drawing.Size(95, 95)
        Me.btnAbsen.TabIndex = 1
        Me.btnAbsen.Text = "📅" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Absen"
        Me.btnAbsen.UseVisualStyleBackColor = False
        '
        'btnNilai
        '
        Me.btnNilai.BackColor = System.Drawing.Color.White
        Me.btnNilai.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNilai.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro
        Me.btnNilai.FlatAppearance.BorderSize = 1
        Me.btnNilai.FlatAppearance.MouseOverBackColor = System.Drawing.Color.AliceBlue
        Me.btnNilai.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNilai.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNilai.ForeColor = System.Drawing.Color.DimGray
        Me.btnNilai.Location = New System.Drawing.Point(28, 141)
        Me.btnNilai.Margin = New System.Windows.Forms.Padding(3, 3, 20, 20)
        Me.btnNilai.Name = "btnNilai"
        Me.btnNilai.Size = New System.Drawing.Size(95, 95)
        Me.btnNilai.TabIndex = 2
        Me.btnNilai.Text = "📝" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Nilai"
        Me.btnNilai.UseVisualStyleBackColor = False
        '
        'btnInfo
        '
        Me.btnInfo.BackColor = System.Drawing.Color.White
        Me.btnInfo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnInfo.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro
        Me.btnInfo.FlatAppearance.BorderSize = 1
        Me.btnInfo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.AliceBlue
        Me.btnInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnInfo.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnInfo.ForeColor = System.Drawing.Color.DimGray
        Me.btnInfo.Location = New System.Drawing.Point(146, 141)
        Me.btnInfo.Margin = New System.Windows.Forms.Padding(3, 3, 20, 20)
        Me.btnInfo.Name = "btnInfo"
        Me.btnInfo.Size = New System.Drawing.Size(95, 95)
        Me.btnInfo.TabIndex = 3
        Me.btnInfo.Text = "📢" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Informasi"
        Me.btnInfo.UseVisualStyleBackColor = False
        '
        'btnKalender
        '
        Me.btnKalender.BackColor = System.Drawing.Color.White
        Me.btnKalender.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnKalender.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro
        Me.btnKalender.FlatAppearance.BorderSize = 1
        Me.btnKalender.FlatAppearance.MouseOverBackColor = System.Drawing.Color.AliceBlue
        Me.btnKalender.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnKalender.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnKalender.ForeColor = System.Drawing.Color.DimGray
        Me.btnKalender.Location = New System.Drawing.Point(264, 141)
        Me.btnKalender.Margin = New System.Windows.Forms.Padding(3, 3, 20, 20)
        Me.btnKalender.Name = "btnKalender"
        Me.btnKalender.Size = New System.Drawing.Size(95, 95)
        Me.btnKalender.TabIndex = 4
        Me.btnKalender.Text = "🗓️" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Kalender"
        Me.btnKalender.UseVisualStyleBackColor = False
        '
        'btnLogout
        '
        Me.btnLogout.BackColor = System.Drawing.Color.White
        Me.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogout.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnLogout.FlatAppearance.BorderSize = 1
        Me.btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MistyRose
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLogout.ForeColor = System.Drawing.Color.IndianRed
        Me.btnLogout.Location = New System.Drawing.Point(28, 259)
        Me.btnLogout.Margin = New System.Windows.Forms.Padding(3, 3, 20, 20)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(95, 95)
        Me.btnLogout.TabIndex = 5
        Me.btnLogout.Text = "🚪" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "LOGOUT"
        Me.btnLogout.UseVisualStyleBackColor = False
        '
        'lblFooter
        '
        Me.lblFooter.AutoSize = True
        Me.lblFooter.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFooter.ForeColor = System.Drawing.Color.Silver
        Me.lblFooter.Location = New System.Drawing.Point(120, 530)
        Me.lblFooter.Name = "lblFooter"
        Me.lblFooter.Size = New System.Drawing.Size(155, 13)
        Me.lblFooter.TabIndex = 2
        Me.lblFooter.Text = "© 2025 Madani School System"
        '
        'frmMenu
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(400, 561)
        Me.Controls.Add(Me.lblFooter)
        Me.Controls.Add(Me.flowMenu)
        Me.Controls.Add(Me.pnlHeader)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmMenu"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Home Dashboard"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.flowMenu.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblNamaUser As System.Windows.Forms.Label
    Friend WithEvents lblRole As System.Windows.Forms.Label
    Friend WithEvents flowMenu As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnSituJajan As System.Windows.Forms.Button
    Friend WithEvents btnKeuangan As System.Windows.Forms.Button
    Friend WithEvents btnAbsen As System.Windows.Forms.Button
    Friend WithEvents btnNilai As System.Windows.Forms.Button
    Friend WithEvents btnInfo As System.Windows.Forms.Button
    Friend WithEvents btnKalender As System.Windows.Forms.Button
    Friend WithEvents btnLogout As System.Windows.Forms.Button
    Friend WithEvents lblFooter As System.Windows.Forms.Label
End Class