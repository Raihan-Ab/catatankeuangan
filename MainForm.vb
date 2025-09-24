Imports System.Data.SQLite

Public Class MainForm
    Public Shared CurrentUserID As Integer

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadCategories()
        LoadHistory()
    End Sub

    Private Sub LoadCategories()
        OpenConnection()
        Dim cmd As New SQLiteCommand("SELECT * FROM Categories", conn)
        Dim reader = cmd.ExecuteReader()
        cmbCategory.Items.Clear()
        While reader.Read()
            cmbCategory.Items.Add(New With {
                .ID = reader("CategoryID"),
                .Name = reader("CategoryName")
            })
        End While
        CloseConnection()
    End Sub

    Private Sub LoadSubCategories()
        If cmbCategory.SelectedItem Is Nothing Then Exit Sub
        Dim cat = cmbCategory.SelectedItem
        OpenConnection()
        Dim cmd As New SQLiteCommand("SELECT * FROM SubCategories WHERE CategoryID=@id", conn)
        cmd.Parameters.AddWithValue("@id", cat.ID)
        Dim reader = cmd.ExecuteReader()
        cmbSubCategory.Items.Clear()
        While reader.Read()
            cmbSubCategory.Items.Add(New With {
                .ID = reader("SubCategoryID"),
                .Name = reader("SubCategoryName")
            })
        End While
        CloseConnection()
    End Sub

    Private Sub cmbCategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCategory.SelectedIndexChanged
        LoadSubCategories()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If cmbType.SelectedItem Is Nothing OrElse cmbCategory.SelectedItem Is Nothing OrElse cmbSubCategory.SelectedItem Is Nothing Then
            MessageBox.Show("Lengkapi semua field!")
            Exit Sub
        End If

        OpenConnection()
        Dim cmd As New SQLiteCommand("INSERT INTO Transactions (UserID, Type, CategoryID, SubCategoryID, Amount, Note) VALUES (@u, @t, @c, @s, @a, @n)", conn)
        cmd.Parameters.AddWithValue("@u", CurrentUserID)
        cmd.Parameters.AddWithValue("@t", cmbType.SelectedItem.ToString())
        cmd.Parameters.AddWithValue("@c", cmbCategory.SelectedItem.ID)
        cmd.Parameters.AddWithValue("@s", cmbSubCategory.SelectedItem.ID)
        cmd.Parameters.AddWithValue("@a", Convert.ToDouble(txtAmount.Text))
        cmd.Parameters.AddWithValue("@n", txtNote.Text)
        cmd.ExecuteNonQuery()
        CloseConnection()

        MessageBox.Show("Transaksi berhasil disimpan!")
        LoadHistory()
    End Sub

    Private Sub LoadHistory()
        OpenConnection()
        Dim cmd As New SQLiteCommand("SELECT t.TransactionID, t.Type, c.CategoryName, s.SubCategoryName, t.Amount, t.Note, t.Date 
                                     FROM Transactions t 
                                     JOIN Categories c ON t.CategoryID = c.CategoryID 
                                     JOIN SubCategories s ON t.SubCategoryID = s.SubCategoryID
                                     WHERE t.UserID=@id ORDER BY t.Date DESC", conn)
        cmd.Parameters.AddWithValue("@id", CurrentUserID)
        Dim adapter As New SQLiteDataAdapter(cmd)
        Dim dt As New DataTable()
        adapter.Fill(dt)
        dgvHistory.DataSource = dt
        CloseConnection()
    End Sub
End Class
