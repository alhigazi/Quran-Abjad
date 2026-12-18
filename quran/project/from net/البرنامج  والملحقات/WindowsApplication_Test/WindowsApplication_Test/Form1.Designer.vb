<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim ID1Label As System.Windows.Forms.Label
        Dim Name1Label As System.Windows.Forms.Label
        Dim CityIDLabel As System.Windows.Forms.Label
        Me.Db_TestDataSet = New WindowsApplication_Test.db_TestDataSet()
        Me.T_Test1BindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.T_Test1TableAdapter = New WindowsApplication_Test.db_TestDataSetTableAdapters.T_Test1TableAdapter()
        Me.TableAdapterManager = New WindowsApplication_Test.db_TestDataSetTableAdapters.TableAdapterManager()
        Me.T_Test2TableAdapter = New WindowsApplication_Test.db_TestDataSetTableAdapters.T_Test2TableAdapter()
        Me.ID1TextBox = New System.Windows.Forms.TextBox()
        Me.Name1TextBox = New System.Windows.Forms.TextBox()
        Me.CityIDComboBox = New System.Windows.Forms.ComboBox()
        Me.T_Test2BindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.T_Test1DataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.Button6 = New System.Windows.Forms.Button()
        Me.Button7 = New System.Windows.Forms.Button()
        Me.Button8 = New System.Windows.Forms.Button()
        Me.Button9 = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Button13 = New System.Windows.Forms.Button()
        Me.Button12 = New System.Windows.Forms.Button()
        Me.Button11 = New System.Windows.Forms.Button()
        Me.Button10 = New System.Windows.Forms.Button()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.Button14 = New System.Windows.Forms.Button()
        Me.FillBy101ToolStrip = New System.Windows.Forms.ToolStrip()
        Me.Name1ToolStripLabel = New System.Windows.Forms.ToolStripLabel()
        Me.Name1ToolStripTextBox = New System.Windows.Forms.ToolStripTextBox()
        Me.FillBy101ToolStripButton = New System.Windows.Forms.ToolStripButton()
        ID1Label = New System.Windows.Forms.Label()
        Name1Label = New System.Windows.Forms.Label()
        CityIDLabel = New System.Windows.Forms.Label()
        CType(Me.Db_TestDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.T_Test1BindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.T_Test2BindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.T_Test1DataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.FillBy101ToolStrip.SuspendLayout()
        Me.SuspendLayout()
        '
        'ID1Label
        '
        ID1Label.AutoSize = True
        ID1Label.Location = New System.Drawing.Point(24, 50)
        ID1Label.Name = "ID1Label"
        ID1Label.Size = New System.Drawing.Size(18, 13)
        ID1Label.TabIndex = 1
        ID1Label.Text = "ID"
        '
        'Name1Label
        '
        Name1Label.AutoSize = True
        Name1Label.Location = New System.Drawing.Point(24, 76)
        Name1Label.Name = "Name1Label"
        Name1Label.Size = New System.Drawing.Size(34, 13)
        Name1Label.TabIndex = 3
        Name1Label.Text = "Name"
        '
        'CityIDLabel
        '
        CityIDLabel.AutoSize = True
        CityIDLabel.Location = New System.Drawing.Point(24, 102)
        CityIDLabel.Name = "CityIDLabel"
        CityIDLabel.Size = New System.Drawing.Size(26, 13)
        CityIDLabel.TabIndex = 5
        CityIDLabel.Text = "City"
        '
        'Db_TestDataSet
        '
        Me.Db_TestDataSet.DataSetName = "db_TestDataSet"
        Me.Db_TestDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'T_Test1BindingSource
        '
        Me.T_Test1BindingSource.DataMember = "T_Test1"
        Me.T_Test1BindingSource.DataSource = Me.Db_TestDataSet
        '
        'T_Test1TableAdapter
        '
        Me.T_Test1TableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.T_Test1TableAdapter = Me.T_Test1TableAdapter
        Me.TableAdapterManager.T_Test2TableAdapter = Me.T_Test2TableAdapter
        Me.TableAdapterManager.UpdateOrder = WindowsApplication_Test.db_TestDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'T_Test2TableAdapter
        '
        Me.T_Test2TableAdapter.ClearBeforeFill = True
        '
        'ID1TextBox
        '
        Me.ID1TextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.T_Test1BindingSource, "ID1", True))
        Me.ID1TextBox.Location = New System.Drawing.Point(74, 47)
        Me.ID1TextBox.Name = "ID1TextBox"
        Me.ID1TextBox.Size = New System.Drawing.Size(172, 20)
        Me.ID1TextBox.TabIndex = 2
        '
        'Name1TextBox
        '
        Me.Name1TextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.T_Test1BindingSource, "Name1", True))
        Me.Name1TextBox.Location = New System.Drawing.Point(74, 73)
        Me.Name1TextBox.Name = "Name1TextBox"
        Me.Name1TextBox.Size = New System.Drawing.Size(172, 20)
        Me.Name1TextBox.TabIndex = 4
        '
        'CityIDComboBox
        '
        Me.CityIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.T_Test1BindingSource, "CityID", True))
        Me.CityIDComboBox.DataSource = Me.T_Test2BindingSource
        Me.CityIDComboBox.DisplayMember = "CityName"
        Me.CityIDComboBox.FormattingEnabled = True
        Me.CityIDComboBox.Location = New System.Drawing.Point(74, 99)
        Me.CityIDComboBox.Name = "CityIDComboBox"
        Me.CityIDComboBox.Size = New System.Drawing.Size(172, 21)
        Me.CityIDComboBox.TabIndex = 6
        Me.CityIDComboBox.ValueMember = "CityID"
        '
        'T_Test2BindingSource
        '
        Me.T_Test2BindingSource.DataMember = "T_Test2"
        Me.T_Test2BindingSource.DataSource = Me.Db_TestDataSet
        '
        'T_Test1DataGridView
        '
        Me.T_Test1DataGridView.AutoGenerateColumns = False
        Me.T_Test1DataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.T_Test1DataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3})
        Me.T_Test1DataGridView.DataSource = Me.T_Test1BindingSource
        Me.T_Test1DataGridView.Location = New System.Drawing.Point(74, 164)
        Me.T_Test1DataGridView.Name = "T_Test1DataGridView"
        Me.T_Test1DataGridView.Size = New System.Drawing.Size(328, 220)
        Me.T_Test1DataGridView.TabIndex = 7
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "ID1"
        Me.DataGridViewTextBoxColumn1.HeaderText = "ID1"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn1.Width = 50
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "Name1"
        Me.DataGridViewTextBoxColumn2.HeaderText = "Name1"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "CityID"
        Me.DataGridViewTextBoxColumn3.DataSource = Me.T_Test2BindingSource
        Me.DataGridViewTextBoxColumn3.DisplayMember = "CityName"
        Me.DataGridViewTextBoxColumn3.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.DataGridViewTextBoxColumn3.HeaderText = "CityID"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DataGridViewTextBoxColumn3.ValueMember = "CityID"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(208, 126)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(38, 23)
        Me.Button1.TabIndex = 8
        Me.Button1.Text = ">>"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(164, 126)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(38, 23)
        Me.Button2.TabIndex = 9
        Me.Button2.Text = "<"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(120, 126)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(38, 23)
        Me.Button3.TabIndex = 10
        Me.Button3.Text = ">"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.Location = New System.Drawing.Point(76, 126)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(38, 23)
        Me.Button4.TabIndex = 11
        Me.Button4.Text = "<<"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'Button5
        '
        Me.Button5.Location = New System.Drawing.Point(312, 44)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(75, 23)
        Me.Button5.TabIndex = 12
        Me.Button5.Text = "Add"
        Me.Button5.UseVisualStyleBackColor = True
        '
        'Button6
        '
        Me.Button6.Location = New System.Drawing.Point(312, 73)
        Me.Button6.Name = "Button6"
        Me.Button6.Size = New System.Drawing.Size(75, 23)
        Me.Button6.TabIndex = 13
        Me.Button6.Text = "Save"
        Me.Button6.UseVisualStyleBackColor = True
        '
        'Button7
        '
        Me.Button7.Location = New System.Drawing.Point(312, 102)
        Me.Button7.Name = "Button7"
        Me.Button7.Size = New System.Drawing.Size(75, 23)
        Me.Button7.TabIndex = 14
        Me.Button7.Text = "Delete"
        Me.Button7.UseVisualStyleBackColor = True
        '
        'Button8
        '
        Me.Button8.Location = New System.Drawing.Point(249, 100)
        Me.Button8.Name = "Button8"
        Me.Button8.Size = New System.Drawing.Size(26, 23)
        Me.Button8.TabIndex = 15
        Me.Button8.UseVisualStyleBackColor = True
        '
        'Button9
        '
        Me.Button9.Location = New System.Drawing.Point(468, 28)
        Me.Button9.Name = "Button9"
        Me.Button9.Size = New System.Drawing.Size(75, 23)
        Me.Button9.TabIndex = 16
        Me.Button9.Text = "Find"
        Me.Button9.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Button13)
        Me.GroupBox1.Controls.Add(Me.Button12)
        Me.GroupBox1.Controls.Add(Me.Button11)
        Me.GroupBox1.Controls.Add(Me.Button10)
        Me.GroupBox1.Controls.Add(Me.TextBox1)
        Me.GroupBox1.Controls.Add(Me.ComboBox1)
        Me.GroupBox1.Location = New System.Drawing.Point(413, 57)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(183, 181)
        Me.GroupBox1.TabIndex = 17
        Me.GroupBox1.TabStop = False
        '
        'Button13
        '
        Me.Button13.Location = New System.Drawing.Point(12, 142)
        Me.Button13.Name = "Button13"
        Me.Button13.Size = New System.Drawing.Size(75, 23)
        Me.Button13.TabIndex = 26
        Me.Button13.Text = "Print All"
        Me.Button13.UseVisualStyleBackColor = True
        '
        'Button12
        '
        Me.Button12.Location = New System.Drawing.Point(93, 142)
        Me.Button12.Name = "Button12"
        Me.Button12.Size = New System.Drawing.Size(75, 23)
        Me.Button12.TabIndex = 25
        Me.Button12.Text = "Print"
        Me.Button12.UseVisualStyleBackColor = True
        '
        'Button11
        '
        Me.Button11.Location = New System.Drawing.Point(55, 99)
        Me.Button11.Name = "Button11"
        Me.Button11.Size = New System.Drawing.Size(75, 23)
        Me.Button11.TabIndex = 24
        Me.Button11.Text = "Update"
        Me.Button11.UseVisualStyleBackColor = True
        '
        'Button10
        '
        Me.Button10.Location = New System.Drawing.Point(55, 70)
        Me.Button10.Name = "Button10"
        Me.Button10.Size = New System.Drawing.Size(75, 23)
        Me.Button10.TabIndex = 23
        Me.Button10.Text = "Find Now"
        Me.Button10.UseVisualStyleBackColor = True
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(11, 44)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(147, 20)
        Me.TextBox1.TabIndex = 22
        '
        'ComboBox1
        '
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Items.AddRange(New Object() {"ID", "Name", "City"})
        Me.ComboBox1.Location = New System.Drawing.Point(11, 18)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(147, 21)
        Me.ComboBox1.TabIndex = 21
        '
        'Button14
        '
        Me.Button14.Location = New System.Drawing.Point(468, 244)
        Me.Button14.Name = "Button14"
        Me.Button14.Size = New System.Drawing.Size(75, 23)
        Me.Button14.TabIndex = 18
        Me.Button14.Text = "Close"
        Me.Button14.UseVisualStyleBackColor = True
        '
        'FillBy101ToolStrip
        '
        Me.FillBy101ToolStrip.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.Name1ToolStripLabel, Me.Name1ToolStripTextBox, Me.FillBy101ToolStripButton})
        Me.FillBy101ToolStrip.Location = New System.Drawing.Point(0, 0)
        Me.FillBy101ToolStrip.Name = "FillBy101ToolStrip"
        Me.FillBy101ToolStrip.Size = New System.Drawing.Size(625, 25)
        Me.FillBy101ToolStrip.TabIndex = 19
        Me.FillBy101ToolStrip.Text = "FillBy101ToolStrip"
        Me.FillBy101ToolStrip.Visible = False
        '
        'Name1ToolStripLabel
        '
        Me.Name1ToolStripLabel.Name = "Name1ToolStripLabel"
        Me.Name1ToolStripLabel.Size = New System.Drawing.Size(48, 22)
        Me.Name1ToolStripLabel.Text = "Name1:"
        '
        'Name1ToolStripTextBox
        '
        Me.Name1ToolStripTextBox.Name = "Name1ToolStripTextBox"
        Me.Name1ToolStripTextBox.Size = New System.Drawing.Size(100, 25)
        '
        'FillBy101ToolStripButton
        '
        Me.FillBy101ToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.FillBy101ToolStripButton.Name = "FillBy101ToolStripButton"
        Me.FillBy101ToolStripButton.Size = New System.Drawing.Size(57, 22)
        Me.FillBy101ToolStripButton.Text = "FillBy101"
        Me.FillBy101ToolStripButton.Visible = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(625, 407)
        Me.Controls.Add(Me.FillBy101ToolStrip)
        Me.Controls.Add(Me.Button14)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Button9)
        Me.Controls.Add(Me.Button8)
        Me.Controls.Add(Me.Button7)
        Me.Controls.Add(Me.Button6)
        Me.Controls.Add(Me.Button5)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.T_Test1DataGridView)
        Me.Controls.Add(ID1Label)
        Me.Controls.Add(Me.ID1TextBox)
        Me.Controls.Add(Name1Label)
        Me.Controls.Add(Me.Name1TextBox)
        Me.Controls.Add(CityIDLabel)
        Me.Controls.Add(Me.CityIDComboBox)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.Db_TestDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.T_Test1BindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.T_Test2BindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.T_Test1DataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.FillBy101ToolStrip.ResumeLayout(False)
        Me.FillBy101ToolStrip.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Db_TestDataSet As WindowsApplication_Test.db_TestDataSet
    Friend WithEvents T_Test1BindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents T_Test1TableAdapter As WindowsApplication_Test.db_TestDataSetTableAdapters.T_Test1TableAdapter
    Friend WithEvents TableAdapterManager As WindowsApplication_Test.db_TestDataSetTableAdapters.TableAdapterManager
    Friend WithEvents ID1TextBox As System.Windows.Forms.TextBox
    Friend WithEvents Name1TextBox As System.Windows.Forms.TextBox
    Friend WithEvents CityIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents T_Test1DataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents Button5 As System.Windows.Forms.Button
    Friend WithEvents Button6 As System.Windows.Forms.Button
    Friend WithEvents Button7 As System.Windows.Forms.Button
    Friend WithEvents Button8 As System.Windows.Forms.Button
    Friend WithEvents Button9 As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Button11 As System.Windows.Forms.Button
    Friend WithEvents Button10 As System.Windows.Forms.Button
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents ComboBox1 As System.Windows.Forms.ComboBox
    Friend WithEvents T_Test2TableAdapter As WindowsApplication_Test.db_TestDataSetTableAdapters.T_Test2TableAdapter
    Friend WithEvents T_Test2BindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents Button13 As System.Windows.Forms.Button
    Friend WithEvents Button12 As System.Windows.Forms.Button
    Friend WithEvents Button14 As System.Windows.Forms.Button
    Friend WithEvents FillBy101ToolStrip As System.Windows.Forms.ToolStrip
    Friend WithEvents Name1ToolStripLabel As System.Windows.Forms.ToolStripLabel
    Friend WithEvents Name1ToolStripTextBox As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents FillBy101ToolStripButton As System.Windows.Forms.ToolStripButton
    Friend WithEvents DataGridViewTextBoxColumn1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewComboBoxColumn

End Class
