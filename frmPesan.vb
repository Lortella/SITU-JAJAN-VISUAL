Imports MySql.Data.MySqlClient
Imports System.Drawing.Drawing2D
Imports System.Globalization

Public Class frmPesan

    ' === DATA SESI USER (Diterima dari frmMenu) ===
    Public IDOrtu As String
    Public NIS As String

    ' === KONFIGURASI ===
    Dim cultureID As New CultureInfo("id-ID")
    Dim TotalHarga As Decimal = 0

    ' Struktur Data Keranjang
    Private Structure ItemKeranjang
        Dim ID_Menu As Integer
        Dim Nama As String
        Dim Harga As Decimal
        Dim Jumlah As Integer
    End Structure

    ' List untuk menampung belanjaan sementara
    Private ListBelanja As New List(Of ItemKeranjang)

    ' === SAAT FORM DIBUKA ===
    Private Sub frmPesan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadMenuFromDB()
    End Sub

    ' Efek Gradasi Header
    Private Sub pnlHeader_Paint(sender As Object, e As PaintEventArgs) Handles pnlHeader.Paint
        Using brush As New LinearGradientBrush(Me.pnlHeader.ClientRectangle,
                                               Color.RoyalBlue,
                                               Color.DeepSkyBlue,
                                               LinearGradientMode.ForwardDiagonal)
            e.Graphics.FillRectangle(brush, Me.pnlHeader.ClientRectangle)
        End Using
    End Sub

    ' === LOAD MENU DARI DATABASE ===
    Private Sub LoadMenuFromDB()
        flowMenu.Controls.Clear()
        Try
            ' PANGGIL KONEKSI DARI MODULE (Lebih Aman & Rapi)
            Using conn = DBConnection.GetConnection()
                conn.Open()
                Dim query As String = "SELECT * FROM menu WHERE Stok > 0"
                Using cmd As New MySqlCommand(query, conn)
                    Dim reader As MySqlDataReader = cmd.ExecuteReader()

                    While reader.Read()
                        ' 1. Ambil Data
                        Dim id As Integer = reader("ID_Menu")
                        Dim nama As String = reader("Nama_Menu").ToString()
                        Dim harga As Decimal = reader("Harga")

                        ' 2. Buat UI Panel Kartu
                        Dim pnlItem As New Panel
                        pnlItem.Size = New Size(375, 110)
                        pnlItem.BackColor = Color.White
                        pnlItem.Margin = New Padding(0, 0, 0, 15)

                        ' Icon
                        Dim lblIcon As New Label
                        lblIcon.Text = GetIconMakanan(nama)
                        lblIcon.Font = New Font("Segoe UI Emoji", 32)
                        lblIcon.Location = New Point(10, 20)
                        lblIcon.AutoSize = True

                        ' Nama Makanan
                        Dim lblNama As New Label
                        lblNama.Text = nama
                        lblNama.Font = New Font("Segoe UI", 11, FontStyle.Bold)
                        lblNama.ForeColor = Color.FromArgb(64, 64, 64)
                        lblNama.Location = New Point(90, 15)
                        lblNama.Size = New Size(170, 50)
                        lblNama.TextAlign = ContentAlignment.TopLeft
                        lblNama.AutoEllipsis = True

                        ' Harga
                        Dim lblHarga As New Label
                        lblHarga.Text = harga.ToString("C0", cultureID)
                        lblHarga.Font = New Font("Segoe UI", 10, FontStyle.Regular)
                        lblHarga.ForeColor = Color.RoyalBlue
                        lblHarga.Location = New Point(90, 65)
                        lblHarga.AutoSize = True

                        ' === KONTROL JUMLAH ===
                        Dim lblQty As New Label
                        lblQty.Text = "0"
                        lblQty.Font = New Font("Segoe UI", 12, FontStyle.Bold)
                        lblQty.TextAlign = ContentAlignment.MiddleCenter
                        lblQty.Location = New Point(310, 40)
                        lblQty.Size = New Size(30, 30)
                        lblQty.Tag = id

                        Dim btnMin As New Button
                        btnMin.Text = "-"
                        btnMin.Size = New Size(30, 30)
                        btnMin.Location = New Point(275, 40)
                        btnMin.FlatStyle = FlatStyle.Flat
                        btnMin.FlatAppearance.BorderSize = 0
                        btnMin.BackColor = Color.WhiteSmoke
                        btnMin.ForeColor = Color.Red
                        btnMin.Cursor = Cursors.Hand
                        btnMin.Tag = New Object() {id, lblQty, harga, nama}
                        AddHandler btnMin.Click, AddressOf KurangJumlah

                        Dim btnPlus As New Button
                        btnPlus.Text = "+"
                        btnPlus.Size = New Size(30, 30)
                        btnPlus.Location = New Point(345, 40)
                        btnPlus.FlatStyle = FlatStyle.Flat
                        btnPlus.FlatAppearance.BorderSize = 0
                        btnPlus.BackColor = Color.AliceBlue
                        btnPlus.ForeColor = Color.Green
                        btnPlus.Cursor = Cursors.Hand
                        btnPlus.Tag = New Object() {id, lblQty, harga, nama}
                        AddHandler btnPlus.Click, AddressOf TambahJumlah

                        pnlItem.Controls.Add(lblIcon)
                        pnlItem.Controls.Add(lblNama)
                        pnlItem.Controls.Add(lblHarga)
                        pnlItem.Controls.Add(btnMin)
                        pnlItem.Controls.Add(lblQty)
                        pnlItem.Controls.Add(btnPlus)

                        flowMenu.Controls.Add(pnlItem)
                    End While
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat menu: " & ex.Message)
        End Try
    End Sub

    ' === LOGIC TOMBOL TAMBAH (+) ===
    Private Sub TambahJumlah(sender As Object, e As EventArgs)
        Dim btn As Button = CType(sender, Button)
        Dim data As Object() = CType(btn.Tag, Object())

        Dim id As Integer = CInt(data(0))
        Dim lblQty As Label = CType(data(1), Label)
        Dim harga As Decimal = CDec(data(2))
        Dim nama As String = CStr(data(3))

        Dim qty As Integer = CInt(lblQty.Text)
        qty += 1
        lblQty.Text = qty.ToString()
        UpdateKeranjang(id, nama, harga, qty)
    End Sub

    ' === LOGIC TOMBOL KURANG (-) ===
    Private Sub KurangJumlah(sender As Object, e As EventArgs)
        Dim btn As Button = CType(sender, Button)
        Dim data As Object() = CType(btn.Tag, Object())
        Dim id As Integer = CInt(data(0))
        Dim lblQty As Label = CType(data(1), Label)
        Dim harga As Decimal = CDec(data(2))
        Dim nama As String = CStr(data(3))

        Dim qty As Integer = CInt(lblQty.Text)
        If qty > 0 Then
            qty -= 1
            lblQty.Text = qty.ToString()
            UpdateKeranjang(id, nama, harga, qty)
        End If
    End Sub

    ' === UPDATE DATA KERANJANG ===
    Private Sub UpdateKeranjang(id As Integer, nama As String, harga As Decimal, qtyBaru As Integer)
        Dim indexKetemu As Integer = -1
        For i As Integer = 0 To ListBelanja.Count - 1
            If ListBelanja(i).ID_Menu = id Then
                indexKetemu = i
                Exit For
            End If
        Next

        If qtyBaru > 0 Then
            If indexKetemu > -1 Then
                Dim item = ListBelanja(indexKetemu)
                item.Jumlah = qtyBaru
                ListBelanja(indexKetemu) = item
            Else
                Dim itemBaru As New ItemKeranjang With {.ID_Menu = id, .Nama = nama, .Harga = harga, .Jumlah = qtyBaru}
                ListBelanja.Add(itemBaru)
            End If
        Else
            If indexKetemu > -1 Then ListBelanja.RemoveAt(indexKetemu)
        End If
        HitungTotal()
    End Sub

    Private Sub HitungTotal()
        TotalHarga = 0
        For Each item In ListBelanja
            TotalHarga += (item.Harga * item.Jumlah)
        Next
        lblTotal.Text = TotalHarga.ToString("C0", cultureID)
    End Sub

    ' Icon Otomatis
    Private Function GetIconMakanan(nama As String) As String
        nama = nama.ToLower()
        If nama.Contains("nasi") Or nama.Contains("ayam") Or nama.Contains("bebek") Then Return "🍛"
        If nama.Contains("mie") Or nama.Contains("bakso") Or nama.Contains("soto") Then Return "🍜"
        If nama.Contains("roti") Or nama.Contains("bakar") Then Return "🍞"
        If nama.Contains("es") Or nama.Contains("jus") Or nama.Contains("teh") Then Return "🥤"
        If nama.Contains("kopi") Then Return "☕"
        If nama.Contains("snack") Or nama.Contains("keripik") Then Return "🍟"
        Return "🍽️"
    End Function

    ' === TOMBOL BAYAR SEKARANG (Diarahkan ke Form Bayar) ===
    Private Sub btnCheckout_Click(sender As Object, e As EventArgs) Handles btnCheckout.Click
        If TotalHarga = 0 Then
            MessageBox.Show("Keranjang masih kosong!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' 1. Buka Form Bayar (Pop-up)
        Dim bayarForm As New frmBayar()

        ' 2. Kirim Data Penting ke Form Bayar
        bayarForm.IDOrtu = IDOrtu
        bayarForm.NIS = NIS
        bayarForm.TotalTagihan = TotalHarga

        ' 3. Kirim Isi Keranjang
        ' Kita perlu konversi ListBelanja (frmPesan) ke ListPesanan (frmBayar)
        For Each item In ListBelanja
            Dim itemBaru As New frmBayar.ItemKeranjang
            itemBaru.ID_Menu = item.ID_Menu
            itemBaru.Nama = item.Nama
            itemBaru.Harga = item.Harga
            itemBaru.Jumlah = item.Jumlah
            bayarForm.ListPesanan.Add(itemBaru)
        Next

        ' 4. Tampilkan Form Bayar
        ' Jika user sukses bayar (DialogResult.OK), baru kita reset form ini
        If bayarForm.ShowDialog() = DialogResult.OK Then
            ListBelanja.Clear()
            TotalHarga = 0
            lblTotal.Text = "Rp 0"
            Me.Close() ' Tutup form pesan, kembali ke menu utama
        End If
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
    End Sub

    Private Sub btnHistory_Click(sender As Object, e As EventArgs) Handles btnHistory.Click
        Dim frm As New frmHistoryJajan()
        frm.NIS = Me.NIS ' Kirim NIS untuk filter history
        frm.ShowDialog()
    End Sub

End Class