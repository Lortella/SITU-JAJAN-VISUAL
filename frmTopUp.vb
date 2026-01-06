Imports MySql.Data.MySqlClient
Imports System.Globalization

Public Class frmTopUp

    ' Variabel yang diterima dari form utama
    Public IDOrtu As String
    Public NIS As String

    Dim cultureID As New CultureInfo("id-ID")
    Dim NominalTopUp As Decimal = 0

    Private Sub frmTopUp_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Setup awal
        cmbBank.Items.Add("Pilih Provider...")
        cmbBank.SelectedIndex = 0
        pnlDetailBayar.Visible = False
        pnlLoading.Visible = False

        ' Reset Progress Bar
        ProgressBar1.Minimum = 0
        ProgressBar1.Maximum = 100
        ProgressBar1.Value = 0
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    ' Saat memilih Radio Button VA
    Private Sub rbVA_CheckedChanged(sender As Object, e As EventArgs) Handles rbVA.CheckedChanged
        If rbVA.Checked Then
            cmbBank.Items.Clear()
            cmbBank.Items.AddRange({"BCA Virtual Account", "Mandiri Virtual Account", "BRI Virtual Account", "BNI Virtual Account"})
            cmbBank.SelectedIndex = 0
            pnlDetailBayar.Visible = False
            btnKonfirmasi.Enabled = False
        End If
    End Sub

    ' Saat memilih Radio Button E-Wallet
    Private Sub rbEWallet_CheckedChanged(sender As Object, e As EventArgs) Handles rbEWallet.CheckedChanged
        If rbEWallet.Checked Then
            cmbBank.Items.Clear()
            cmbBank.Items.AddRange({"GoPay", "OVO", "Dana", "ShopeePay"})
            cmbBank.SelectedIndex = 0
            pnlDetailBayar.Visible = False
            btnKonfirmasi.Enabled = False
        End If
    End Sub

    ' Saat memilih Bank/Provider di ComboBox -> Tampilkan Detail
    Private Sub cmbBank_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbBank.SelectedIndexChanged
        If txtNominal.Text = "" OrElse Not IsNumeric(txtNominal.Text) Then
            Exit Sub
        End If

        NominalTopUp = Val(txtNominal.Text)

        If NominalTopUp <= 0 Then
            Exit Sub
        End If

        ' Jika user sudah memilih metode yang valid (bukan index -1)
        If cmbBank.SelectedItem IsNot Nothing AndAlso cmbBank.Text <> "Pilih Provider..." Then
            ShowPaymentDetails()
            btnKonfirmasi.Enabled = True
        Else
            pnlDetailBayar.Visible = False
            btnKonfirmasi.Enabled = False
        End If
    End Sub

    Private Sub ShowPaymentDetails()
        pnlDetailBayar.Visible = True

        ' 1. Set Tenggat Waktu (5 menit dari sekarang)
        Dim deadline As DateTime = DateTime.Now.AddMinutes(5)
        lblDeadline.Text = "Bayar sebelum: " & deadline.ToString("HH:mm") & " WIB"

        ' 2. Generate Nomor VA atau Instruksi E-Wallet
        Dim provider As String = cmbBank.SelectedItem.ToString()

        ' --- LOGIC ZFILL 4 DIGIT ---
        Dim cleanNIS As String = NIS.ToUpper().Replace("S", "")
        cleanNIS = cleanNIS.PadLeft(4, "0"c)

        If rbVA.Checked Then
            Dim kodeBank As String = ""
            Select Case provider
                Case "BCA Virtual Account" : kodeBank = "88000"
                Case "Mandiri Virtual Account" : kodeBank = "89000"
                Case "BRI Virtual Account" : kodeBank = "77000"
                Case "BNI Virtual Account" : kodeBank = "98000"
            End Select

            lblKetMetode.Text = "Nomor " & provider & ":"
            lblNoVA.Text = kodeBank & cleanNIS
            lblNoVA.Font = New Font("Segoe UI", 18, FontStyle.Bold)

        ElseIf rbEWallet.Checked Then
            lblKetMetode.Text = "Top Up ke " & provider & " (Admin):"
            lblNoVA.Text = "0812-3456-7890"
            lblNoVA.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        End If
    End Sub

    ' Tombol Konfirmasi ditekan -> Mulai Loading
    Private Sub btnKonfirmasi_Click(sender As Object, e As EventArgs) Handles btnKonfirmasi.Click
        ' Validasi ulang
        If txtNominal.Text = "" OrElse Val(txtNominal.Text) <= 0 Then
            MessageBox.Show("Masukkan nominal yang valid!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Kunci UI dan Tampilkan Loading
        pnlLoading.Visible = True
        pnlLoading.BringToFront()
        ProgressBar1.Value = 0
        TimerLoading.Start()
    End Sub

    ' --- PERBAIKAN BUG PROGRESS BAR DI SINI ---
    Private Sub TimerLoading_Tick(sender As Object, e As EventArgs) Handles TimerLoading.Tick
        Dim rnd As New Random()
        Dim increase As Integer = rnd.Next(5, 15) ' Tambah sedikit-sedikit biar smooth

        ' Cek apakah penambahan akan melebihi 100?
        If ProgressBar1.Value + increase >= 100 Then
            ProgressBar1.Value = 100
            TimerLoading.Stop()
            ProcessTransaction() ' Panggil proses simpan
        Else
            ProgressBar1.Value += increase
        End If
    End Sub

    ' Proses Simpan ke Database
    Private Sub ProcessTransaction()
        Try
            Using conn = DBConnection.GetConnection()
                conn.Open()

                ' 1. UPDATE SALDO
                Dim queryUpdate As String = "UPDATE saldo SET Saldo = Saldo + @nominal, Updated_At = NOW() WHERE ID_Ortu = @id"
                Using cmd As New MySqlCommand(queryUpdate, conn)
                    cmd.Parameters.AddWithValue("@nominal", NominalTopUp)
                    cmd.Parameters.AddWithValue("@id", IDOrtu)
                    cmd.ExecuteNonQuery()
                End Using

                ' 2. CATAT RIWAYAT
                Dim metode As String = cmbBank.SelectedItem.ToString()
                Dim ket As String = "Top Up via " & metode

                Dim queryLog As String = "INSERT INTO riwayat_transaksi (Jenis_Transaksi, Tanggal, Keterangan, Nominal, ID_Ortu) " &
                                         "VALUES ('TOPUP', NOW(), @ket, @nom, @id)"
                Using cmdLog As New MySqlCommand(queryLog, conn)
                    cmdLog.Parameters.AddWithValue("@ket", ket)
                    cmdLog.Parameters.AddWithValue("@nom", NominalTopUp)
                    cmdLog.Parameters.AddWithValue("@id", IDOrtu)
                    cmdLog.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Pembayaran Berhasil Dikonfirmasi!" & vbCrLf &
                            "Saldo Rp " & NominalTopUp.ToString("N0") & " telah masuk.",
                            "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Me.Close()

        Catch ex As Exception
            pnlLoading.Visible = False
            ProgressBar1.Value = 0
            MessageBox.Show("Gagal memproses transaksi: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub txtNominal_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNominal.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtNominal_TextChanged(sender As Object, e As EventArgs) Handles txtNominal.TextChanged
        If cmbBank.SelectedIndex > -1 AndAlso cmbBank.Text <> "Pilih Provider..." Then
            ShowPaymentDetails()
        End If
    End Sub
End Class