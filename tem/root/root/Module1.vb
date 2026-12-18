Imports System.Data.OleDb

Module Module1
    Public Con As OleDbConnection = New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0; Data Source= c:\root\root.mdb")
    Public Dad, Dad1 As OleDbDataAdapter
    Public Drd, Drd1 As OleDbDataReader
    Public Cmd, Cmd1 As OleDbCommand
    Public Dst = New DataSet
    Public Dst1 = New DataSet
    Public drw, drw1 As DataRow
    Public dt, dt1 As DataTable
    Public CurrentRow, CurrentRow1 As Integer
End Module
