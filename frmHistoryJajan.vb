Imports MySql.Data.MySqlClient
Imports System.Globalization

Public Class frmHistoryJajan

    Public NIS As String
    Dim cultureID As New CultureInfo("id-ID")

    Private Sub frmHistoryJajan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadHistory()
    End Sub

    Private Sub LoadHistory()
        flowHistory.Controls.Clear()
        Try
            Using conn = DBConnection.GetConnection()
                conn.Open()

                ' QUERY JOIN HEADER & DETAIL
                ' Kita ambil data pesanan dulu (Header)
                Dim queryHeader As String = "SELECT ID_Pesanan, Tanggal_Pesanan, Total_Pesanan FROM pesanan WHERE NIS = @nis ORDER BY Tanggal_Pesanan DESC"

                Using cmd As New MySqlCommand(queryHeader, conn)
                    cmd.Parameters.AddWithValue("@nis", NIS)
                    Dim reader As MySqlDataReader = cmd.ExecuteReader()

                    Dim listHeader As New List(Of Dictionary(Of String, Object))

                    ' Simpan dulu ke list agar koneksi reader tidak konflik saat ambil detail
                    While reader.Read()
                        Dim data As New Dictionary(Of String, Object)
                        data("ID") = reader("ID_Pesanan")
                        data("Tanggal") = Convert.ToDateTime(reader("Tanggal_Pesanan"))
                        data("Total") = Convert.ToDecimal(reader("Total_Pesanan"))
                        listHeader.Add(data)
                    End While
                    reader.Close()

                    ' Loop setiap pesanan untuk ditampilkan
                    For Each header In listHeader
                        BuatKartuHistory(header, conn)
                    Next

                    If listHeader.Count = 0 Then
                        Dim lblEmpty As New Label With {
                           .Text = "Belum ada riwayat jajan.",
                           .AutoSize = True,
                           .Font = New Font("Segoe UI", 10, FontStyle.Italic),
                           .ForeColor = Color.Gray,
                           .Padding = New Padding(20)
                       }
                        flowHistory.Controls.Add(lblEmpty)
                    End If

                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat history: " & ex.Message)
        End Try
    End Sub

    Private Sub BuatKartuHistory(header As Dictionary(Of String, Object), conn As MySqlConnection)
        ' 1. Ambil Detail Item untuk pesanan ini
        Dim detailText As String = ""
        Dim queryDetail As String = "SELECT m.Nama_Menu, d.Jumlah, d.Harga_Satuan FROM detail_pesanan d JOIN menu m ON d.ID_Menu = m.ID_Menu WHERE d.ID_Pesanan = @idp"

        Using cmdDetail As New MySqlCommand(queryDetail, conn)
            cmdDetail.Parameters.AddWithValue("@idp", header("ID"))
            Dim rdrDetail As MySqlDataReader = cmdDetail.ExecuteReader()

            While rdrDetail.Read()
                Dim nama As String = rdrDetail("Nama_Menu").ToString()
                Dim qty As Integer = rdrDetail("Jumlah")
                Dim harga As Decimal = rdrDetail("Harga_Satuan")

                ' Format: • 2x Nasi Goreng (@Rp 15.000)
                detailText &= "• " & qty & "x " & nama & " (@" & harga.ToString("N0") & ")" & vbCrLf
            End While
            rdrDetail.Close()
        End Using

        ' 2. Buat UI Panel Kartu
        Dim pnlCard As New Panel
        pnlCard.Width = flowHistory.Width - 40 ' Lebar menyesuaikan FlowPanel dikurangi scrollbar
        pnlCard.BackColor = Color.White
        pnlCard.Margin = New Padding(0, 0, 0, 15)
        pnlCard.Padding = New Padding(10)

        ' Tanggal (Kiri Atas)
        Dim lblTgl As New Label
        lblTgl.Text = CType(header("Tanggal"), DateTime).ToString("dd MMM yyyy, HH:mm")
        lblTgl.Font = New Font("Segoe UI", 9, FontStyle.Regular)
        lblTgl.ForeColor = Color.Gray
        lblTgl.Location = New Point(10, 10)
        lblTgl.AutoSize = True

        ' Total Bayar (Kanan Atas)
        Dim lblTotal As New Label
        lblTotal.Text = CType(header("Total"), Decimal).ToString("C0", cultureID)
        lblTotal.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblTotal.ForeColor = Color.SeaGreen
        ' Logic agar selalu rata kanan
        lblTotal.AutoSize = True
        lblTotal.Location = New Point(pnlCard.Width - 100, 10)
        lblTotal.TextAlign = ContentAlignment.TopRight

        ' Garis Pemisah
        Dim lblLine As New Label
        lblLine.Text = StrDup(60, "-") ' Membuat garis putus-putus otomatis
        lblLine.ForeColor = Color.LightGray
        lblLine.Location = New Point(10, 35)
        lblLine.AutoSize = True
        lblLine.MaximumSize = New Size(pnlCard.Width - 20, 20) ' Agar garis tidak keluar batas

        ' Detail Item (INI YANG PENTING)
        Dim lblItems As New Label
        lblItems.Text = detailText
        lblItems.Font = New Font("Consolas", 9, FontStyle.Regular)
        lblItems.ForeColor = Color.DimGray
        lblItems.Location = New Point(10, 55)

        ' --- LOGIC AUTO EXPAND ---
        lblItems.AutoSize = True
        ' Paksa text turun ke bawah jika mentok kanan (Word Wrap)
        lblItems.MaximumSize = New Size(pnlCard.Width - 20, 0)
        ' -------------------------

        ' Masukkan kontrol dulu ke panel agar ukurannya terhitung
        pnlCard.Controls.Add(lblTgl)
        pnlCard.Controls.Add(lblTotal)
        pnlCard.Controls.Add(lblLine)
        pnlCard.Controls.Add(lblItems)

        ' --- UPDATE TINGGI PANEL SESUAI KONTEN ---
        ' Tinggi panel = Posisi Y LabelItem + Tinggi LabelItem + Padding Bawah (20)
        pnlCard.Height = lblItems.Location.Y + lblItems.Height + 20
        ' -----------------------------------------

        flowHistory.Controls.Add(pnlCard)

        ' Sedikit trik agar label Harga pas di kanan setelah panel dibuat
        lblTotal.Location = New Point(pnlCard.Width - lblTotal.Width - 15, 10)
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

End Class