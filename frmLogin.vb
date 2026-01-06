Imports MySql.Data.MySqlClient
Imports System.Drawing.Drawing2D

Public Class frmLogin

    ' Setup Tampilan Awal
    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtNIS.Focus()
        pbLoading.Visible = False
        lblStatus.Visible = False

        ' Bikin kartu rounded (melengkung)
        Dim path As New GraphicsPath()
        Dim rad As Integer = 20
        Dim rect As Rectangle = pnlCard.ClientRectangle
        path.AddArc(rect.X, rect.Y, rad, rad, 180, 90)
        path.AddArc(rect.Right - rad, rect.Y, rad, rad, 270, 90)
        path.AddArc(rect.Right - rad, rect.Bottom - rad, rad, rad, 0, 90)
        path.AddArc(rect.X, rect.Bottom - rad, rad, rad, 90, 90)
        path.CloseFigure()
        pnlCard.Region = New Region(path)
    End Sub

    ' Efek Gradasi Header
    Private Sub pnlHeader_Paint(sender As Object, e As PaintEventArgs) Handles pnlHeader.Paint
        Using brush As New LinearGradientBrush(Me.pnlHeader.ClientRectangle, Color.RoyalBlue, Color.DeepSkyBlue, LinearGradientMode.ForwardDiagonal)
            e.Graphics.FillRectangle(brush, Me.pnlHeader.ClientRectangle)
        End Using
    End Sub

    ' Efek Gradasi Tombol
    Private Sub btnLogin_Paint(sender As Object, e As PaintEventArgs) Handles btnLogin.Paint
        Dim rect As Rectangle = btnLogin.ClientRectangle
        Using brush As New LinearGradientBrush(rect, Color.RoyalBlue, Color.CornflowerBlue, LinearGradientMode.Horizontal)
            e.Graphics.FillRectangle(brush, rect)
        End Using
        Dim textFormat As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
        e.Graphics.DrawString("LOGIN", btnLogin.Font, Brushes.White, rect, textFormat)
    End Sub

    ' === LOGIKA LOGIN UTAMA ===
    Private Async Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        ' 1. Validasi Input Kosong
        If txtNIS.Text.Trim = "" Or txtPass.Text.Trim = "" Then
            lblStatus.Text = "NIS dan Password wajib diisi!"
            lblStatus.ForeColor = Color.Red
            lblStatus.Visible = True
            Return
        End If

        ' 2. Animasi Loading
        btnLogin.Visible = False
        pbLoading.Visible = True
        lblStatus.Visible = True
        lblStatus.Text = "Sedang memproses..."
        lblStatus.ForeColor = Color.DimGray

        Await Task.Delay(1000) ' Delay biar loading kelihatan

        Try
            ' 3. Koneksi ke Database (Pakai Module DBConnection)
            Using conn = DBConnection.GetConnection()
                conn.Open()

                ' === PERBAIKAN QUERY (PENTING!) ===
                ' Karena tabel Saldo pisah, kita harus JOIN ke tabel saldo (SL)
                ' O = Orang Tua, S = Siswa, SL = Saldo
                Dim query As String = "SELECT O.ID_Ortu, O.Nama AS Nama_Ortu, S.Nama AS Nama_Siswa, SL.Saldo " &
                                      "FROM orang_tua O " &
                                      "JOIN siswa S ON O.ID_Ortu = S.ID_Ortu " &
                                      "LEFT JOIN saldo SL ON O.ID_Ortu = SL.ID_Ortu " &
                                      "WHERE S.NIS = @nis AND O.Password = @pass"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@nis", txtNIS.Text)
                    cmd.Parameters.AddWithValue("@pass", txtPass.Text)

                    Dim reader As MySqlDataReader = cmd.ExecuteReader()

                    If reader.HasRows Then
                        reader.Read()

                        ' 4. Ambil Data Hasil Query
                        Dim idOrtu As String = reader("ID_Ortu").ToString()
                        Dim namaOrtu As String = reader("Nama_Ortu").ToString()
                        Dim namaSiswa As String = reader("Nama_Siswa").ToString()

                        ' Cek kalau saldo null (pengguna baru), anggap 0
                        Dim saldo As String = If(IsDBNull(reader("Saldo")), "0", reader("Saldo").ToString())

                        ' 5. Login Sukses
                        lblStatus.Text = "Login Berhasil! Mengalihkan..."
                        lblStatus.ForeColor = Color.SeaGreen
                        pbLoading.Visible = False

                        Await Task.Delay(500)

                        ' Pindah ke Menu Utama
                        Dim menuForm As New frmMenu()
                        menuForm.NamaSiswa = namaSiswa
                        menuForm.NamaOrtu = namaOrtu
                        menuForm.CurrentNIS = txtNIS.Text
                        menuForm.CurrentIDOrtu = idOrtu

                        Me.Hide()
                        menuForm.ShowDialog()

                        ' Reset saat Logout
                        Me.Show()
                        btnLogin.Visible = True
                        lblStatus.Visible = False
                        txtPass.Clear()
                        txtNIS.Focus()
                    Else
                        ' 6. Login Gagal (Password Salah)
                        lblStatus.Text = "NIS atau Password Salah!"
                        lblStatus.ForeColor = Color.Red
                        btnLogin.Visible = True
                        pbLoading.Visible = False
                    End If
                End Using
            End Using

        Catch ex As Exception
            ' 7. Error Sistem (Misal DB mati)
            lblStatus.Text = "Error: " & ex.Message
            lblStatus.ForeColor = Color.Red
            btnLogin.Visible = True
            pbLoading.Visible = False
        End Try
    End Sub

    Private Sub lblExit_Click(sender As Object, e As EventArgs) Handles lblExit.Click
        Application.Exit()
    End Sub

End Class