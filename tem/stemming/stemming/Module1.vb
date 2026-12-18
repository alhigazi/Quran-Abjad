Imports System.Data.OleDb
Module Module1
    Public Con As OleDbConnection = New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0; Data Source= c:\quran\data\fatiha.accdb")
    Public Dad As OleDbDataAdapter
    Public Drd As OleDbDataReader
    Public Cmd As OleDbCommand
    Public Dst = New DataSet
    Public CurrentRow As Integer
End Module
