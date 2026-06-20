Imports Microsoft.VisualStudio.TestTools.UnitTesting

Namespace TrudovStazhApp.Tests
    <TestClass>
    Public Class Test1
        <TestMethod>
        Public Sub CalculatePeriodTenure_FullCalendarYear_ReturnsOneYear()
            Dim result = WorkTenureCalculator.CalculatePeriodTenure(#1/1/2024#, #12/31/2024#)

            Assert.AreEqual(1, result.Years)
            Assert.AreEqual(0, result.Months)
            Assert.AreEqual(0, result.Days)
        End Sub

        <TestMethod>
        Public Sub CalculatePeriodTenure_FullCalendarMonth_ReturnsOneMonth()
            Dim result = WorkTenureCalculator.CalculatePeriodTenure(#1/1/2024#, #1/31/2024#)

            Assert.AreEqual(0, result.Years)
            Assert.AreEqual(1, result.Months)
            Assert.AreEqual(0, result.Days)
        End Sub

        <TestMethod>
        Public Sub CalculatePeriodTenure_TwentyOneWorkDays_ConvertsToOneMonth()
            Dim result = WorkTenureCalculator.CalculatePeriodTenure(#1/1/2024#, #1/29/2024#)

            Assert.AreEqual(0, result.Years)
            Assert.AreEqual(1, result.Months)
            Assert.AreEqual(0, result.Days)
        End Sub

        <TestMethod>
        Public Sub CalculatePeriodTenure_RemainingPartialWeek_KeepsDays()
            Dim result = WorkTenureCalculator.CalculatePeriodTenure(#1/1/2024#, #1/5/2024#)

            Assert.AreEqual(0, result.Years)
            Assert.AreEqual(0, result.Months)
            Assert.AreEqual(5, result.Days)
        End Sub

        <TestMethod>
        Public Sub SumTenure_NormalizesDaysAndMonths_ToFullYear()
            Dim input As TenureResult() = {
                New TenureResult(0, 11, 20),
                New TenureResult(0, 1, 1)
            }
            Dim total = WorkTenureCalculator.SumTenure(input)

            Assert.AreEqual(1, total.Years)
            Assert.AreEqual(1, total.Months)
            Assert.AreEqual(0, total.Days)
        End Sub
    End Class
End Namespace

