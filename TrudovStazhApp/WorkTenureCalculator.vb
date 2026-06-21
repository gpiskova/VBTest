Public Structure TenureResult
    Public Years As Integer
    Public Months As Integer
    Public Days As Integer

    Public Sub New(years As Integer, months As Integer, days As Integer)
        Me.Years = years
        Me.Months = months
        Me.Days = days
    End Sub
End Structure

Public NotInheritable Class WorkTenureCalculator
    Private Sub New()
    End Sub

    Public Shared Function CalculatePeriodTenure(startD As Date, endD As Date, Optional workHoursPerDay As Integer = 8) As TenureResult
        ' Преброй всички работни дни в периода
        Dim totalWorkDays As Integer = CountWorkDays(startD, endD)

        ' Редукция ако работното време < 4 часа
        If workHoursPerDay > 0 AndAlso workHoursPerDay < 4 Then
            Dim reducedDays As Double = (CDbl(totalWorkDays) / 8.0) * CDbl(workHoursPerDay)
            totalWorkDays = CInt(Math.Round(reducedDays))
        End If

        ' Преобразувай редуцираните дни в години, месеци, дни
        ' 1 година = 12 месеца, 1 месец = 21 работни дни
        Dim years As Integer = totalWorkDays \ (21 * 12)
        Dim remainingDays As Integer = totalWorkDays Mod (21 * 12)
        Dim months As Integer = remainingDays \ 21
        Dim days As Integer = remainingDays Mod 21

        Return New TenureResult(years, months, days)
    End Function

    Public Shared Function SumTenure(results As IEnumerable(Of TenureResult)) As TenureResult
        Dim totalYears As Integer = 0
        Dim totalMonths As Integer = 0
        Dim totalDays As Integer = 0

        For Each result In results
            totalYears += result.Years
            totalMonths += result.Months
            totalDays += result.Days
        Next

        Return NormalizeTenure(totalYears, totalMonths, totalDays)
    End Function

    Public Shared Function FormatTenure(result As TenureResult) As String
        Return $"{result.Years}/{result.Months}/{result.Days}"
    End Function

    Public Shared Function FormatTenureWords(result As TenureResult) As String
        Return $"{result.Years} години, {result.Months} месеца, {result.Days} дни"
    End Function

    Public Shared Function NormalizeTenure(years As Integer, months As Integer, days As Integer) As TenureResult
        If days >= 21 Then
            months += days \ 21
            days = days Mod 21
        End If

        If months >= 12 Then
            years += months \ 12
            months = months Mod 12
        End If

        Return New TenureResult(years, months, days)
    End Function

    Public Shared Function CountWorkDays(startD As Date, endD As Date) As Integer
        If endD < startD Then
            Return 0
        End If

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
End Class