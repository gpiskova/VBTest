    Friend WithEvents btnDelete As System.Windows.Forms.Button
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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

    Friend WithEvents labelStart As System.Windows.Forms.Label
    Friend WithEvents labelEnd As System.Windows.Forms.Label
    Friend WithEvents dateStart As System.Windows.Forms.DateTimePicker
    Friend WithEvents dateEnd As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnAdd As System.Windows.Forms.Button
    Friend WithEvents listPeriods As System.Windows.Forms.ListBox
    Friend WithEvents btnCalculate As System.Windows.Forms.Button
    Friend WithEvents txtResult As System.Windows.Forms.TextBox
    Friend WithEvents labelResult As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.labelStart = New System.Windows.Forms.Label()
        Me.labelEnd = New System.Windows.Forms.Label()
        Me.dateStart = New System.Windows.Forms.DateTimePicker()
        Me.dateEnd = New System.Windows.Forms.DateTimePicker()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.listPeriods = New System.Windows.Forms.ListBox()
        Me.btnCalculate = New System.Windows.Forms.Button()
        Me.txtResult = New System.Windows.Forms.TextBox()
        Me.labelResult = New System.Windows.Forms.Label()
        Me.btnDelete = New System.Windows.Forms.Button()
    ' Бутон за изтриване
    Me.btnDelete.Location = New System.Drawing.Point(350, 250)
    Me.btnDelete.Name = "btnDelete"
    Me.btnDelete.Size = New System.Drawing.Size(120, 35)
    Me.btnDelete.Text = "Изтрий период"
    Me.btnDelete.UseVisualStyleBackColor = True

        ' Начална дата
        Me.labelStart.AutoSize = True
        Me.labelStart.Location = New System.Drawing.Point(30, 30)
        Me.labelStart.Name = "labelStart"
        Me.labelStart.Size = New System.Drawing.Size(90, 15)
        Me.labelStart.Text = "Начална дата:"

        Me.dateStart.Location = New System.Drawing.Point(130, 25)
        Me.dateStart.Name = "dateStart"
        Me.dateStart.Size = New System.Drawing.Size(200, 23)

        ' Крайна дата
        Me.labelEnd.AutoSize = True
        Me.labelEnd.Location = New System.Drawing.Point(30, 70)
        Me.labelEnd.Name = "labelEnd"
        Me.labelEnd.Size = New System.Drawing.Size(85, 15)
        Me.labelEnd.Text = "Крайна дата:"

        Me.dateEnd.Location = New System.Drawing.Point(130, 65)
        Me.dateEnd.Name = "dateEnd"
        Me.dateEnd.Size = New System.Drawing.Size(200, 23)

        ' Бутон за добавяне
        Me.btnAdd.Location = New System.Drawing.Point(350, 45)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(120, 30)
        Me.btnAdd.Text = "Добави период"
        Me.btnAdd.UseVisualStyleBackColor = True

        ' Списък с периоди
        Me.listPeriods.FormattingEnabled = True
        Me.listPeriods.ItemHeight = 15
        Me.listPeriods.Location = New System.Drawing.Point(30, 110)
        Me.listPeriods.Name = "listPeriods"
        Me.listPeriods.Size = New System.Drawing.Size(440, 124)

        ' Бутон за изчисляване
        Me.btnCalculate.Location = New System.Drawing.Point(30, 250)
        Me.btnCalculate.Name = "btnCalculate"
        Me.btnCalculate.Size = New System.Drawing.Size(180, 35)
        Me.btnCalculate.Text = "Изчисли общ стаж"
        Me.btnCalculate.UseVisualStyleBackColor = True

        ' Резултат
        Me.labelResult.AutoSize = True
        Me.labelResult.Location = New System.Drawing.Point(30, 310)
        Me.labelResult.Name = "labelResult"
        Me.labelResult.Size = New System.Drawing.Size(110, 15)
        Me.labelResult.Text = "Общ трудов стаж:"

        Me.txtResult.Location = New System.Drawing.Point(150, 305)
        Me.txtResult.Name = "txtResult"
        Me.txtResult.ReadOnly = True
        Me.txtResult.Size = New System.Drawing.Size(320, 23)

        ' Добавяне на контролите към формата
        Me.Controls.Add(Me.labelStart)
        Me.Controls.Add(Me.dateStart)
        Me.Controls.Add(Me.labelEnd)
        Me.Controls.Add(Me.dateEnd)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.listPeriods)
        Me.Controls.Add(Me.btnCalculate)
        Me.Controls.Add(Me.labelResult)
        Me.Controls.Add(Me.txtResult)
        Me.Controls.Add(Me.btnDelete)

        Me.AutoScaleMode = AutoScaleMode.Font
        Me.ClientSize = New Size(520, 370)
        Me.Text = "Изчисляване на трудов стаж"
    End Sub

End Class
