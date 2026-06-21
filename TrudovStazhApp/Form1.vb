Public Class Form1
	Private Structure Period
		Public StartDate As Date
		Public EndDate As Date
		Public WorkHours As Integer
		Public Sub New(startD As Date, endD As Date, hours As Integer)
			StartDate = startD
			EndDate = endD
			WorkHours = hours
		End Sub
		Public Overrides Function ToString() As String
			Return $"{StartDate:dd.MM.yyyy} - {EndDate:dd.MM.yyyy} ({WorkHours} часа работно време)"
		End Function
	End Structure

	Private periods As New List(Of Period)()

	Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
		Dim startD As Date = dateStart.Value.Date
		Dim endD As Date = dateEnd.Value.Date
		Dim workHours As Integer = CInt(numWorkHours.Value)

		If endD < startD Then
			MessageBox.Show("Крайната дата трябва да е след началната!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error)
			Return
		End If

		For Each existingPeriod In periods
			If PeriodsOverlap(existingPeriod, New Period(startD, endD, workHours)) Then
				MessageBox.Show("Този период се припокрива или дублира вече добавен период. Моля, изберете други дати.", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning)
				Return
			End If
		Next

		Dim newPeriod As New Period(startD, endD, workHours)
		periods.Add(newPeriod)
		Dim periodTenure As TenureResult = WorkTenureCalculator.CalculatePeriodTenure(newPeriod.StartDate, newPeriod.EndDate, newPeriod.WorkHours)
		listPeriods.Items.Add($"{newPeriod} - {WorkTenureCalculator.FormatTenure(periodTenure)}")
	End Sub


	Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
		If periods.Count = 0 Then
			MessageBox.Show("Добавете поне един период!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning)
			Return
		End If

		Dim periodResults As New List(Of TenureResult)()

		' За всеки период използвай съхранените работни часове
		For Each p In periods
			periodResults.Add(WorkTenureCalculator.CalculatePeriodTenure(p.StartDate, p.EndDate, p.WorkHours))
		Next

		Dim totalResult As TenureResult = WorkTenureCalculator.SumTenure(periodResults)
		txtResult.Text = WorkTenureCalculator.FormatTenureWords(totalResult)
	End Sub

	Private Function PeriodsOverlap(existingPeriod As Period, candidatePeriod As Period) As Boolean
		Return candidatePeriod.StartDate <= existingPeriod.EndDate AndAlso candidatePeriod.EndDate >= existingPeriod.StartDate
	End Function

	Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
		If listPeriods.SelectedIndex >= 0 Then
			periods.RemoveAt(listPeriods.SelectedIndex)
			listPeriods.Items.RemoveAt(listPeriods.SelectedIndex)
		Else
			MessageBox.Show("Моля, изберете период за изтриване!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning)
		End If
	End Sub

	Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
		txtResult.Text = ""
	End Sub

	Private Sub Form1_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
		' Константи за отстъпите и размерите
		Const leftMargin As Integer = 30
		Const rightMargin As Integer = 30
		Const spacing As Integer = 20
		Const buttonWidth As Integer = 100
		Const buttonHeight As Integer = 35
		Const topControlsHeight As Integer = 170

		' Ляво подравнени контроли, които не се преместват хоризонтално
		' Само списъкът и текстбокса се разтягат хоризонтално

		' Наличното място за списъка и текстбокса
		Dim listWidth As Integer = Me.ClientSize.Width - leftMargin - rightMargin
		If listWidth < 300 Then listWidth = 300

		' Списък - расте хоризонтално и вертикално
		Dim listHeight As Integer = Me.ClientSize.Height - topControlsHeight - buttonHeight - spacing * 3 - 50
		If listHeight < 200 Then listHeight = 200

		listPeriods.Width = listWidth
		listPeriods.Height = listHeight

		' Полето за резултат (под списъка)
		Dim resultTop As Integer = topControlsHeight + listHeight + spacing
		labelResult.Top = resultTop
		txtResult.Top = resultTop + 20
		txtResult.Width = listWidth

		' Бутоните (долу)
		Dim buttonsTop As Integer = resultTop + 60
		btnCalculate.Top = buttonsTop
		btnDelete.Top = buttonsTop
		btnDelete.Left = Me.ClientSize.Width - buttonWidth - rightMargin
	End Sub
End Class
