Imports System.Data
Imports System.Data.OleDb
Imports System.Data.SqlClient
Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        
        
    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click


        'Dim x As String
        Dim SavInto As New OleDb.OleDbCommand
        Dim SniperConStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source= C:\quran\stem\quran.accdb "
        ' x = CleanWordTextBox.Text
        Dim SniperConn As New OleDbConnection(SniperConStr)
        SniperConn.Open()

        Dim ada As New OleDbDataAdapter("Select * from word", SniperConn)
        Dim ds As New DataSet("quran")
        ada.FillSchema(ds, SchemaType.Source, "word")
        ada.Fill(ds, "word")
        Dim dt As DataTable
        dt = ds.Tables("word")
        Dim rs As DataRow
        rs = dt.Rows.Find(1)
        rs.BeginEdit()
        rs("stem") = rs("CleanWord")
        rs.EndEdit()
        Dim final As New OleDbCommandBuilder(ada)
        ada.Update(ds, "word")
        ' MsgBox("SQL Server updated successfully" & Chr(13) & "Check Server explorer to see changes")
        ' ada.FillSchema(ds, SchemaType.Source, "word")
        'ada.Fill(ds, "word")
        ' SavInto.Connection = SniperConn
        'SavInto.CommandType = CommandType.Text
        'SavInto.CommandText = "UPDATE word "
        'SniperConn.Open()
        'SavInto.ExecuteNonQuery()

        SniperConn.Close()

        MsgBox("تمت عملية الاضآفة بنجآح")

    End Sub

    
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim MyString As String = " Big   "
        MsgBox(MyString)
        Dim TrimString As String = MyString.Trim()
        MsgBox( TrimString)

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim header As String = "* A Short String. *"
        MsgBox(header)
        MsgBox(header.Trim({" "c, "*"c, "."c, "A"c, "S"c}))
    End Sub
End Class
