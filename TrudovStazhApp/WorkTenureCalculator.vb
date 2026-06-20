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

    Public Shared Function CalculatePeriodTenure(startD As Date, endD As Date) As TenureResult
        Dim periodEndExclusive As Date = endD.AddDays(1)
        Dim cursor As Date = startD

        Dim years As Integer = 0
        While cursor.AddYears(1) <= periodEndExclusive
            years += 1
            cursor = cursor.AddYears(1)
        End While

        Dim months As Integer = 0
        While cursor.AddMonths(1) <= periodEndExclusive
            months += 1
            cursor = cursor.AddMonths(1)
        End While

        Dim remainingWorkDays As Integer = 0
        If cursor < periodEndExclusive Then
            remainingWorkDays = CountWorkDays(cursor, periodEndExclusive.AddDays(-1))
        End If

        Dim extraMonthsFromDays As Integer = remainingWorkDays \ 21
        Dim days As Integer = remainingWorkDays Mod 21
        months += extraMonthsFromDays

        Return NormalizeTenure(years, months, days)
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