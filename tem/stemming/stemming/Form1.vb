Imports System.Data.OleDb
Imports System.String
Imports System.IO
Imports System.Reflection
Imports System.Linq
Imports System.Xml.Linq

Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Con.Open()
        Dad = New OleDbDataAdapter("SELECT * FROM qran ORDER BY word", Con)
        Dad.Fill(Dst, "qran")

        Con.Close()
        Dim Str, s As String
        Dim i, j As Integer
        i = CurrentRow
        j = Dst.Tables("qran").Rows.count - 1
        Try

            Con.Open()
            While i <> j

                s = Dst.Tables("qran").Rows(CurrentRow)("word")
                Str = s.Trim({"ا"c, "ل"c, "ت"c, "ي"c, "و"c, "ن"c})
                Dst.tables("qran").rows(CurrentRow)("stem") = Str

                Dim comd As New OleDbCommandBuilder(Dad)

                Dad.Update(Dst, "qran")
                CurrentRow += 1
                i += 1
            End While

            Dad.Fill(Dst, "qran")
           
            MsgBox("Updated Successfully...")
        Catch ex As Exception
            MsgBox(ex.Message & "," & ex.Source)
        End Try
        If CurrentRow = Dst.Tables("qran").Rows.Count - 1 Then
            MsgBox("Last Record is Reached!!!")

        Else
            CurrentRow += 1
            i = CurrentRow + 1


        End If

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Con.Open()
        Dad = New OleDbDataAdapter("SELECT * FROM news ORDER BY word", Con)
        Dad.Fill(Dst, "news")

        Con.Close()
        Dim Str, s As String
        Dim i, j As Integer
        i = CurrentRow
        j = Dst.Tables("news").Rows.count - 1
        Try

            Con.Open()
            While i <> j

                s = Dst.Tables("news").Rows(CurrentRow)("word")
                Str = s.Trim({"ا"c, "ل"c, "ت"c, "ي"c, "و"c, "ن"c})
                Dst.tables("news").rows(CurrentRow)("stem") = Str

                Dim comd As New OleDbCommandBuilder(Dad)

                Dad.Update(Dst, "news")
                CurrentRow += 1
                i += 1
            End While

            Dad.Fill(Dst, "news")

            MsgBox("Updated Successfully...")
        Catch ex As Exception
            MsgBox(ex.Message & "," & ex.Source)
        End Try
        If CurrentRow = Dst.Tables("news").Rows.Count - 1 Then
            MsgBox("Last Record is Reached!!!")

        Else
            CurrentRow += 1
            i = CurrentRow + 1


        End If
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Con.Open()
        Dad = New OleDbDataAdapter("SELECT * FROM word ORDER BY ind", Con)
        Dad.Fill(Dst, "word")

        Con.Close()
        Dim Str, s As String
        Dim i, j As Integer
        i = CurrentRow
        j = Dst.Tables("word").Rows.count - 1
        Try

            Con.Open()
            While i <> j

                s = Dst.Tables("word").Rows(CurrentRow)("CleanWord")
                Str = s.Trim({"ا"c, "ل"c, "ت"c, "ي"c, "و"c, "ن"c})
                Dst.tables("word").rows(CurrentRow)("stem") = Str

                Dim comd As New OleDbCommandBuilder(Dad)

                Dad.Update(Dst, "word")
                CurrentRow += 1
                i += 1
            End While

            Dad.Fill(Dst, "word")

            MsgBox("Updated Successfully...")
        Catch ex As Exception
            MsgBox(ex.Message & "," & ex.Source)
        End Try
        If CurrentRow = Dst.Tables("word").Rows.Count - 1 Then
            MsgBox("Last Record is Reached!!!")

        Else
            CurrentRow += 1
            i = CurrentRow + 1


        End If
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Con.Open()
        Dad = New OleDbDataAdapter("SELECT * FROM word ORDER BY ind", Con)
        Dad.Fill(Dst, "word")
        Dim nameN() As String = {"نوح", "لله", "محمد", "ابراهيم", "موسى", "عيسى", "يوسف", "يعقوب", "الله"}
        Dim nameI() As String = {"لذالك", "أولائك", "تلك", "تانك", "ذانك", "ذاك", "ذلك", "هؤلاء", "هاتان", "هذان", "هذه", "هذا"}
        Dim nameM() As String = {"ما", "من", "اللاتي", "اللذين", "اللتان", "اللذان", "اللتي", "الذي", "والذين", "والذي", "للذين"}
        Dim prep() As String = {"على", "عليهم", "في", "ب"}
        Con.Close()
        Dim Str, s As String
        Dim n, i, j As Integer
        i = CurrentRow
        j = Dst.Tables("word").Rows.count - 1
        Try
            Con.Open()
            '  name.Any()
            While i <> j

                s = Dst.Tables("word").Rows(CurrentRow)("CleanWord")
                If Len(s) > 4 Then
                    Str = s.Trim({"ا"c, "ل"c, "ت"c, "ي"c, "و"c, "ن"c})
                    Dst.tables("word").rows(CurrentRow)("stem") = Str
                    Dst.tables("word").rows(CurrentRow)("root") = ""
                    If s.First = "و" Then Dst.tables("word").rows(CurrentRow)("root") = s

                Else
                    Dst.tables("word").rows(CurrentRow)("stem") = s
                End If

                For n = 0 To 8
                    If s = nameN(n) Then
                        Dst.tables("word").rows(CurrentRow)("nameN") = s
                        Dst.tables("word").rows(CurrentRow)("stem") = s
                        If s = "الله" Or s = "لله" Then Dst.tables("word").rows(CurrentRow)("stem") = "إله"
                    End If

                Next
                For n = 0 To 11
                    If s = nameI(n) Then
                        Dst.tables("word").rows(CurrentRow)("nameI") = s
                        Dst.tables("word").rows(CurrentRow)("stem") = ""
                    End If

                Next
                For n = 0 To 10
                    If s = nameM(n) Then
                        Dst.tables("word").rows(CurrentRow)("nameM") = s
                        Dst.tables("word").rows(CurrentRow)("stem") = ""
                    End If

                Next
                For n = 0 To 3
                    If s = prep(n) Then
                        Dst.tables("word").rows(CurrentRow)("prep") = s
                        Dst.tables("word").rows(CurrentRow)("stem") = ""
                    End If
                Next
                Dim comd As New OleDbCommandBuilder(Dad)

                Dad.Update(Dst, "word")
                CurrentRow += 1
                i += 1
            End While

            Dad.Fill(Dst, "word")

            MsgBox("Updated Successfully...")
        Catch ex As Exception
            MsgBox(ex.Message & "," & ex.Source)
        End Try
        If CurrentRow = Dst.Tables("word").Rows.Count - 1 Then
            MsgBox("Last Record is Reached!!!")

        Else
            CurrentRow += 1
            i = CurrentRow + 1


        End If
    End Sub
End Class
