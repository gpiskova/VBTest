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
    Friend WithEvents btnDelete As System.Windows.Forms.Button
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

        ' Начална дата
        Me.labelStart.AutoSize = True
        Me.labelStart.Location = New System.Drawing.Point(30, 30)
        Me.labelStart.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.labelStart.Name = "labelStart"
        Me.labelStart.Size = New System.Drawing.Size(90, 15)
        Me.labelStart.Text = "Начална дата:"

        Me.dateStart.Location = New System.Drawing.Point(30, 55)
        Me.dateStart.Name = "dateStart"
        Me.dateStart.Size = New System.Drawing.Size(300, 23)

        ' Крайна дата
        Me.labelEnd.AutoSize = True
        Me.labelEnd.Location = New System.Drawing.Point(30, 90)
        Me.labelEnd.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.labelEnd.Name = "labelEnd"
        Me.labelEnd.Size = New System.Drawing.Size(85, 15)
        Me.labelEnd.Text = "Крайна дата:"

        Me.dateEnd.Location = New System.Drawing.Point(30, 115)
        Me.dateEnd.Name = "dateEnd"
        Me.dateEnd.Size = New System.Drawing.Size(300, 23)

        ' Бутон за добавяне
        Me.btnAdd.Location = New System.Drawing.Point(350, 112)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(120, 30)
        Me.btnAdd.Text = "Добави период"
        Me.btnAdd.UseVisualStyleBackColor = True

        ' Списък с периоди
        Me.listPeriods.FormattingEnabled = True
        Me.listPeriods.ItemHeight = 15
        Me.listPeriods.Location = New System.Drawing.Point(30, 160)
        Me.listPeriods.Name = "listPeriods"
        Me.listPeriods.Size = New System.Drawing.Size(440, 124)

        ' Бутон за изчисляване
        Me.btnCalculate.Location = New System.Drawing.Point(30, 300)
        Me.btnCalculate.Name = "btnCalculate"
        Me.btnCalculate.Size = New System.Drawing.Size(180, 35)
        Me.btnCalculate.Text = "Изчисли общ стаж"
        Me.btnCalculate.UseVisualStyleBackColor = True

        ' Бутон за изтриване
        Me.btnDelete.Location = New System.Drawing.Point(350, 300)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(120, 35)
        Me.btnDelete.Text = "Изтрий период"
        Me.btnDelete.UseVisualStyleBackColor = True

        ' Резултат
        Me.labelResult.AutoSize = True
        Me.labelResult.Location = New System.Drawing.Point(30, 347)
        Me.labelResult.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.labelResult.Name = "labelResult"
        Me.labelResult.Size = New System.Drawing.Size(110, 15)
        Me.labelResult.Text = "Общ трудов стаж:"

        Me.txtResult.Location = New System.Drawing.Point(30, 375)
        Me.txtResult.Name = "txtResult"
        Me.txtResult.ReadOnly = True
        Me.txtResult.Size = New System.Drawing.Size(440, 23)

        ' Светло синя цветова гама
        Me.BackColor = System.Drawing.Color.AliceBlue
        Me.labelStart.ForeColor = System.Drawing.Color.FromArgb(20, 70, 130)
        Me.labelEnd.ForeColor = System.Drawing.Color.FromArgb(20, 70, 130)
        Me.labelResult.ForeColor = System.Drawing.Color.FromArgb(20, 70, 130)
        Me.listPeriods.BackColor = System.Drawing.Color.FromArgb(240, 248, 255)
        Me.listPeriods.ForeColor = System.Drawing.Color.FromArgb(20, 70, 130)
        Me.txtResult.BackColor = System.Drawing.Color.FromArgb(240, 248, 255)
        Me.txtResult.ForeColor = System.Drawing.Color.FromArgb(20, 70, 130)
        Me.btnAdd.BackColor = System.Drawing.Color.FromArgb(173, 216, 230)
        Me.btnAdd.ForeColor = System.Drawing.Color.FromArgb(20, 70, 130)
        Me.btnCalculate.BackColor = System.Drawing.Color.FromArgb(173, 216, 230)
        Me.btnCalculate.ForeColor = System.Drawing.Color.FromArgb(20, 70, 130)
        Me.btnDelete.BackColor = System.Drawing.Color.FromArgb(173, 216, 230)
        Me.btnDelete.ForeColor = System.Drawing.Color.FromArgb(20, 70, 130)

        ' Единен шрифт и размер за всички UI компоненти
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)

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
        Me.ClientSize = New Size(520, 428)
        Me.MinimumSize = New Size(536, 467)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Text = "Изчисляване на трудов стаж"
    End Sub

End Class
