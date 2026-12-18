Imports System.Data.OleDb
Imports System.String
Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim Str As String
        Dim r As Array = {"ا", "ب", "ت", "ث", "ج", "ح", "خ", "د", "ذ", "ر", "ز", "س", "ش", "ص", "ض", "ط", "ظ", "ع", "غ", "ف", "ق", "ك", "ل", "م", "ن", "ه", "و", "ي"}
        Dim i, j, k As Integer
        ProgressBar1.Maximum = 21900
        ProgressBar1.Step = 100

        For i = 0 To 27
            For j = 0 To 27
                For k = 0 To 27
                    If r(i) = r(j) Or r(j) = r(k) Then
                        Str = ""
                    Else
                        Con.Open()

                        Str = "insert into alain1 values("
                        Str += """" & r(i) & "" & r(j) & "" & r(k) & """"
                        Str += ","
                        Str += """" & r(i) & "" & r(j) & "" & r(k) & """"
                        Str += ")"
                        ProgressBar1.PerformStep()
                        ProgressBar1.Show()


                        Cmd = New OleDbCommand(Str, Con)
                        Cmd.ExecuteNonQuery()
                        Dst.Clear()
                        Dad = New OleDbDataAdapter("SELECT * FROM alain1 ORDER BY ind", Con)
                        Dad.Fill(Dst, "alain1")
                        Con.Close()
                    End If
                Next
            Next
        Next
        MsgBox("finish")



    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Con.Open()
        Dad = New OleDbDataAdapter("SELECT * FROM alain2 ORDER BY ind", Con)
        Dad.Fill(Dst, "alain2")

        Con.Close()
        Dim Str, s As String
        Dim i, j As Integer
        i = CurrentRow
        j = Dst.Tables("alain2").Rows.count - 1
        Try

            Con.Open()
            While i <> j

                s = Dst.Tables("alain2").Rows(CurrentRow)("root")
                Str = LSet(s, 1) & "ا" & Mid(s, 2)
                Dst.tables("alain2").rows(CurrentRow)("faail") = Str
                Str = "م" & LSet(s, 1) & "ا" & Mid(s, 2)
                Dst.tables("alain2").rows(CurrentRow)("mfaail") = Str

                Str = LSet(s, 2) & "و" & Mid(s, 3)
                Dst.tables("alain2").rows(CurrentRow)("faool") = Str
                Str = "م" & LSet(s, 2) & "و" & Mid(s, 3)
                Dst.tables("alain2").rows(CurrentRow)("mfaool") = Str

                Str = LSet(s, 2) & "ي" & Mid(s, 3)
                Dst.tables("alain2").rows(CurrentRow)("faiil") = Str
                Str = "م" & LSet(s, 2) & "ي" & Mid(s, 3)
                Dst.tables("alain2").rows(CurrentRow)("mfaiil") = Str


                Str = "ي" & s
                Dst.tables("alain2").rows(CurrentRow)("yfal") = Str


                Str = "ت" & s
                Dst.tables("alain2").rows(CurrentRow)("tfal") = Str

                Dim comd As New OleDbCommandBuilder(Dad)
                Dad.Update(Dst, "alain2")
                CurrentRow += 1
                i += 1
            End While

            Dad.Fill(Dst, "alain2")

            MsgBox("Updated Successfully...")
        Catch ex As Exception
            MsgBox(ex.Message & "," & ex.Source)
        End Try
        Me.Close()
    End Sub
End Class
