Imports System.Data
Imports Microsoft.Data.SqlClient

Public Class Form1
    Dim students As New DataTable   ' records loaded from the database
    Dim position As Integer = 0     ' record currently shown
    Dim isNew As Boolean = False    ' True after clicking Add New

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Same lengths as the table columns
        txtFirstName.MaxLength = 12
        txtSecondName.MaxLength = 15
        txtSurname.MaxLength = 12
        txtGender.MaxLength = 6
        txtCourse.MaxLength = 15
        dgvStudents.Columns.Clear()   ' remove columns typed in the designer
        dgvStudents.ReadOnly = True
        dgvStudents.AllowUserToAddRows = False
        LoadStudents()
        ShowRecord()
    End Sub

    ' Read all students into the grid
    Private Sub LoadStudents()
        MessageBox.Show(ConString)   ' temporary test
        Try
            Using con = GetConnection()
                Dim da As New SqlDataAdapter(
                    "SELECT FirstName, SecondName, Surname, RegNo, Gender, Course FROM Lazy ORDER BY RegNo", con)
                students = New DataTable
                da.Fill(students)
                dgvStudents.DataSource = students
                For Each col As DataGridViewColumn In dgvStudents.Columns
                    col.SortMode = DataGridViewColumnSortMode.NotSortable
                Next
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    ' Show the record at "position" in the textboxes
    Private Sub ShowRecord()
        isNew = False
        txtRegNo.ReadOnly = True
        If students.Rows.Count = 0 Then
            ClearBoxes()
            Return
        End If
        If position < 0 Then position = 0
        If position > students.Rows.Count - 1 Then position = students.Rows.Count - 1

        Dim r As DataRow = students.Rows(position)
        txtFirstName.Text = r("FirstName").ToString()
        txtSecondName.Text = r("SecondName").ToString()
        txtSurname.Text = r("Surname").ToString()
        txtRegNo.Text = r("RegNo").ToString()
        txtGender.Text = r("Gender").ToString()
        txtCourse.Text = r("Course").ToString()
    End Sub

    Private Sub ClearBoxes()
        txtFirstName.Clear()
        txtSecondName.Clear()
        txtSurname.Clear()
        txtRegNo.Clear()
        txtGender.Clear()
        txtCourse.Clear()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        ClearBoxes()
        isNew = True
        txtRegNo.ReadOnly = False
        txtFirstName.Focus()
    End Sub

    ' Save inserts a new student, or updates the one shown
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim reg As Integer
        If Not Integer.TryParse(txtRegNo.Text, reg) Or txtFirstName.Text = "" Then
            MessageBox.Show("Enter a First Name and a numeric Reg No")
            Return
        End If

        Dim sql As String
        If isNew Then
            sql = "INSERT INTO Lazy(RegNo, FirstName, SecondName, Surname, Gender, Course) " &
                  "VALUES(@reg, @first, @second, @sur, @gender, @course)"
        Else
            sql = "UPDATE Lazy SET FirstName=@first, SecondName=@second, Surname=@sur, " &
                  "Gender=@gender, Course=@course WHERE RegNo=@reg"
        End If

        Try
            Using con = GetConnection()
                con.Open()
                Dim cmd As New SqlCommand(sql, con)
                cmd.Parameters.AddWithValue("@reg", reg)
                cmd.Parameters.AddWithValue("@first", txtFirstName.Text)
                cmd.Parameters.AddWithValue("@second", txtSecondName.Text)
                cmd.Parameters.AddWithValue("@sur", txtSurname.Text)
                cmd.Parameters.AddWithValue("@gender", txtGender.Text)
                cmd.Parameters.AddWithValue("@course", txtCourse.Text)
                cmd.ExecuteNonQuery()
            End Using
            MessageBox.Show("Saved")
            LoadStudents()
            FindStudent(reg)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim reg As Integer
        If isNew Or Not Integer.TryParse(txtRegNo.Text, reg) Then Return
        If MessageBox.Show("Delete student " & reg & "?", "Confirm",
                           MessageBoxButtons.YesNo) = DialogResult.No Then Return
        Try
            Using con = GetConnection()
                con.Open()
                Dim cmd As New SqlCommand("DELETE FROM Lazy WHERE RegNo=@reg", con)
                cmd.Parameters.AddWithValue("@reg", reg)
                cmd.ExecuteNonQuery()
            End Using
            LoadStudents()
            ShowRecord()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        ShowRecord()
    End Sub

    Private Sub btnPrevious_Click(sender As Object, e As EventArgs) Handles btnPrevious.Click
        position -= 1
        ShowRecord()
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        position += 1
        ShowRecord()
    End Sub

    ' Look for a Reg No and show it
    Private Function FindStudent(reg As Integer) As Boolean
        For i As Integer = 0 To students.Rows.Count - 1
            If CInt(students.Rows(i)("RegNo")) = reg Then
                position = i
                ShowRecord()
                Return True
            End If
        Next
        Return False
    End Function

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim reg As Integer
        If Not Integer.TryParse(InputBox("Enter Reg No:", "Search"), reg) Then Return
        If Not FindStudent(reg) Then MessageBox.Show("Student not found")
    End Sub

    Private Sub dgvStudents_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvStudents.CellClick
        If e.RowIndex >= 0 Then
            position = e.RowIndex
            ShowRecord()
        End If
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub

    ' Closing this window also closes the hidden login form
    Private Sub Form1_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Application.Exit()
    End Sub
End Class