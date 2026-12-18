Public Class Form1

    Private Sub T_Test1BindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Validate()
        Me.T_Test1BindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.Db_TestDataSet)

    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'Db_TestDataSet.T_Test2' table. You can move, or remove it, as needed.
        Me.T_Test2TableAdapter.Fill(Me.Db_TestDataSet.T_Test2)
        'TODO: This line of code loads data into the 'Db_TestDataSet.T_Test1' table. You can move, or remove it, as needed.
        Me.T_Test1TableAdapter.Fill(Me.Db_TestDataSet.T_Test1)
        GroupBox1.Visible = False
        Button14.Visible = False
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        T_Test1BindingSource.MoveFirst()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        T_Test1BindingSource.MoveNext()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        T_Test1BindingSource.MovePrevious()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        T_Test1BindingSource.MoveLast()
    End Sub

    Private Sub Button8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button8.Click
        Form2.ShowDialog()
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        T_Test1BindingSource.AddNew()
    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        T_Test1BindingSource.RemoveCurrent()
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        Try
            Me.Validate()
            Me.T_Test1BindingSource.EndEdit()
            Me.TableAdapterManager.UpdateAll(Me.Db_TestDataSet)
        Catch ex As Exception
            MessageBox.Show("Please Take sure ?")
        End Try

    End Sub

    Private Sub Button9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button9.Click
        GroupBox1.Visible = True
        Button14.Visible = True
        Button9.Visible = False
    End Sub

    Private Sub Button14_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button14.Click
        GroupBox1.Visible = False
        Button14.Visible = False
        Button9.Visible = True
        Me.T_Test1TableAdapter.Fill(Me.Db_TestDataSet.T_Test1)
    End Sub

    Private Sub Button11_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button11.Click
        Me.T_Test1TableAdapter.Fill(Me.Db_TestDataSet.T_Test1)
    End Sub

    Private Sub Button10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button10.Click
        Select Case ComboBox1.Text
            Case "ID"
                Try
                    Me.T_Test1TableAdapter.FillBy102(Me.Db_TestDataSet.T_Test1, TextBox1.Text)
                Catch ex As System.Exception
                    System.Windows.Forms.MessageBox.Show(ex.Message)
                End Try
            Case "Name"
                Try
                    Me.T_Test1TableAdapter.FillBy101(Me.Db_TestDataSet.T_Test1, TextBox1.Text)
                Catch ex As System.Exception
                    System.Windows.Forms.MessageBox.Show(ex.Message)
                End Try
            Case "City"
                Try
                    Me.T_Test1TableAdapter.FillBy103(Me.Db_TestDataSet.T_Test1, TextBox1.Text)
                Catch ex As System.Exception
                    System.Windows.Forms.MessageBox.Show(ex.Message)
                End Try
        End Select
    End Sub

    
    Private Sub FillBy101ToolStripButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FillBy101ToolStripButton.Click
        Try
            Me.T_Test1TableAdapter.FillBy101(Me.Db_TestDataSet.T_Test1, Name1ToolStripTextBox.Text)
        Catch ex As System.Exception
            System.Windows.Forms.MessageBox.Show(ex.Message)
        End Try

    End Sub
End Class
