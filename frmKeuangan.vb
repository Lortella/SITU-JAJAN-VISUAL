Imports MySql.Data.MySqlClient
Imports System.Drawing.Drawing2D
Imports System.Globalization

Public Class frmKeuangan

    ' Data sesi pengguna (Diterima dari Menu Utama)
    Public IDOrtu As String
    Public NIS As String

    ' Format Rupiah Indonesia
    Dim cultureID As New CultureInfo("id-ID")

    ' Inisialisasi tampilan
    Private Sub frmKeuangan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadDataKeuangan()
    End Sub

    ' Efek visual gradasi pada kartu saldo
    Private Sub pnlSaldo_Paint(sender As Object, e As PaintEventArgs) Handles pnlSaldo.Paint
        Using brush As New LinearGradientBrush(Me.pnlSaldo.ClientRectangle,
                                               Color.RoyalBlue,
                                               Color.DeepSkyBlue,
                                               LinearGradientMode.ForwardDiagonal)
            e.Graphics.FillRectangle(brush, Me.pnlSaldo.ClientRectangle)
        End Using
    End Sub

    ' Muat data saldo dan riwayat terbaru
    Private Sub LoadDataKeuangan()
        Try
            ' PANGGIL KONEKSI DARI MODULE
            Using conn = DBConnection.GetConnection()
                conn.Open()

                ' 1. AMBIL SALDO (Dari tabel SALDO, bukan Orang_Tua)
                Dim querySaldo As String = "SELECT Saldo FROM saldo WHERE ID_Ortu = @id"
                Using cmd As New MySqlCommand(querySaldo, conn)
                    cmd.Parameters.AddWithValue("@id", IDOrtu)
                    Dim result = cmd.ExecuteScalar()

                    If result IsNot Nothing Then
                        Dim nominal As Decimal = Convert.ToDecimal(result)
                        lblSaldoVal.Text = nominal.ToString("C0", cultureID)
                    Else
                        ' Jika data saldo belum ada
                        lblSaldoVal.Text = "Rp 0"
                    End If
                End Using

                ' 2. AMBIL RIWAYAT (Dari tabel RIWAYAT_TRANSAKSI)
                ' Ini lebih lengkap karena mencatat TopUp dan Pembayaran
                Dim queryHistory As String = "SELECT Tanggal, Jenis_Transaksi AS 'Tipe', Keterangan, Nominal " &
                                             "FROM riwayat_transaksi WHERE ID_Ortu = @id ORDER BY Tanggal DESC"

                Dim adapter As New MySqlDataAdapter(queryHistory, conn)
                adapter.SelectCommand.Parameters.AddWithValue("@id", IDOrtu)

                Dim table As New DataTable()
                adapter.Fill(table)

                dgvHistory.DataSource = table

                ' Format tampilan tabel DataGridView
                If dgvHistory.Columns.Count > 0 Then
                    dgvHistory.Columns("Tanggal").DefaultCellStyle.Format = "dd MMM HH:mm"

                    ' Format kolom Nominal jadi Rupiah
                    dgvHistory.Columns("Nominal").DefaultCellStyle.FormatProvider = cultureID
                    dgvHistory.Columns("Nominal").DefaultCellStyle.Format = "C0"
                    dgvHistory.Columns("Nominal").DefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)

                    ' Pewarnaan baris (Opsional: Merah buat bayar, Hijau buat TopUp)
                    ' Note: Logic pewarnaan biasanya di event CellFormatting, tapi ini setting dasar dulu.

                    ' Atur lebar kolom
                    dgvHistory.Columns("Tanggal").Width = 100
                    dgvHistory.Columns("Tipe").Width = 80
                    dgvHistory.Columns("Nominal").Width = 100
                    dgvHistory.Columns("Keterangan").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                End If

            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data: " & ex.Message)
        End Try
    End Sub

    ' Proses Top Up Saldo
    ' Proses Top Up Saldo (UPDATED)
    Private Sub btnTopUp_Click(sender As Object, e As EventArgs) Handles btnTopUp.Click
        ' Buka Form Top Up Khusus
        Dim frm As New frmTopUp()

        ' Kirim data IDOrtu dan NIS ke form tersebut
        frm.IDOrtu = Me.IDOrtu
        frm.NIS = Me.NIS

        ' Tampilkan form secara Dialog (user harus selesaikan dulu sebelum balik ke sini)
        frm.ShowDialog()

        ' Setelah form Top Up ditutup, refresh data saldo di sini
        LoadDataKeuangan()
    End Sub

    ' Kembali ke menu utama
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
    End Sub

End Class