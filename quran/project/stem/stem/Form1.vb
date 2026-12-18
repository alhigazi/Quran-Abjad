Imports System.Data
Imports System.Data.OleDb
Imports System.Data.DataTable

Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim d1 As New OleDb.OleDbCommand
        Dim ds As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source= C:\quran\project\WindowsApplication1\quran.accdb "
        Dim dc As New OleDbConnection(ds)
        ' Dim dr As DataTable
        'dr.Rows(1)
        d1.Connection = dc
        d1.CommandType = CommandType.Text
        d1.CommandText = "UPDATE tblQuranCleanSimpleWord set stem= CleanWord.Trim() "
        dc.Open()
        d1.ExecuteNonQuery()


        'r1.Index = "name2"
        'r2 = d1.OpenRecordset("std", dbOpenTable)
        'r2.Index = "xind"
        ' dr.MoveFirst()
        'i = 1
        'j = 1
        'Do While r1.EOF = False

        '        If Text7.Text <> "" Then Y1 = Val(Text7) Else Y1 = 200

        'r1.Edit()
        'If r1!mkml = True Then
        'x = 1
        'r1!stno = Val(Text3) * 100000 + x * 10000 + Val(Text2) * 1000 + j
        'j = j + 1
        'r1!shap = 1
        'r1!sp = 1
        'r1.Update()
        'Else
        'x = 0
        '    r1!stno = Val(Text3) * 100000 + x * 10000 + Val(Text2) * 1000 + i
        '   i = i + 1

        'If Val(r1!stno) <= (Val(Text3) * 100000 + x * 10000 + Val(Text2) * 1000 + Y1) Then r1!shap = 1 Else If Val(r1!stno) <= (Val(Text3) * 100000 + x * 10000 + Val(Text2) * 1000 + Y1 * 2) Then r1!shap = 2 Else If Val(r1!stno) <= (Val(Text3) * 100000 + x * 10000 + Val(Text2) * 1000 + Y1 * 3) Then r1!shap = 3 Else If Val(r1!stno) <= (Val(Text3) * 100000 + x * 10000 + Val(Text2) * 1000 + Y1 * 4) Then r1!shap = 4 Else r1!shap = 5
        'r1!sp = 1
        'r1.Update()
        'End If
        'DataGrid1.Refresh()
        'If r1.EOF = False Then r1.MoveNext() Else GoTo 22
        'Loop


        Dim SavInto As New OleDb.OleDbCommand
        Dim SniperConStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source= C:\quran\project\WindowsApplication1\quran.accdb "
        Dim SniperConn As New OleDbConnection(SniperConStr)
        SavInto.Connection = SniperConn
        SavInto.CommandType = CommandType.Text
        SavInto.CommandText = "UPDATE tblQuranCleanSimpleWord set stem= CleanWord.Trim() "
        SniperConn.Open()
        SavInto.ExecuteNonQuery()
        SniperConn.Close()

        MsgBox("تمت عملية الاضآفة بنجآح")

    End Sub


    'Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
    'Dim MyString As String = " Big   "
    '   MsgBox(MyString)
    'Dim TrimString As String = MyString.Trim()
    ' MsgBox(TrimString)

    ' End Sub

    Private Sub Button2_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim oOleDbConnection As System.Data.OleDb.OleDbConnection
        Dim oOleDbCommand As OleDb.OleDbCommand
        Dim oOleDbDataReader As OleDb.OleDbDataReader
        Dim sqlText As String
        Dim index1 As Integer

        Try
            index1 = 0
            'ConnectionString
            oOleDbConnection = New System.Data.OleDb.OleDbConnection()
            oOleDbConnection.ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source= C:\quran\project\stem\quran.accdb"
            oOleDbConnection.Open()

            If oOleDbConnection.State = ConnectionState.Open Then
                sqlText = "select * from word"
                oOleDbCommand = New System.Data.OleDb.OleDbCommand(sqlText, oOleDbConnection)
                oOleDbDataReader = oOleDbCommand.ExecuteReader()
                'oOleDbDataReader.FieldCount
                Do While oOleDbDataReader.Read()
                    'oOleDbDataReader.FieldCount
                    Dim str(oOleDbDataReader.FieldCount - 1) As String
                    For index1 = 0 To oOleDbDataReader.FieldCount - 1 Step 1
                        str(index1) = oOleDbDataReader.GetValue(index1)
                    Next index1
                    Me.DataGridView1.Rows.Add(str)
                    'ComboBox1.Items.Insert(index1, oOleDbDataReader.GetValue(0))
                    index1 = index1 + 1
                Loop

            End If


            oOleDbDataReader = Nothing
            oOleDbCommand = Nothing
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim cn As New ADODB.Connection()
        cn.ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source= C:\quran\stem\quran.accdb"
        cn.Open()
        Dim rs As New ADODB.Recordset()
        'rs.CursorLocation = ADODB.CursorLocationEnum.adUseClient
        'rs.CursorType = ADODB.CursorTypeEnum.adOpenStatic
        'rs.LockType = ADODB.LockTypeEnum.adLockBatchOptimistic
        rs.Open("word", cn)

        Dim da As New System.Data.OleDb.OleDbDataAdapter()
        Dim ds As New DataSet()
        Dim x As String
        da.Fill(ds, rs, "word")
       
        'r2.Index = "xind"
        ' rs.Edit()
        rs.MoveFirst()
        Do While rs.EOF = False


            With rs

                x = .Fields(5).Value
                MsgBox(rs.Fields(5))
                x = x.TrimStart
                .Fields(8).Value = x
               
                rs.Update()
                rs.MoveNext()
                
            End With
        Loop
        MsgBox(ds.Tables(0).Rows.Count.ToString)

        rs.ActiveConnection = Nothing
        cn.Close()
    End Sub
End Class
