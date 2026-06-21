Public Class Form1
	Private Structure Period
		Public StartDate As Date
		Public EndDate As Date
		Public Sub New(startD As Date, endD As Date)
			StartDate = startD
			EndDate = endD
		End Sub
		Public Overrides Function ToString() As String
			Return $"{StartDate:dd.MM.yyyy} - {EndDate:dd.MM.yyyy}"
		End Function
	End Structure

	Private periods As New List(Of Period)()

	Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
		Dim startD As Date = dateStart.Value.Date
		Dim endD As Date = dateEnd.Value.Date
		If endD < startD Then
			MessageBox.Show("Крайната дата трябва да е след началната!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error)
			Return
		End If

		For Each existingPeriod In periods
			If PeriodsOverlap(existingPeriod, New Period(startD, endD)) Then
				MessageBox.Show("Този период се припокрива или дублира вече добавен период. Моля, изберете други дати.", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning)
				Return
			End If
		Next

		periods.Add(New Period(startD, endD))
		Dim addedPeriod As Period = periods.Last()
		Dim periodTenure As TenureResult = WorkTenureCalculator.CalculatePeriodTenure(addedPeriod.StartDate, addedPeriod.EndDate)
		listPeriods.Items.Add($"{addedPeriod} - {WorkTenureCalculator.FormatTenure(periodTenure)}")
	End Sub


	Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
		If periods.Count = 0 Then
			MessageBox.Show("Добавете поне един период!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning)
			Return
		End If

		Dim periodResults As New List(Of TenureResult)()

		For Each p In periods
			periodResults.Add(WorkTenureCalculator.CalculatePeriodTenure(p.StartDate, p.EndDate))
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
		Const rightMargin As Integer = 20
		Const spacing As Integer = 20
		Const buttonWidth As Integer = 120
		Const buttonHeight As Integer = 35
		Const inputFieldHeight As Integer = 23

		' Изчисляване на наличното място от ляво до дясното копче
		Dim availableWidth As Integer = Me.ClientSize.Width - leftMargin - buttonWidth - rightMargin - spacing
		If availableWidth < 200 Then availableWidth = 200

		' Преразмеряне на входните полета за дати (ляво, горе - фиксирана височина, динамична ширина)
		dateStart.Width = availableWidth
		dateEnd.Width = availableWidth

		' Списък с периоди - расте както хоризонтално, така и вертикално
		Dim listTop As Integer = dateEnd.Top + dateEnd.Height + spacing
		Dim listHeight As Integer = Me.ClientSize.Height - listTop - inputFieldHeight - spacing - buttonHeight - spacing - rightMargin

		If listHeight < 100 Then listHeight = 100

		listPeriods.Width = availableWidth
		listPeriods.Top = listTop
		listPeriods.Height = listHeight

		' Преразмеряне на полето за резултат (дясна част - растягане хоризонтално)
		Dim resultTop As Integer = listTop + listHeight + spacing
		txtResult.Width = availableWidth
		txtResult.Top = resultTop

		' Етикет за резултат - преместване съответно
		labelResult.Top = resultTop - inputFieldHeight - 5

		' Преместване на дясните бутони (btnAdd в горе дясно, btnDelete в долу дясно)
		Dim rightButtonX As Integer = Me.ClientSize.Width - buttonWidth - rightMargin

		btnAdd.Left = rightButtonX
		btnAdd.Top = dateEnd.Top + dateEnd.Height + spacing
		btnAdd.Width = buttonWidth
		btnAdd.Height = buttonHeight

		btnDelete.Left = rightButtonX
		btnDelete.Top = resultTop + inputFieldHeight + spacing
		btnDelete.Width = buttonWidth
		btnDelete.Height = buttonHeight

		' btnCalculate остава в долу ляво
		btnCalculate.Top = resultTop + inputFieldHeight + spacing
	End Sub
End Class
