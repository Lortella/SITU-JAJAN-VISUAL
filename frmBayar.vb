Imports MySql.Data.MySqlClient
Imports System.Globalization

Public Class frmBayar

    ' === DATA YANG DITERIMA DARI FORM PESAN ===
    Public IDOrtu As String
    Public NIS As String
    Public TotalTagihan As Decimal

    Public Structure ItemKeranjang
        Dim ID_Menu As Integer
        Dim Nama As String
        Dim Harga As Decimal
        Dim Jumlah As Integer
    End Structure

    Public ListPesanan As New List(Of ItemKeranjang)

    ' === KONFIGURASI ===
    Dim cultureID As New CultureInfo("id-ID")
    Dim SaldoUser As Decimal = 0

    ' Saat Form Dibuka
    Private Sub frmBayar_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblTotalTagihan.Text = TotalTagihan.ToString("C0", cultureID)
        pnlLoading.Visible = False
        ProgressBar1.Minimum = 0
        ProgressBar1.Maximum = 100
        ProgressBar1.Value = 0
        CekSaldo()
    End Sub

    ' Cek Saldo dari DB
    Private Sub CekSaldo()
        Try
            Using conn = DBConnection.GetConnection()
                conn.Open()
                Dim cmd As New MySqlCommand("SELECT Saldo FROM saldo WHERE ID_Ortu=" & IDOrtu, conn)
                Dim result = cmd.ExecuteScalar()

                If result IsNot Nothing Then
                    SaldoUser = Convert.ToDecimal(result)
                Else
                    SaldoUser = 0
                End If

                lblSaldoInfo.Text = "(Sisa Saldo: " & SaldoUser.ToString("C0", cultureID) & ")"
                AturTombolBayar()
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal cek saldo: " & ex.Message)
        End Try
    End Sub

    ' Logika Tombol Berdasarkan Metode
    Private Sub AturTombolBayar()
        If rbSaldo.Checked Then
            ' Jika pakai SALDO, wajib cek kecukupan
            If SaldoUser < TotalTagihan Then
                btnBayar.Visible = False
                btnTopUp.Visible = True
                lblSaldoInfo.ForeColor = Color.Red
            Else
                btnBayar.Visible = True
                btnTopUp.Visible = False
                lblSaldoInfo.ForeColor = Color.Green
            End If
        Else
            ' Jika pakai VA atau E-Wallet, tombol BAYAR selalu aktif
            ' Karena uangnya dari Bank/E-Wallet user, tidak mengurangi saldo aplikasi
            btnBayar.Visible = True
            btnTopUp.Visible = False
            lblSaldoInfo.ForeColor = Color.Gray
        End If
    End Sub

    ' Event saat ganti metode
    Private Sub rbSaldo_CheckedChanged(sender As Object, e As EventArgs) Handles rbSaldo.CheckedChanged
        AturTombolBayar()
    End Sub
    Private Sub rbVA_CheckedChanged(sender As Object, e As EventArgs) Handles rbVA.CheckedChanged
        AturTombolBayar()
    End Sub
    Private Sub rbEWallet_CheckedChanged(sender As Object, e As EventArgs) Handles rbEWallet.CheckedChanged
        AturTombolBayar()
    End Sub

    ' === KLIK BAYAR -> MULAI LOADING ===
    ' === UPDATE LOGIC TOMBOL BAYAR ===
    Private Sub btnBayar_Click(sender As Object, e As EventArgs) Handles btnBayar.Click

        ' KASUS 1: BAYAR PAKAI SALDO APLIKASI
        If rbSaldo.Checked Then
            ' Logic Lama (Langsung Potong Saldo & Simpan DB)
            ' --- Copy Logic Database Saldo yg sebelumnya disini ---
            ' --- Atau gunakan kode di bawah ini yg sudah saya rapikan untuk Saldo saja ---
            ProsesBayarSaldo()

            ' KASUS 2: BAYAR PAKAI VA ATAU E-WALLET
        Else
            ' Buka Form Proses Baru
            Dim frm As New frmBayarProses()

            ' Kirim Data Penting
            frm.IDOrtu = Me.IDOrtu
            frm.NIS = Me.NIS
            frm.TotalTagihan = Me.TotalTagihan
            frm.ListPesanan = Me.ListPesanan ' Kirim list barang belanjaan

            If rbVA.Checked Then
                frm.MetodePilihan = "Virtual Account"
            Else
                frm.MetodePilihan = "E-Wallet"
            End If

            ' Tampilkan
            If frm.ShowDialog() = DialogResult.OK Then
                ' Jika di form sebelah sukses bayar, maka disini juga tutup
                Me.DialogResult = DialogResult.OK
                Me.Close()
            End If
        End If
    End Sub

    ' Sub Khusus Bayar Pakai Saldo (Logic Lama dipindah kesini biar rapi)
    Private Sub ProsesBayarSaldo()
        ' Simulasi Loading 
        Me.Cursor = Cursors.WaitCursor
        pnlLoading.Visible = True ' Pakai loading yg ada di frmBayar
        pnlLoading.BringToFront()
        ProgressBar1.Value = 0
        TimerLoading.Start()
        ' Note: Pastikan TimerLoading di frmBayar memanggil fungsi SimpanDatabaseSaldo() saat selesai
    End Sub

    ' PENTING: Tambahkan Logic Database KHUSUS SALDO di frmBayar
    ' (Karena logic VA/Ewallet sudah pindah ke frmBayarProses)
    Private Sub SimpanDatabaseSaldo()
        Try
            Using conn = DBConnection.GetConnection()
                conn.Open()

                ' 1. Potong Saldo (WAJIB)
                Dim cmdPotong As New MySqlCommand("UPDATE saldo SET Saldo = Saldo - @total WHERE ID_Ortu = @id", conn)
                cmdPotong.Parameters.AddWithValue("@total", TotalTagihan)
                cmdPotong.Parameters.AddWithValue("@id", IDOrtu)
                cmdPotong.ExecuteNonQuery()

                ' 2. Insert Pesanan Header
                Dim cmdPesan As New MySqlCommand("INSERT INTO pesanan (Total_Pesanan, Tanggal_Pesanan, NIS) VALUES (@tot, NOW(), @nis); SELECT LAST_INSERT_ID();", conn)
                cmdPesan.Parameters.AddWithValue("@tot", TotalTagihan)
                cmdPesan.Parameters.AddWithValue("@nis", NIS)
                Dim idPesanan As Integer = Convert.ToInt32(cmdPesan.ExecuteScalar())

                ' 3. Insert Detail & Kurangi Stok
                For Each item In ListPesanan
                    Dim subtotal As Decimal = item.Harga * item.Jumlah
                    Dim cmdDetail As New MySqlCommand("INSERT INTO detail_pesanan (Jumlah, Harga_Satuan, Subtotal, ID_Menu, ID_Pesanan) VALUES (@jml, @hrg, @sub, @idm, @idp)", conn)
                    cmdDetail.Parameters.AddWithValue("@jml", item.Jumlah)
                    cmdDetail.Parameters.AddWithValue("@hrg", item.Harga)
                    cmdDetail.Parameters.AddWithValue("@sub", subtotal)
                    cmdDetail.Parameters.AddWithValue("@idm", item.ID_Menu)
                    cmdDetail.Parameters.AddWithValue("@idp", idPesanan)
                    cmdDetail.ExecuteNonQuery()

                    Dim cmdStok As New MySqlCommand("UPDATE menu SET Stok = Stok - @jml WHERE ID_Menu = @id", conn)
                    cmdStok.Parameters.AddWithValue("@jml", item.Jumlah)
                    cmdStok.Parameters.AddWithValue("@id", item.ID_Menu)
                    cmdStok.ExecuteNonQuery()
                Next

                ' 4. Tagihan & Pembayaran
                Dim cmdTagihan As New MySqlCommand("INSERT INTO tagihan (Tanggal_Tagihan, Total_Tagihan, Status_Pembayaran, ID_Pesanan) VALUES (NOW(), @tot, 'LUNAS', @idp); SELECT LAST_INSERT_ID();", conn)
                cmdTagihan.Parameters.AddWithValue("@tot", TotalTagihan)
                cmdTagihan.Parameters.AddWithValue("@idp", idPesanan)
                Dim idTagihan As Integer = Convert.ToInt32(cmdTagihan.ExecuteScalar())

                Dim cmdBayar As New MySqlCommand("INSERT INTO pembayaran (Tanggal_Pembayaran, Metode_Pembayaran, Total_Pembayaran, Status, ID_Tagihan, ID_Ortu) VALUES (NOW(), 'Saldo Aplikasi', @tot, 'BERHASIL', @idt, @ido)", conn)
                cmdBayar.Parameters.AddWithValue("@tot", TotalTagihan)
                cmdBayar.Parameters.AddWithValue("@idt", idTagihan)
                cmdBayar.Parameters.AddWithValue("@ido", IDOrtu)
                cmdBayar.ExecuteNonQuery()

                ' 5. Riwayat
                Dim cmdRiwayat As New MySqlCommand("INSERT INTO riwayat_transaksi (Jenis_Transaksi, Tanggal, Keterangan, Nominal, ID_Ortu) VALUES ('PEMBAYARAN', NOW(), @ket, @nom, @ido)", conn)
                cmdRiwayat.Parameters.AddWithValue("@ket", "Jajan #" & idPesanan)
                cmdRiwayat.Parameters.AddWithValue("@nom", TotalTagihan)
                cmdRiwayat.Parameters.AddWithValue("@ido", IDOrtu)
                cmdRiwayat.ExecuteNonQuery()
            End Using

            Me.Cursor = Cursors.Default
            MessageBox.Show("Pembayaran Berhasil!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()

        Catch ex As Exception
            pnlLoading.Visible = False
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    ' === ANIMASI LOADING ===
    Private Sub TimerLoading_Tick(sender As Object, e As EventArgs) Handles TimerLoading.Tick
        Dim rnd As New Random()
        Dim increase As Integer = rnd.Next(10, 25)

        If ProgressBar1.Value + increase >= 100 Then
            ProgressBar1.Value = 100
            TimerLoading.Stop()

            ' SETELAH LOADING SELESAI -> PROSES DATABASE
            ProsesPembayaran()
        Else
            ProgressBar1.Value += increase
        End If
    End Sub

    ' === PROSES TRANSAKSI KE DATABASE ===
    Private Sub ProsesPembayaran()
        ' Tentukan nama metode untuk disimpan ke database
        Dim metode As String = ""
        If rbSaldo.Checked Then
            metode = "Saldo Aplikasi"
        ElseIf rbVA.Checked Then
            metode = "Virtual Account"
        Else
            metode = "E-Wallet"
        End If

        Try
            Using conn = DBConnection.GetConnection()
                conn.Open()

                ' 1. Potong Saldo (HANYA JIKA PAKAI SALDO APLIKASI)
                If rbSaldo.Checked Then
                    Dim cmdPotong As New MySqlCommand("UPDATE saldo SET Saldo = Saldo - @total WHERE ID_Ortu = @id", conn)
                    cmdPotong.Parameters.AddWithValue("@total", TotalTagihan)
                    cmdPotong.Parameters.AddWithValue("@id", IDOrtu)
                    cmdPotong.ExecuteNonQuery()
                End If

                ' 2. Buat Data PESANAN (Header)
                Dim cmdPesan As New MySqlCommand("INSERT INTO pesanan (Total_Pesanan, Tanggal_Pesanan, NIS) VALUES (@tot, NOW(), @nis); SELECT LAST_INSERT_ID();", conn)
                cmdPesan.Parameters.AddWithValue("@tot", TotalTagihan)
                cmdPesan.Parameters.AddWithValue("@nis", NIS)
                Dim idPesanan As Integer = Convert.ToInt32(cmdPesan.ExecuteScalar())

                ' 3. Masukkan DETAIL PESANAN & Kurangi STOK
                For Each item In ListPesanan
                    Dim subtotal As Decimal = item.Harga * item.Jumlah

                    Dim cmdDetail As New MySqlCommand("INSERT INTO detail_pesanan (Jumlah, Harga_Satuan, Subtotal, ID_Menu, ID_Pesanan) VALUES (@jml, @hrg, @sub, @idm, @idp)", conn)
                    cmdDetail.Parameters.AddWithValue("@jml", item.Jumlah)
                    cmdDetail.Parameters.AddWithValue("@hrg", item.Harga)
                    cmdDetail.Parameters.AddWithValue("@sub", subtotal)
                    cmdDetail.Parameters.AddWithValue("@idm", item.ID_Menu)
                    cmdDetail.Parameters.AddWithValue("@idp", idPesanan)
                    cmdDetail.ExecuteNonQuery()

                    Dim cmdStok As New MySqlCommand("UPDATE menu SET Stok = Stok - @jml WHERE ID_Menu = @id", conn)
                    cmdStok.Parameters.AddWithValue("@jml", item.Jumlah)
                    cmdStok.Parameters.AddWithValue("@id", item.ID_Menu)
                    cmdStok.ExecuteNonQuery()
                Next

                ' 4. Buat TAGIHAN (Lunas)
                Dim cmdTagihan As New MySqlCommand("INSERT INTO tagihan (Tanggal_Tagihan, Total_Tagihan, Status_Pembayaran, ID_Pesanan) VALUES (NOW(), @tot, 'LUNAS', @idp); SELECT LAST_INSERT_ID();", conn)
                cmdTagihan.Parameters.AddWithValue("@tot", TotalTagihan)
                cmdTagihan.Parameters.AddWithValue("@idp", idPesanan)
                Dim idTagihan As Integer = Convert.ToInt32(cmdTagihan.ExecuteScalar())

                ' 5. Catat PEMBAYARAN (Simpan Metode yang Dipilih)
                Dim cmdBayar As New MySqlCommand("INSERT INTO pembayaran (Tanggal_Pembayaran, Metode_Pembayaran, Total_Pembayaran, Status, ID_Tagihan, ID_Ortu) VALUES (NOW(), @metode, @tot, 'BERHASIL', @idt, @ido)", conn)
                cmdBayar.Parameters.AddWithValue("@metode", metode)
                cmdBayar.Parameters.AddWithValue("@tot", TotalTagihan)
                cmdBayar.Parameters.AddWithValue("@idt", idTagihan)
                cmdBayar.Parameters.AddWithValue("@ido", IDOrtu)
                cmdBayar.ExecuteNonQuery()

                ' 6. Catat RIWAYAT (Agar muncul di menu Keuangan)
                ' Apapun metodenya, catat sebagai pengeluaran (Jajan)
                Dim cmdRiwayat As New MySqlCommand("INSERT INTO riwayat_transaksi (Jenis_Transaksi, Tanggal, Keterangan, Nominal, ID_Ortu) VALUES ('PEMBAYARAN', NOW(), @ket, @nom, @ido)", conn)
                cmdRiwayat.Parameters.AddWithValue("@ket", "Jajan #" & idPesanan & " (" & metode & ")")
                cmdRiwayat.Parameters.AddWithValue("@nom", TotalTagihan)
                cmdRiwayat.Parameters.AddWithValue("@ido", IDOrtu)
                cmdRiwayat.ExecuteNonQuery()

            End Using

            ' Selesai
            MessageBox.Show("Pembayaran Berhasil via " & metode & "!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Me.DialogResult = DialogResult.OK
            Me.Close()

        Catch ex As Exception
            pnlLoading.Visible = False ' Hilangkan loading jika error
            MessageBox.Show("Transaksi Gagal: " & ex.Message)
        End Try
    End Sub

    ' === TOMBOL TOP UP ===
    Private Sub btnTopUp_Click(sender As Object, e As EventArgs) Handles btnTopUp.Click
        Dim kurang As Decimal = TotalTagihan - SaldoUser
        MessageBox.Show("Saldo Anda kurang sebesar " & kurang.ToString("C0", cultureID) & "." & vbCrLf &
                        "Silakan lakukan Top Up untuk melanjutkan pembayaran.",
                        "Saldo Tidak Cukup", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Dim frm As New frmTopUp()
        frm.IDOrtu = Me.IDOrtu
        frm.NIS = Me.NIS
        frm.ShowDialog()

        CekSaldo()
    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class