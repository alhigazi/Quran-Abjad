Public Class Form2

    Private Sub T_Test2BindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles T_Test2BindingNavigatorSaveItem.Click
        Me.Validate()
        Me.T_Test2BindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.Db_TestDataSet)
        Form1.T_Test2TableAdapter.Fill(Form1.Db_TestDataSet.T_Test2)
    End Sub

    Private Sub Form2_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'Db_TestDataSet.T_Test2' table. You can move, or remove it, as needed.
        Me.T_Test2TableAdapter.Fill(Me.Db_TestDataSet.T_Test2)
        Form1.T_Test2TableAdapter.Fill(Form1.Db_TestDataSet.T_Test2)
    End Sub
End Class