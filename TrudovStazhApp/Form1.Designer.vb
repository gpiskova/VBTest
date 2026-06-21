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
    Friend WithEvents labelWorkHours As System.Windows.Forms.Label
    Friend WithEvents numWorkHours As System.Windows.Forms.NumericUpDown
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
        Me.labelWorkHours = New System.Windows.Forms.Label()
        Me.numWorkHours = New System.Windows.Forms.NumericUpDown()
        CType(Me.numWorkHours, System.ComponentModel.ISupportInitialize).BeginInit()

        ' Начална дата
        Me.labelStart.AutoSize = True
        Me.labelStart.Location = New System.Drawing.Point(30, 30)
        Me.labelStart.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.labelStart.ForeColor = System.Drawing.Color.FromArgb(20, 70, 130)
        Me.labelStart.Name = "labelStart"
        Me.labelStart.Text = "Начална дата:"

        Me.dateStart.Location = New System.Drawing.Point(30, 50)
        Me.dateStart.Name = "dateStart"
        Me.dateStart.Size = New System.Drawing.Size(300, 23)

        ' Крайна дата
        Me.labelEnd.AutoSize = True
        Me.labelEnd.Location = New System.Drawing.Point(30, 80)
        Me.labelEnd.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.labelEnd.ForeColor = System.Drawing.Color.FromArgb(20, 70, 130)
        Me.labelEnd.Name = "labelEnd"
        Me.labelEnd.Text = "Крайна дата:"

        Me.dateEnd.Location = New System.Drawing.Point(30, 100)
        Me.dateEnd.Name = "dateEnd"
        Me.dateEnd.Size = New System.Drawing.Size(300, 23)

        ' Работни часове
        Me.labelWorkHours.AutoSize = True
        Me.labelWorkHours.Location = New System.Drawing.Point(30, 130)
        Me.labelWorkHours.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.labelWorkHours.ForeColor = System.Drawing.Color.FromArgb(20, 70, 130)
        Me.labelWorkHours.Name = "labelWorkHours"
        Me.labelWorkHours.Text = "Работни часове:"

        Me.numWorkHours.Location = New System.Drawing.Point(30, 150)
        Me.numWorkHours.Name = "numWorkHours"
        Me.numWorkHours.Size = New System.Drawing.Size(100, 23)
        Me.numWorkHours.Minimum = 1
        Me.numWorkHours.Maximum = 8
        Me.numWorkHours.Value = 8

        ' Бутон за добавяне (горе дясно)
        Me.btnAdd.Location = New System.Drawing.Point(680, 50)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(100, 30)
        Me.btnAdd.Text = "Добави период"
        Me.btnAdd.UseVisualStyleBackColor = True
        Me.btnAdd.BackColor = System.Drawing.Color.FromArgb(173, 216, 230)
        Me.btnAdd.ForeColor = System.Drawing.Color.FromArgb(20, 70, 130)

        ' Списък с периоди (голям)
        Me.listPeriods.FormattingEnabled = True
        Me.listPeriods.ItemHeight = 15
        Me.listPeriods.Location = New System.Drawing.Point(30, 190)
        Me.listPeriods.Name = "listPeriods"
        Me.listPeriods.Size = New System.Drawing.Size(750, 350)
        Me.listPeriods.BackColor = System.Drawing.Color.FromArgb(240, 248, 255)
        Me.listPeriods.ForeColor = System.Drawing.Color.FromArgb(20, 70, 130)

        ' Резултат (под списъка с достъп между списъка)
        Me.labelResult.AutoSize = True
        Me.labelResult.Location = New System.Drawing.Point(30, 550)
        Me.labelResult.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.labelResult.ForeColor = System.Drawing.Color.FromArgb(20, 70, 130)
        Me.labelResult.Name = "labelResult"
        Me.labelResult.Text = "Общ трудов стаж:"

        Me.txtResult.Location = New System.Drawing.Point(30, 570)
        Me.txtResult.Name = "txtResult"
        Me.txtResult.ReadOnly = True
        Me.txtResult.Size = New System.Drawing.Size(750, 23)
        Me.txtResult.BackColor = System.Drawing.Color.FromArgb(240, 248, 255)
        Me.txtResult.ForeColor = System.Drawing.Color.FromArgb(20, 70, 130)

        ' Бутон за изчисляване (долу ляво)
        Me.btnCalculate.Location = New System.Drawing.Point(30, 610)
        Me.btnCalculate.Name = "btnCalculate"
        Me.btnCalculate.Size = New System.Drawing.Size(180, 35)
        Me.btnCalculate.Text = "Изчисли общ стаж"
        Me.btnCalculate.UseVisualStyleBackColor = True
        Me.btnCalculate.BackColor = System.Drawing.Color.FromArgb(173, 216, 230)
        Me.btnCalculate.ForeColor = System.Drawing.Color.FromArgb(20, 70, 130)

        ' Бутон за изтриване (долу дясно)
        Me.btnDelete.Location = New System.Drawing.Point(680, 610)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(100, 35)
        Me.btnDelete.Text = "Изтрий период"
        Me.btnDelete.UseVisualStyleBackColor = True
        Me.btnDelete.BackColor = System.Drawing.Color.FromArgb(173, 216, 230)
        Me.btnDelete.ForeColor = System.Drawing.Color.FromArgb(20, 70, 130)

        ' Единен шрифт и размер за всички UI компоненти
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.BackColor = System.Drawing.Color.AliceBlue

        ' Добавяне на контролите към формата
        Me.Controls.Add(Me.labelStart)
        Me.Controls.Add(Me.dateStart)
        Me.Controls.Add(Me.labelEnd)
        Me.Controls.Add(Me.dateEnd)
        Me.Controls.Add(Me.labelWorkHours)
        Me.Controls.Add(Me.numWorkHours)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.listPeriods)
        Me.Controls.Add(Me.labelResult)
        Me.Controls.Add(Me.txtResult)
        Me.Controls.Add(Me.btnCalculate)
        Me.Controls.Add(Me.btnDelete)

        Me.AutoScaleMode = AutoScaleMode.Font
        Me.ClientSize = New Size(810, 665)
        Me.MinimumSize = New Size(810, 665)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Text = "Изчисляване на трудов стаж"
        CType(Me.numWorkHours, System.ComponentModel.ISupportInitialize).EndInit()
    End Sub

End Class
