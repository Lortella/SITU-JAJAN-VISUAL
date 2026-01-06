Imports MySql.Data.MySqlClient
Imports System.Globalization

Public Class frmBayarProses

    ' === DATA DARI FRM BAYAR ===
    Public IDOrtu As String
    Public NIS As String
    Public TotalTagihan As Decimal
    Public MetodePilihan As String ' "Virtual Account" atau "E-Wallet"

    ' List belanjaan kita terima disini
    Public ListPesanan As New List(Of frmBayar.ItemKeranjang)

    Dim cultureID As New CultureInfo("id-ID")
    Dim DeadlineTime As DateTime

    Private Sub frmBayarProses_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' 1. Tampilkan Total
        lblTotalBayar.Text = TotalTagihan.ToString("C0", cultureID)

        ' 2. Atur Timer 5 Menit
        DeadlineTime = DateTime.Now.AddMinutes(5)
        UpdateTimerDisplay()

        ' 3. Generate Nomor (Logic S -> 0 + PadLeft)
        Dim cleanNIS As String = NIS.ToUpper().Replace("S", "").PadLeft(4, "0"c)

        If MetodePilihan = "Virtual Account" Then
            lblKetMetode.Text = "No. Virtual Account (Mandiri):"
            lblNoVA.Text = "89000" & cleanNIS ' Contoh Kode VA
        Else
            lblKetMetode.Text = "Scan / Transfer ke E-Wallet (Admin):"
            lblNoVA.Text = "0812-9999-8888"
            lblNoVA.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        End If

        ' Reset Loading
        pnlLoading.Visible = False
        ProgressBar1.Value = 0
    End Sub

    ' Update teks timer setiap detik (bisa pakai timer terpisah, 
    ' tapi untuk simplenya kita set statis di awal saja "Bayar sebelum xx:xx")
    Private Sub UpdateTimerDisplay()
        lblDeadline.Text = "Bayar sebelum: " & DeadlineTime.ToString("HH:mm") & " WIB"
    End Sub

    ' Klik Tombol Konfirmasi
    Private Sub btnKonfirmasi_Click(sender As Object, e As EventArgs) Handles btnKonfirmasi.Click
        ' Mulai Animasi Loading
        pnlLoading.Visible = True
        pnlLoading.BringToFront()
        TimerLoading.Start()
    End Sub

    ' Logic Animasi Loading
    Private Sub TimerLoading_Tick(sender As Object, e As EventArgs) Handles TimerLoading.Tick
        Dim rnd As New Random()
        Dim increase As Integer = rnd.Next(10, 20)

        If ProgressBar1.Value + increase >= 100 Then
            ProgressBar1.Value = 100
            TimerLoading.Stop()

            ' Loading Selesai -> SIMPAN KE DATABASE
            SimpanTransaksi()
        Else
            ProgressBar1.Value += increase
        End If
    End Sub

    ' LOGIC INSERT DATABASE (Pindahkan dari frmBayar ke sini khusus VA/EWallet)
    Private Sub SimpanTransaksi()
        Try
            Using conn = DBConnection.GetConnection()
                conn.Open()

                ' Perhatikan: KITA TIDAK MEMOTONG SALDO DISINI
                ' Karena ini bayar pakai uang eksternal (VA/E-Wallet)

                ' 1. Buat Data PESANAN (Header)
                Dim cmdPesan As New MySqlCommand("INSERT INTO pesanan (Total_Pesanan, Tanggal_Pesanan, NIS) VALUES (@tot, NOW(), @nis); SELECT LAST_INSERT_ID();", conn)
                cmdPesan.Parameters.AddWithValue("@tot", TotalTagihan)
                cmdPesan.Parameters.AddWithValue("@nis", NIS)
                Dim idPesanan As Integer = Convert.ToInt32(cmdPesan.ExecuteScalar())

                ' 2. Masukkan DETAIL PESANAN & Kurangi STOK
                For Each item In ListPesanan
                    Dim subtotal As Decimal = item.Harga * item.Jumlah

                    Dim cmdDetail As New MySqlCommand("INSERT INTO detail_pesanan (Jumlah, Harga_Satuan, Subtotal, ID_Menu, ID_Pesanan) VALUES (@jml, @hrg, @sub, @idm, @idp)", conn)
                    cmdDetail.Parameters.AddWithValue("@jml", item.Jumlah)
                    cmdDetail.Parameters.AddWithValue("@hrg", item.Harga)
                    cmdDetail.Parameters.AddWithValue("@sub", subtotal)
                    cmdDetail.Parameters.AddWithValue("@idm", item.ID_Menu)
                    cmdDetail.Parameters.AddWithValue("@idp", idPesanan)
                    cmdDetail.ExecuteNonQuery()

                    ' Kurangi Stok
                    Dim cmdStok As New MySqlCommand("UPDATE menu SET Stok = Stok - @jml WHERE ID_Menu = @id", conn)
                    cmdStok.Parameters.AddWithValue("@jml", item.Jumlah)
                    cmdStok.Parameters.AddWithValue("@id", item.ID_Menu)
                    cmdStok.ExecuteNonQuery()
                Next

                ' 3. Buat TAGIHAN (Lunas)
                Dim cmdTagihan As New MySqlCommand("INSERT INTO tagihan (Tanggal_Tagihan, Total_Tagihan, Status_Pembayaran, ID_Pesanan) VALUES (NOW(), @tot, 'LUNAS', @idp); SELECT LAST_INSERT_ID();", conn)
                cmdTagihan.Parameters.AddWithValue("@tot", TotalTagihan)
                cmdTagihan.Parameters.AddWithValue("@idp", idPesanan)
                Dim idTagihan As Integer = Convert.ToInt32(cmdTagihan.ExecuteScalar())

                ' 4. Catat PEMBAYARAN
                Dim cmdBayar As New MySqlCommand("INSERT INTO pembayaran (Tanggal_Pembayaran, Metode_Pembayaran, Total_Pembayaran, Status, ID_Tagihan, ID_Ortu) VALUES (NOW(), @metode, @tot, 'BERHASIL', @idt, @ido)", conn)
                cmdBayar.Parameters.AddWithValue("@metode", MetodePilihan)
                cmdBayar.Parameters.AddWithValue("@tot", TotalTagihan)
                cmdBayar.Parameters.AddWithValue("@idt", idTagihan)
                cmdBayar.Parameters.AddWithValue("@ido", IDOrtu)
                cmdBayar.ExecuteNonQuery()

                ' 5. Catat RIWAYAT JAJAN (PENTING! Agar muncul di history)
                Dim cmdRiwayat As New MySqlCommand("INSERT INTO riwayat_transaksi (Jenis_Transaksi, Tanggal, Keterangan, Nominal, ID_Ortu) VALUES ('PEMBAYARAN', NOW(), @ket, @nom, @ido)", conn)
                cmdRiwayat.Parameters.AddWithValue("@ket", "Jajan #" & idPesanan & " (" & MetodePilihan & ")")
                cmdRiwayat.Parameters.AddWithValue("@nom", TotalTagihan)
                cmdRiwayat.Parameters.AddWithValue("@ido", IDOrtu)
                cmdRiwayat.ExecuteNonQuery()

            End Using

            ' Selesai
            MessageBox.Show("Pembayaran Terkonfirmasi!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Me.DialogResult = DialogResult.OK
            Me.Close()

        Catch ex As Exception
            pnlLoading.Visible = False
            MessageBox.Show("Gagal menyimpan transaksi: " & ex.Message)
        End Try
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class