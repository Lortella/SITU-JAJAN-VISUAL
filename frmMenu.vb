Imports MySql.Data.MySqlClient
Imports System.Drawing.Drawing2D

Public Class frmMenu

    ' Data sesi pengguna (Diterima dari frmLogin)
    Public CurrentNIS As String
    Public CurrentIDOrtu As String
    Public NamaSiswa As String
    Public NamaOrtu As String

    ' Inisialisasi tampilan
    Private Sub frmMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblNamaUser.Text = NamaSiswa & " - " & NamaOrtu
    End Sub

    ' Efek visual gradasi pada header
    Private Sub pnlHeader_Paint(sender As Object, e As PaintEventArgs) Handles pnlHeader.Paint
        Using brush As New LinearGradientBrush(Me.pnlHeader.ClientRectangle,
                                               Color.RoyalBlue,
                                               Color.DeepSkyBlue,
                                               LinearGradientMode.ForwardDiagonal)
            e.Graphics.FillRectangle(brush, Me.pnlHeader.ClientRectangle)
        End Using
    End Sub

    ' Navigasi ke menu pemesanan (SITU JAJAN)
    Private Sub btnSituJajan_Click(sender As Object, e As EventArgs) Handles btnSituJajan.Click
        Dim formPesan As New frmPesan()

        ' Oper Data Sesi ke Form Pesan
        formPesan.IDOrtu = CurrentIDOrtu
        formPesan.NIS = CurrentNIS

        Me.Hide()
        formPesan.ShowDialog()
        Me.Show()
    End Sub

    ' Navigasi ke menu keuangan
    Private Sub btnKeuangan_Click(sender As Object, e As EventArgs) Handles btnKeuangan.Click
        Dim formFinance As New frmKeuangan()

        ' Oper Data Sesi ke Form Keuangan
        formFinance.IDOrtu = CurrentIDOrtu
        formFinance.NIS = CurrentNIS

        Me.Hide()
        formFinance.ShowDialog()
        Me.Show()
    End Sub

    ' === TOMBOL FITUR DUMMY (BELUM TERSEDIA) ===
    Private Sub btnAbsen_Click(sender As Object, e As EventArgs) Handles btnAbsen.Click
        MsgBox("Fitur Absensi belum tersedia.", MsgBoxStyle.Information, "Info")
    End Sub

    Private Sub btnNilai_Click(sender As Object, e As EventArgs) Handles btnNilai.Click
        MsgBox("Fitur Nilai Akademik belum tersedia.", MsgBoxStyle.Information, "Info")
    End Sub

    Private Sub btnInfo_Click(sender As Object, e As EventArgs) Handles btnInfo.Click
        MsgBox("Fitur Informasi Sekolah belum tersedia.", MsgBoxStyle.Information, "Info")
    End Sub

    Private Sub btnKalender_Click(sender As Object, e As EventArgs) Handles btnKalender.Click
        MsgBox("Fitur Kalender Akademik belum tersedia.", MsgBoxStyle.Information, "Info")
    End Sub

    ' === LOGIKA LOGOUT ===
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim tanya = MsgBox("Yakin ingin logout?", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Logout")
        If tanya = MsgBoxResult.Yes Then
            ' Cukup Close saja. 
            ' Karena frmLogin sedang menunggu (ShowDialog), 
            ' dia akan otomatis muncul lagi saat form ini ditutup.
            Me.Close()
        End If
    End Sub

End Class