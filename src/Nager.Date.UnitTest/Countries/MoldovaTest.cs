using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nager.Date.UnitTest.Countries
{
    [TestClass]
    public class MoldovaTest() : BaseTest(CountryCode.MD)
    {
        [TestMethod]
        [DataRow(2019, 2019, 4, 29)]
        [DataRow(2020, 2020, 4, 20)]
        [DataRow(2024, 2024, 5, 6)]
        [DataRow(2025, 2025, 4, 21)]
        [DataRow(2026, 2026, 4, 13)]
        [DataRow(2027, 2027, 5, 3)]
        public void TestEasterMonday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "MD-OEASTERMONDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2019, 2019, 5, 6)]
        [DataRow(2020, 2020, 6, 8)]
        [DataRow(2021, 2021, 5, 10)]
        [DataRow(2024, 2024, 5, 13)]
        [DataRow(2025, 2025, 4, 28)]
        [DataRow(2026, 2026, 4, 20)]
        [DataRow(2027, 2027, 5, 10)]
        public void TestMemorialDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "MD-MEMORIALDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2016, 2016, 6, 1)]
        [DataRow(2024, 2024, 6, 1)]
        [DataRow(2025, 2025, 6, 1)]
        [DataRow(2026, 2026, 6, 1)]
        [DataRow(2027, 2027, 6, 1)]
        public void TestChildrensDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "MD-CHILDRENSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1995)]
        [DataRow(2015)]
        public void TestChildrensDayNotBefore2016(int year)
        {
            this.AssertNoHoliday(year, "MD-CHILDRENSDAY-01");
        }

        [TestMethod]
        [DataRow(2024, 2024, 5, 1)]
        [DataRow(2025, 2025, 5, 1)]
        [DataRow(2026, 2026, 5, 1)]
        [DataRow(2027, 2027, 5, 1)]
        public void TestLabourDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "MD-LABOURDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 5, 9)]
        [DataRow(2025, 2025, 5, 9)]
        [DataRow(2026, 2026, 5, 9)]
        [DataRow(2027, 2027, 5, 9)]
        public void TestVictoryDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "MD-VICTORYCOMMEMORATIONDAY-01", observedYear, month, day);
        }
    }
}
