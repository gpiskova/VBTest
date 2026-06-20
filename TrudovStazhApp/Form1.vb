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
		periods.Add(New Period(startD, endD))
		listPeriods.Items.Add(periods.Last())
	End Sub


	Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
		If periods.Count = 0 Then
			MessageBox.Show("Добавете поне един период!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning)
			Return
		End If
		Dim totalWorkDays As Integer = 0
		For Each p In periods
			totalWorkDays += CountWorkDays(p.StartDate, p.EndDate)
		Next
		Dim years As Integer = totalWorkDays \ (21 * 12)
		Dim months As Integer = (totalWorkDays Mod (21 * 12)) \ 21
		Dim days As Integer = (totalWorkDays Mod (21 * 12)) Mod 21
		txtResult.Text = $"{years} г., {months} мес., {days} дни"
	End Sub

	' Изчислява броя работни дни между две дати (вкл.), като работни са понеделник-петък, празниците се броят за работни
	Private Function CountWorkDays(startD As Date, endD As Date) As Integer
		Dim count As Integer = 0
		Dim d As Date = startD
		While d <= endD
			If d.DayOfWeek >= DayOfWeek.Monday AndAlso d.DayOfWeek <= DayOfWeek.Friday Then
				count += 1
			End If
			d = d.AddDays(1)
		End While
		Return count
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
End Class
