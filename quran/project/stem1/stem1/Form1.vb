Public Class Form1

    Private Sub WordBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles WordBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.WordBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.QuranDataSet)

    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'QuranDataSet.word' table. You can move, or remove it, as needed.
        Me.WordTableAdapter.Fill(Me.QuranDataSet.word)
        StemTextBox.Text = CleanWordTextBox.Text.Trim("ا")
    End Sub

    Private Sub CleanWordTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CleanWordTextBox.TextChanged
        StemTextBox.Refresh()
        StemTextBox.Text = CleanWordTextBox.Text.Trim("ا")

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

        Me.Validate()
        Me.WordBindingSource.EndEdit()
        Me.StemTextBox.Text = Me.CleanWordTextBox.Text
        Me.TableAdapterManager.UpdateAll(Me.QuranDataSet)

    End Sub

    Private Sub BindingNavigatorMoveNextItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BindingNavigatorMoveNextItem.Click

    End Sub
End Class
