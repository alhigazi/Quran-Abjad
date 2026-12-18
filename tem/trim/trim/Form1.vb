Imports System.Data.OleDb
Imports System.String
' Form Load
Public Class Form1
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'Handles MyBase.Load
        'create two progress bars
        'Dim ProgressBar1 As ProgressBar

        ' ProgressBar1 = New ProgressBar()

        'set position
        'ProgressBar1.Location = New Point(10, 10)

        'set values
        'ProgressBar1.Minimum = 0
        'ProgressBar1.Maximum = 200
        'ProgressBar1.Value = 130
        
        'add the progress bar to the form
        'Me.Controls.Add(ProgressBar1)

        ' Set the caption bar text of the form.  
        ' Me.Text = "tutorialspoint.com"
    End Sub
    ' To display data on form
    Private Sub ShowData(ByVal CurrentRow)
        Try
            'Id.Text = Dst.Tables("qran").Rows(CurrentRow)("word")
            'FName.Text = Dst.Tables("qran").Rows(CurrentRow)("word")
            'LName.Text = Dst.Tables("word").Rows(CurrentRow)("word")
            'Designation.Text = Dst.Tables("word").Rows(CurrentRow)("stem")
            'Salary.Text = Dst.Tables("word").Rows(CurrentRow)("stem")
        Catch ex As Exception
        End Try
    End Sub
    ' To exit from application
    Private Sub ExitNow_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExitNow.Click
        Con.Close()
        Me.Close()
        End
    End Sub
    ' To Navigate to First Record
    Private Sub First_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles First.Click
        CurrentRow = 0
        ShowData(CurrentRow)
    End Sub
    ' To Navigate to Last Record
    Private Sub Previous_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Previous.Click
        If CurrentRow <> 0 Then
            CurrentRow -= 1
            ShowData(CurrentRow)
        Else
            MsgBox("First Record is Reached!!!")
        End If
    End Sub
    ' To Navigate to Next Record
    Private Sub Forward_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Forward.Click
        If CurrentRow = Dst.Tables("qran").Rows.Count - 1 Then
            MsgBox("Last Record is Reached!!!")
        Else
            CurrentRow += 1
            ShowData(CurrentRow)
        End If
    End Sub
    ' To Navigate to Last Record
    Private Sub Last_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Last.Click
        CurrentRow = Dst.Tables("qran").Rows.Count - 1
        ShowData(CurrentRow)
    End Sub
    'To select the data in Id field
    Private Sub Id_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        Id.SelectAll()
    End Sub
    ' To clear all fields : Id, First Name, Last Name, Designation, Salary
    Private Sub Clear()
        '  Id.Text = ""'
        '  FName.Text = ""
        '  LName.Text = ""
        '  Designation.Text = ""
        '  Salary.Text = ""
    End Sub
    ' To search a record in database
    Private Sub Search_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Search.Click

        Dim s As String
        Dim i, j As Integer
        If CheckId() = False Then
            MsgBox("Integer Value Required!!!")
            Exit Sub
        End If
        Try
            Dim Str As String

            'SearchId = Id.Text
            j = Dst.Tables("qran").Rows.Count - 1
            i = 0
            While i <> j + 1
                Str = "update qran set stem="
                s = Dst.Tables("qran").Rows(CurrentRow)("word")
                Str += """" & FName.Text.Trim({"ا"c, "ل"c, "ت"c, "ي"c}) & """"
                Con.Open()
                Cmd = New OleDbCommand(Str, Con)
                Cmd.ExecuteNonQuery()
                Con.Close()
                i += 1
            End While
            CurrentRow = i
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    ' To insert the record in database
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim Str As String
        Dim r As Array = {"ا", "ب", "ت", "ث", "ج", "ح", "خ", "د", "ذ", "ر", "ز", "س", "ش", "ص", "ض", "ط", "ظ", "ع", "غ", "ف", "ق", "ك", "ل", "م", "ن", "ه", "و", "ي"}
        Dim i, j, k As Integer
        ProgressBar1.Maximum = 21900
        ProgressBar1.Step = 1

        For i = 0 To 27
            For j = 0 To 27
                For k = 0 To 27
                    If r(i) = r(j) And r(i) = r(k) Then
                        Str = ""
                    Else
                        Con.Open()
                        Str = "insert into alain values("
                        Str += """" & r(i) & "" & r(j) & "" & r(k) & """"
                        Str += ","
                        Str += """" & r(i) & "" & r(j) & "" & r(k) & """"
                        Str += ")"
                        ProgressBar1.PerformStep()
                        ProgressBar1.Show()


                        Cmd = New OleDbCommand(Str, Con)
                        Cmd.ExecuteNonQuery()
                        Dst.Clear()
                        Dad = New OleDbDataAdapter("SELECT * FROM alain ORDER BY Id", Con)
                        Dad.Fill(Dst, "alain")
                        Con.Close()
                    End If
                Next
            Next
        Next

    End Sub
    ' To delete the record from database
    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim Str As String
        If CheckId() = False Then
            MsgBox("Id : Integer Value Required!!!")
            Exit Sub
        End If
        Try
            Str = "delete from empinfo where id="
            Str += Id.Text.Trim
            Con.Open()
            Cmd = New OleDbCommand(Str, Con)
            Cmd.ExecuteNonQuery()
            Dst.clear()
            Dad = New OleDbDataAdapter("SELECT * FROM empinfo ORDER BY Id", Con)
            Dad.Fill(Dst, "employee")
            MsgBox("Record deleted successfully...")
            If CurrentRow > 0 Then
                CurrentRow -= 1
                ShowData(CurrentRow)
            End If
            Con.Close()
        Catch ex As Exception
            MessageBox.Show("Could Not delete Record!!!")
            MsgBox(ex.Message & " -  " & ex.Source)
            Con.Close()
        End Try
    End Sub
    ' To select the data in First Name Field
    Private Sub FName_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        FName.SelectAll()
    End Sub
    ' To select the data in Last Name Field
    Private Sub LName_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        LName.SelectAll()
    End Sub
    ' To select the data in Designation Field
    Private Sub Designation_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        Designation.SelectAll()
    End Sub
    ' To select the data in Salary Field
    Private Sub Salary_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        Salary.SelectAll()
    End Sub
    ' To update the records in database
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dad = New OleDbDataAdapter("SELECT * FROM word where SuraID=1", Con)
        Dad.Fill(Dst, "word")
        ShowData(CurrentRow)
        Dim Str, s As String
        Dim i, j As Integer

        Str = "update word set stem="
        Con.Open()
        i = CurrentRow + 1
        j = CurrentRow <> Dst.Tables("word").Rows.Count - 1
        While i <> j

            Try

                s = Dst.Tables("word").Rows(CurrentRow)("CleanWord")
                Str += """" & s.Trim({"ا"c, "ل"c, "ت"c, "ي"c}) & """"
                Cmd = New OleDbCommand(Str, Con)
                Cmd.ExecuteNonQuery()

                Con.Close()
                Con.Open()
                ' Dst.Clear()
                Dad.Fill(Dst, "word")
                ShowData(CurrentRow)
                ' MsgBox("Updated Successfully...")
            Catch ex As Exception
                MsgBox(ex.Message & "," & ex.Source)
            End Try
            If CurrentRow = Dst.Tables("word").Rows.Count - 1 Then
                MsgBox("Last Record is Reached!!!")
                Exit While
            Else
                CurrentRow += 1
                i = CurrentRow + 1
                ShowData(CurrentRow)
                'Con.Close()
                'Con.Open()
                ' Dst.Clear()
                'Dad.Fill(Dst, CurrentRow)
                ' ShowData(CurrentRow)
            End If
        End While
        MsgBox(CurrentRow)
        MsgBox(i)

    End Sub
    ' To check the data in Id field : whether numeric or not 
    Private Function CheckId()
        Try
            If IsNumeric(Id.Text) = False Then
                ShowData(CurrentRow)
                Id.Focus()
                Return False
            End If
        Catch ex As Exception
        End Try
        Return True
    End Function
    ' To check the data in salary field : whether numeric or not 
    Private Function CheckSalary()
        Try
            If IsNumeric(Salary.Text) = False Then
                ShowData(CurrentRow)
                Salary.Focus()
                Return False
            End If
        Catch ex As Exception
        End Try
        Return True
    End Function
    ' To check the data in First Name Field : whether a string or not
    Private Function CheckFName()
        Try
            If FName.Text = "" Or ValidateString(FName.Text) = False Then
                ShowData(CurrentRow)
                FName.Focus()
                Return False
            End If
        Catch ex As Exception
        End Try
        Return True
    End Function
    ' To check the data in Last Name Field : whether a string or not
    Private Function CheckLName()
        Try
            If LName.Text = "" Or ValidateString(LName.Text) = False Then
                ShowData(CurrentRow)
                LName.Focus()
                Return False
            End If
        Catch ex As Exception
        End Try
        Return True
    End Function
    ' To check the data in Designation Field : whether a string or not
    Private Function CheckDesignation()
        Try
            If Designation.Text = "" Or ValidateString(Designation.Text) = False Then
                ShowData(CurrentRow)
                Designation.Focus()
                Return False
            End If
        Catch ex As Exception
        End Try
        Return True
    End Function
    ' To check the string for numeric values
    Private Function ValidateString(ByVal Str)
        Dim i As Integer
        Dim ch As Char
        i = 0
        While i < Str.Length()
            ch = Str.Chars(i)
            If IsNumeric(ch) = True Then
                Return False
            End If
            i += 1
        End While
        Return True
    End Function
    ' To show the data in the datagridview
    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Me.Hide()
        Form2.Show()
    End Sub
    ' To check whether Id exist in database
    Private Function IsIdExist()
        Dim Str, Str1 As String
        Dim i As Integer
        Str = Id.Text
        i = 0
        While i <> Dst.Tables("word").rows.count
            Str1 = Dst.Tables("word").Rows(i)("CleanWord")
            If Str = Str1 Then
                Return True
            End If
            i += 1
        End While
        Return False
    End Function

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        'Dim dr As Data.DataRow
        Dim s, s1 As String
        Dim i, j As Integer

        Try
            Dim Str As String
            s = ""
            s1 = ""
            Str = ""
            'SearchId = Id.Text
            j = Dst.Tables("word").Rows.Count - 1
            i = 0
            CurrentRow = 0

            While i <> j + 1

                If CurrentRow = Dst.Tables("word").Rows.Count - 1 Then
                    MsgBox("Last Record is Reached!!!")
                Else

                    s = Dst.Tables("word").Rows(CurrentRow)("CleanWord")
                    i = Dst.Tables("word").Rows(CurrentRow)("no")
                    Str = "update word set stem="
                    Str += """" & s.Trim({"ا"c, "ل"c, "ت"c, "ي"c}) & """" & "s"
                    ' Str += s
                    s1 = """" & s.Trim({"ا"c, "ل"c, "ت"c, "ي"c}) & """"
                    Dst.Tables("word").Rows(CurrentRow)("stem") = s1
                    CurrentRow += 1
                    i = i + 1
                    ShowData(CurrentRow)
                End If
                ' Con.Open()
                ' 
                ' Dim adapter As OleDbDataAdapter = New OleDbDataAdapter( _
                '  "SELECT CategoryID, CategoryName FROM dbo.Categories", _
                '  connection)

                Dad.UpdateCommand = New OleDbCommand(Str, Con)


                ' Con.Open()


                'Cmd = New OleDbCommand(Str, Con)
                Dad.Update(Dst, "word")
                Cmd.ExecuteNonQuery()
                Con.Close()
                s = ""
                i = i + 1

                If i = j Then Exit While
                'CurrentRow = i
                'CurrentRow = i
            End While   'Con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        Dim dbCommandBuilder As New OleDb.OleDbDataAdapter

        'Set the primary keys
        Dst.Tables("word").PrimaryKey = New DataColumn() {Dst.Tables("word").Columns("no")}

        'Find rows
        Dim dr As DataRow
        Dim lookupRow As DataRow
        Dim s As String
        For Each dr In Dst.Tables("word").Rows

            lookupRow = Dst.Tables("word").Rows.Find(dr.Item(0))
            'If the a row with a similar TxnID exists, do the following validation
            If Not (lookupRow Is Nothing) Then
                If lookupRow.Item(8).ToString <> "Regular" Then
                    'do something here to overwrite/update the matching  s = Dst.Tables("word").Rows(CurrentRow)("CleanWord")
                    s = Dst.Tables("word").Rows(CurrentRow)("CleanWord")

                    Dst.Tables("word").rows(CurrentRow)("stem") = """" & s.Trim({"ا"c, "ل"c, "ت"c, "ي"c}) & """"

                End If
            Else
                'If the row does not exist, import it
                Dst.Tables("word").ImportRow(dr)
            End If

        Next

        'Update Access
        Dad.Update(Dst, "word")
        Con.Close()


        '  cmdUpdate.CommandText = "UPDATE Authors SET Author = '" & txtAuthor.Text & "' "
        '  WHERE Au_ID = " & txtAu_ID.Text & ";" 


    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        Dim Str, Str1, s As String
        Dim i As Integer
        Con.Open()
        s = ""
        i = 0
        While i <> Dst.Tables("word").rows.count
            Str1 = Dst.Tables("word").Rows(i)("CleanWord")
            Str = """" & Str1.Trim({"ا"c, "ل"c, "ت"c, "ي"c}) & """"
            Dst.Tables("word").Rows(i)("stem") = Str
            s = "update word set stem="
            s += Str
            's += "Where no="
            Dad.Fill(Dst)


            'Dad.Update(Dst, Dst.Tables(DataViewRowState.ModifiedCurrent))
            If i <> Dst.Tables("word").Rows(i)("no") Then
                Exit While
            End If
            i += 1
        End While
        Dad.UpdateCommand = New OleDbCommand(s, Con)

        Dad.Update(Dst, "word")
        Con.Close()
    End Sub

    Private Sub Id_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button8.Click
        CurrentRow = 0
        Con.Open()
        Dad = New OleDbDataAdapter("SELECT * FROM qran", Con)
        Dad.Fill(Dst, "qran")
        ShowData(CurrentRow)
        Con.Close()
        Dim Str, s As String
        Dim i As Integer
        Try
            Str = "update qran set stem="

            s = Dst.Tables("qran").Rows.item("word")
            Str += """" & s.Trim({"ا"c, "ل"c, "ت"c, "ي"c}) & """"

            Con.Close()
            Con.Open()
            Cmd = New OleDbCommand(Str, Con)
            Cmd.ExecuteNonQuery()

            ' Dst.Clear()
            Dad.Fill(Dst, "qran")
            ShowData(CurrentRow)
            ' MsgBox("Updated Successfully...")
        Catch ex As Exception
            MsgBox(ex.Message & "," & ex.Source)
        End Try
        If CurrentRow = Dst.Tables("qran").Rows.Count - 1 Then
            MsgBox("Last Record is Reached!!!")
            ' Exit While
        Else
            CurrentRow += 1
            i = CurrentRow + 1
            ShowData(CurrentRow)
            'Con.Close()
            'Con.Open()
            ' Dst.Clear()
            'Dad.Fill(Dst, CurrentRow)
            ' ShowData(CurrentRow)
        End If
        ' End While
    End Sub

    Private Sub Button9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button9.Click
        Dad = New OleDbDataAdapter("SELECT * FROM alain", Con)
        Dad1 = New OleDbDataAdapter("Select * From QuranRoot", Con)
        Dad.Fill(Dst, "alain")
        ShowData(CurrentRow)
        Dad.Fill(Dst, "QuranRoot")
        Dim Str, s As String
        Dim i, j As Integer

        Str = "update alain set stem="
        Con.Open()
        i = CurrentRow + 1
        j = CurrentRow <> Dst.Tables("alain").Rows.Count - 1
        While Not EOF()
            While i <> j

                Try

                    s = Dst.Tables("alain").Rows(CurrentRow)("CleanWord")
                    Str += """" & s.Trim({"ا"c, "ل"c, "ت"c, "ي"c}) & """"
                    Cmd = New OleDbCommand(Str, Con)
                    Cmd.ExecuteNonQuery()

                    Con.Close()
                    Con.Open()
                    ' Dst.Clear()
                    Dad.Fill(Dst, "word")
                    ShowData(CurrentRow)
                    ' MsgBox("Updated Successfully...")
                Catch ex As Exception
                    MsgBox(ex.Message & "," & ex.Source)
                End Try
                If CurrentRow = Dst.Tables("word").Rows.Count - 1 Then
                    MsgBox("Last Record is Reached!!!")
                    Exit While
                Else
                    CurrentRow += 1
                    i = CurrentRow + 1
                    ShowData(CurrentRow)
                    'Con.Close()
                    'Con.Open()
                    ' Dst.Clear()
                    'Dad.Fill(Dst, CurrentRow)
                    ' ShowData(CurrentRow)
                End If
            End While
            MsgBox(CurrentRow)
            MsgBox(i)
    End Sub

    Private Sub Button10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button10.Click
        Dim d1 As Database
        Dim w1 As Workspace
        Dim r1, r2 As Recordset
        w1 = DBEngine.Workspaces(0)
        d1 = w1.OpenDatabase("e:\hail\dbf\acad.mdb")
        r1 = d1.OpenRecordset("std", dbOpenTable)
        r1.Index = "xtno"
        r2 = d1.OpenRecordset("TET", dbOpenTable)
        r2.Index = "A5"
        r1.Edit()
        r2.Edit()
        r1.MoveFirst()
        r2.MoveFirst()
        Do While (r1.EOF = False) And (r2.EOF = False)
            'Do While r1!stno = r2!A5
            r1.AddNew()
            r1!stno = r2!A5
            r1!Name1 = r2!A6
            r1!name2 = r2!A7
            r1!name3 = r2!A7
            r1!fname = r2!A10
            r1!DARS = True
            r1!QLF = r2!A21
            r1!INST = r2!A42
            r1.Update()
        
            r1.MoveNext()
            r2.MoveNext()

        Loop
        r1.Close()
        r2.Close()
        d1.Close()
        Unload(Me)
        subj.Show()
    End Sub

    Private Sub Button11_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button11.Click
        Dim Str As String
        Dim r As Array = {"ا", "ب", "ت", "ث", "ج", "ح", "خ", "د", "ذ", "ر", "ز", "س", "ش", "ص", "ض", "ط", "ظ", "ع", "غ", "ف", "ق", "ك", "ل", "م", "ن", "ه", "و", "ي"}
        Dim i, j, k As Integer
        ProgressBar1.Maximum = 21900
        ProgressBar1.Step = 1

        For i = 0 To 27
            For j = 0 To 27
                For k = 0 To 27
                    If r(i) = r(j) Or r(i) = r(k) Then
                        Str = ""
                    Else
                        Con.Open()

                        Str = "insert into alain2 values("
                        Str += """" & r(i) & "" & r(j) & "" & r(k) & """"
                        Str += ","
                        Str += """" & r(i) & "" & r(j) & "" & r(k) & """"
                        Str += ")"
                        ProgressBar1.PerformStep()
                        ProgressBar1.Show()


                        Cmd = New OleDbCommand(Str, Con)
                        Cmd.ExecuteNonQuery()
                        Dst.Clear()
                        Dad = New OleDbDataAdapter("SELECT * FROM alain ORDER BY root1", Con)
                        Dad.Fill(Dst, "alain2")
                        Con.Close()
                    End If
                Next
            Next
        Next

    End Sub
End Class