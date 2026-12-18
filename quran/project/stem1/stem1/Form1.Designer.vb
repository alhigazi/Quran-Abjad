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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Dim NoLabel As System.Windows.Forms.Label
        Dim SuraIDLabel As System.Windows.Forms.Label
        Dim VerseIDLabel As System.Windows.Forms.Label
        Dim WordIDLabel As System.Windows.Forms.Label
        Dim TashkeelWordLabel As System.Windows.Forms.Label
        Dim CleanWordLabel As System.Windows.Forms.Label
        Dim SejdaLabel As System.Windows.Forms.Label
        Dim RootLabel As System.Windows.Forms.Label
        Dim StemLabel As System.Windows.Forms.Label
        Me.QuranDataSet = New stem.quranDataSet()
        Me.WordBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.WordTableAdapter = New stem.quranDataSetTableAdapters.wordTableAdapter()
        Me.TableAdapterManager = New stem.quranDataSetTableAdapters.TableAdapterManager()
        Me.WordBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorDeleteItem = New System.Windows.Forms.ToolStripButton()
        Me.WordBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.NoTextBox = New System.Windows.Forms.TextBox()
        Me.SuraIDTextBox = New System.Windows.Forms.TextBox()
        Me.VerseIDTextBox = New System.Windows.Forms.TextBox()
        Me.WordIDTextBox = New System.Windows.Forms.TextBox()
        Me.TashkeelWordTextBox = New System.Windows.Forms.TextBox()
        Me.CleanWordTextBox = New System.Windows.Forms.TextBox()
        Me.SejdaTextBox = New System.Windows.Forms.TextBox()
        Me.RootTextBox = New System.Windows.Forms.TextBox()
        Me.StemTextBox = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.ToolStripButton1 = New System.Windows.Forms.ToolStripButton()
        NoLabel = New System.Windows.Forms.Label()
        SuraIDLabel = New System.Windows.Forms.Label()
        VerseIDLabel = New System.Windows.Forms.Label()
        WordIDLabel = New System.Windows.Forms.Label()
        TashkeelWordLabel = New System.Windows.Forms.Label()
        CleanWordLabel = New System.Windows.Forms.Label()
        SejdaLabel = New System.Windows.Forms.Label()
        RootLabel = New System.Windows.Forms.Label()
        StemLabel = New System.Windows.Forms.Label()
        CType(Me.QuranDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WordBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WordBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.WordBindingNavigator.SuspendLayout()
        Me.SuspendLayout()
        '
        'QuranDataSet
        '
        Me.QuranDataSet.DataSetName = "quranDataSet"
        Me.QuranDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'WordBindingSource
        '
        Me.WordBindingSource.DataMember = "word"
        Me.WordBindingSource.DataSource = Me.QuranDataSet
        '
        'WordTableAdapter
        '
        Me.WordTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.ayiaTableAdapter = Nothing
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.lettersHTableAdapter = Nothing
        Me.TableAdapterManager.letterVTableAdapter = Nothing
        Me.TableAdapterManager.rootTableAdapter = Nothing
        Me.TableAdapterManager.suraTableAdapter = Nothing
        Me.TableAdapterManager.tafseerTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = stem.quranDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.wordTableAdapter = Me.WordTableAdapter
        '
        'WordBindingNavigator
        '
        Me.WordBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.WordBindingNavigator.BindingSource = Me.WordBindingSource
        Me.WordBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.WordBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.WordBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.WordBindingNavigatorSaveItem, Me.ToolStripButton1})
        Me.WordBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.WordBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.WordBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.WordBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.WordBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.WordBindingNavigator.Name = "WordBindingNavigator"
        Me.WordBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.WordBindingNavigator.Size = New System.Drawing.Size(324, 25)
        Me.WordBindingNavigator.TabIndex = 0
        Me.WordBindingNavigator.Text = "BindingNavigator1"
        '
        'BindingNavigatorMoveFirstItem
        '
        Me.BindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveFirstItem.Image = CType(resources.GetObject("BindingNavigatorMoveFirstItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveFirstItem.Name = "BindingNavigatorMoveFirstItem"
        Me.BindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveFirstItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveFirstItem.Text = "Move first"
        '
        'BindingNavigatorMovePreviousItem
        '
        Me.BindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMovePreviousItem.Image = CType(resources.GetObject("BindingNavigatorMovePreviousItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMovePreviousItem.Name = "BindingNavigatorMovePreviousItem"
        Me.BindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMovePreviousItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMovePreviousItem.Text = "Move previous"
        '
        'BindingNavigatorSeparator
        '
        Me.BindingNavigatorSeparator.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator.Size = New System.Drawing.Size(6, 25)
        '
        'BindingNavigatorPositionItem
        '
        Me.BindingNavigatorPositionItem.AccessibleName = "Position"
        Me.BindingNavigatorPositionItem.AutoSize = False
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(50, 23)
        Me.BindingNavigatorPositionItem.Text = "0"
        Me.BindingNavigatorPositionItem.ToolTipText = "Current position"
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(35, 15)
        Me.BindingNavigatorCountItem.Text = "of {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Total number of items"
        '
        'BindingNavigatorSeparator1
        '
        Me.BindingNavigatorSeparator1.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator1.Size = New System.Drawing.Size(6, 6)
        '
        'BindingNavigatorMoveNextItem
        '
        Me.BindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveNextItem.Image = CType(resources.GetObject("BindingNavigatorMoveNextItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveNextItem.Name = "BindingNavigatorMoveNextItem"
        Me.BindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveNextItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveNextItem.Text = "Move next"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem.Size = New System.Drawing.Size(23, 20)
        Me.BindingNavigatorMoveLastItem.Text = "Move last"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 6)
        '
        'BindingNavigatorAddNewItem
        '
        Me.BindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorAddNewItem.Image = CType(resources.GetObject("BindingNavigatorAddNewItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorAddNewItem.Name = "BindingNavigatorAddNewItem"
        Me.BindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorAddNewItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorAddNewItem.Text = "Add new"
        '
        'BindingNavigatorDeleteItem
        '
        Me.BindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorDeleteItem.Image = CType(resources.GetObject("BindingNavigatorDeleteItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorDeleteItem.Name = "BindingNavigatorDeleteItem"
        Me.BindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorDeleteItem.Size = New System.Drawing.Size(23, 20)
        Me.BindingNavigatorDeleteItem.Text = "Delete"
        '
        'WordBindingNavigatorSaveItem
        '
        Me.WordBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.WordBindingNavigatorSaveItem.Image = CType(resources.GetObject("WordBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.WordBindingNavigatorSaveItem.Name = "WordBindingNavigatorSaveItem"
        Me.WordBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 23)
        Me.WordBindingNavigatorSaveItem.Text = "Save Data"
        '
        'NoLabel
        '
        NoLabel.AutoSize = True
        NoLabel.Location = New System.Drawing.Point(63, 48)
        NoLabel.Name = "NoLabel"
        NoLabel.Size = New System.Drawing.Size(22, 13)
        NoLabel.TabIndex = 1
        NoLabel.Text = "no:"
        '
        'NoTextBox
        '
        Me.NoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WordBindingSource, "no", True))
        Me.NoTextBox.Location = New System.Drawing.Point(152, 45)
        Me.NoTextBox.Name = "NoTextBox"
        Me.NoTextBox.Size = New System.Drawing.Size(100, 20)
        Me.NoTextBox.TabIndex = 2
        '
        'SuraIDLabel
        '
        SuraIDLabel.AutoSize = True
        SuraIDLabel.Location = New System.Drawing.Point(63, 74)
        SuraIDLabel.Name = "SuraIDLabel"
        SuraIDLabel.Size = New System.Drawing.Size(46, 13)
        SuraIDLabel.TabIndex = 3
        SuraIDLabel.Text = "Sura ID:"
        '
        'SuraIDTextBox
        '
        Me.SuraIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WordBindingSource, "SuraID", True))
        Me.SuraIDTextBox.Location = New System.Drawing.Point(152, 71)
        Me.SuraIDTextBox.Name = "SuraIDTextBox"
        Me.SuraIDTextBox.Size = New System.Drawing.Size(100, 20)
        Me.SuraIDTextBox.TabIndex = 4
        '
        'VerseIDLabel
        '
        VerseIDLabel.AutoSize = True
        VerseIDLabel.Location = New System.Drawing.Point(63, 100)
        VerseIDLabel.Name = "VerseIDLabel"
        VerseIDLabel.Size = New System.Drawing.Size(51, 13)
        VerseIDLabel.TabIndex = 5
        VerseIDLabel.Text = "Verse ID:"
        '
        'VerseIDTextBox
        '
        Me.VerseIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WordBindingSource, "VerseID", True))
        Me.VerseIDTextBox.Location = New System.Drawing.Point(152, 97)
        Me.VerseIDTextBox.Name = "VerseIDTextBox"
        Me.VerseIDTextBox.Size = New System.Drawing.Size(100, 20)
        Me.VerseIDTextBox.TabIndex = 6
        '
        'WordIDLabel
        '
        WordIDLabel.AutoSize = True
        WordIDLabel.Location = New System.Drawing.Point(63, 126)
        WordIDLabel.Name = "WordIDLabel"
        WordIDLabel.Size = New System.Drawing.Size(50, 13)
        WordIDLabel.TabIndex = 7
        WordIDLabel.Text = "Word ID:"
        '
        'WordIDTextBox
        '
        Me.WordIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WordBindingSource, "WordID", True))
        Me.WordIDTextBox.Location = New System.Drawing.Point(152, 123)
        Me.WordIDTextBox.Name = "WordIDTextBox"
        Me.WordIDTextBox.Size = New System.Drawing.Size(100, 20)
        Me.WordIDTextBox.TabIndex = 8
        '
        'TashkeelWordLabel
        '
        TashkeelWordLabel.AutoSize = True
        TashkeelWordLabel.Location = New System.Drawing.Point(63, 152)
        TashkeelWordLabel.Name = "TashkeelWordLabel"
        TashkeelWordLabel.Size = New System.Drawing.Size(83, 13)
        TashkeelWordLabel.TabIndex = 9
        TashkeelWordLabel.Text = "Tashkeel Word:"
        '
        'TashkeelWordTextBox
        '
        Me.TashkeelWordTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WordBindingSource, "TashkeelWord", True))
        Me.TashkeelWordTextBox.Location = New System.Drawing.Point(152, 149)
        Me.TashkeelWordTextBox.Name = "TashkeelWordTextBox"
        Me.TashkeelWordTextBox.Size = New System.Drawing.Size(100, 20)
        Me.TashkeelWordTextBox.TabIndex = 10
        '
        'CleanWordLabel
        '
        CleanWordLabel.AutoSize = True
        CleanWordLabel.Location = New System.Drawing.Point(63, 178)
        CleanWordLabel.Name = "CleanWordLabel"
        CleanWordLabel.Size = New System.Drawing.Size(66, 13)
        CleanWordLabel.TabIndex = 11
        CleanWordLabel.Text = "Clean Word:"
        '
        'CleanWordTextBox
        '
        Me.CleanWordTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WordBindingSource, "CleanWord", True))
        Me.CleanWordTextBox.Location = New System.Drawing.Point(152, 175)
        Me.CleanWordTextBox.Name = "CleanWordTextBox"
        Me.CleanWordTextBox.Size = New System.Drawing.Size(100, 20)
        Me.CleanWordTextBox.TabIndex = 12
        '
        'SejdaLabel
        '
        SejdaLabel.AutoSize = True
        SejdaLabel.Location = New System.Drawing.Point(63, 204)
        SejdaLabel.Name = "SejdaLabel"
        SejdaLabel.Size = New System.Drawing.Size(37, 13)
        SejdaLabel.TabIndex = 13
        SejdaLabel.Text = "Sejda:"
        '
        'SejdaTextBox
        '
        Me.SejdaTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WordBindingSource, "Sejda", True))
        Me.SejdaTextBox.Location = New System.Drawing.Point(152, 201)
        Me.SejdaTextBox.Name = "SejdaTextBox"
        Me.SejdaTextBox.Size = New System.Drawing.Size(100, 20)
        Me.SejdaTextBox.TabIndex = 14
        '
        'RootLabel
        '
        RootLabel.AutoSize = True
        RootLabel.Location = New System.Drawing.Point(63, 230)
        RootLabel.Name = "RootLabel"
        RootLabel.Size = New System.Drawing.Size(33, 13)
        RootLabel.TabIndex = 15
        RootLabel.Text = "Root:"
        '
        'RootTextBox
        '
        Me.RootTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WordBindingSource, "Root", True))
        Me.RootTextBox.Location = New System.Drawing.Point(152, 227)
        Me.RootTextBox.Name = "RootTextBox"
        Me.RootTextBox.Size = New System.Drawing.Size(100, 20)
        Me.RootTextBox.TabIndex = 16
        '
        'StemLabel
        '
        StemLabel.AutoSize = True
        StemLabel.Location = New System.Drawing.Point(63, 256)
        StemLabel.Name = "StemLabel"
        StemLabel.Size = New System.Drawing.Size(32, 13)
        StemLabel.TabIndex = 17
        StemLabel.Text = "stem:"
        '
        'StemTextBox
        '
        Me.StemTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WordBindingSource, "stem", True))
        Me.StemTextBox.Location = New System.Drawing.Point(152, 253)
        Me.StemTextBox.Name = "StemTextBox"
        Me.StemTextBox.Size = New System.Drawing.Size(100, 20)
        Me.StemTextBox.TabIndex = 18
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(0, 28)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 19
        Me.Button1.Text = "Button1"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'ToolStripButton1
        '
        Me.ToolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToolStripButton1.Image = CType(resources.GetObject("ToolStripButton1.Image"), System.Drawing.Image)
        Me.ToolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripButton1.Name = "ToolStripButton1"
        Me.ToolStripButton1.Size = New System.Drawing.Size(23, 22)
        Me.ToolStripButton1.Text = "ToolStripButton1"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(324, 413)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(NoLabel)
        Me.Controls.Add(Me.NoTextBox)
        Me.Controls.Add(SuraIDLabel)
        Me.Controls.Add(Me.SuraIDTextBox)
        Me.Controls.Add(VerseIDLabel)
        Me.Controls.Add(Me.VerseIDTextBox)
        Me.Controls.Add(WordIDLabel)
        Me.Controls.Add(Me.WordIDTextBox)
        Me.Controls.Add(TashkeelWordLabel)
        Me.Controls.Add(Me.TashkeelWordTextBox)
        Me.Controls.Add(CleanWordLabel)
        Me.Controls.Add(Me.CleanWordTextBox)
        Me.Controls.Add(SejdaLabel)
        Me.Controls.Add(Me.SejdaTextBox)
        Me.Controls.Add(RootLabel)
        Me.Controls.Add(Me.RootTextBox)
        Me.Controls.Add(StemLabel)
        Me.Controls.Add(Me.StemTextBox)
        Me.Controls.Add(Me.WordBindingNavigator)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.QuranDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WordBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WordBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.WordBindingNavigator.ResumeLayout(False)
        Me.WordBindingNavigator.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents QuranDataSet As stem.quranDataSet
    Friend WithEvents WordBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents WordTableAdapter As stem.quranDataSetTableAdapters.wordTableAdapter
    Friend WithEvents TableAdapterManager As stem.quranDataSetTableAdapters.TableAdapterManager
    Friend WithEvents WordBindingNavigator As System.Windows.Forms.BindingNavigator
    Friend WithEvents BindingNavigatorAddNewItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorCountItem As System.Windows.Forms.ToolStripLabel
    Friend WithEvents BindingNavigatorDeleteItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveFirstItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents WordBindingNavigatorSaveItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents NoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SuraIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents VerseIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents WordIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TashkeelWordTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CleanWordTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SejdaTextBox As System.Windows.Forms.TextBox
    Friend WithEvents RootTextBox As System.Windows.Forms.TextBox
    Friend WithEvents StemTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents ToolStripButton1 As System.Windows.Forms.ToolStripButton

End Class
