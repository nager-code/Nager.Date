using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nager.Date.UnitTest.Countries
{
    [TestClass]
    public class IndonesiaTest() : BaseTest(CountryCode.ID)
    {
        //Sources: Keppres 8/2024 (2024), SKB 3 Menteri 2025, 2026 and 2027

        [TestMethod]
        [DataRow(2023, 2023, 1, 1)]
        [DataRow(2024, 2024, 1, 1)]
        [DataRow(2025, 2025, 1, 1)]
        [DataRow(2026, 2026, 1, 1)]
        [DataRow(2027, 2027, 1, 1)]
        public void TestNewYearsDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "NEWYEARSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2023, 2023, 4, 7)]
        [DataRow(2024, 2024, 3, 29)]
        [DataRow(2025, 2025, 4, 18)]
        [DataRow(2026, 2026, 4, 3)]
        [DataRow(2027, 2027, 3, 26)]
        public void TestGoodFriday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CGOODFRIDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 3, 31)]
        [DataRow(2025, 2025, 4, 20)]
        [DataRow(2026, 2026, 4, 5)]
        [DataRow(2027, 2027, 3, 28)]
        public void TestEasterSunday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CEASTERSUNDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1980)]
        [DataRow(2023)]
        public void TestEasterSundayNotBefore2024(int year)
        {
            this.AssertNoHoliday(year, "CEASTERSUNDAY-01");
        }

        [TestMethod]
        [DataRow(2014, 2014, 5, 1)]
        [DataRow(2023, 2023, 5, 1)]
        [DataRow(2024, 2024, 5, 1)]
        [DataRow(2025, 2025, 5, 1)]
        [DataRow(2026, 2026, 5, 1)]
        [DataRow(2027, 2027, 5, 1)]
        public void TestLabourDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "LABOURDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1980)]
        [DataRow(2013)]
        public void TestLabourDayNotBefore2014(int year)
        {
            this.AssertNoHoliday(year, "LABOURDAY-01");
        }

        [TestMethod]
        [DataRow(2023, 2023, 5, 18)]
        [DataRow(2024, 2024, 5, 9)]
        [DataRow(2025, 2025, 5, 29)]
        [DataRow(2026, 2026, 5, 14)]
        [DataRow(2027, 2027, 5, 6)]
        public void TestAscensionDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CASCENSIONDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2017, 2017, 6, 1)]
        [DataRow(2023, 2023, 6, 1)]
        [DataRow(2024, 2024, 6, 1)]
        [DataRow(2025, 2025, 6, 1)]
        [DataRow(2026, 2026, 6, 1)]
        [DataRow(2027, 2027, 6, 1)]
        public void TestPancasilaDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "PANCASILADAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1980)]
        [DataRow(2016)]
        public void TestPancasilaDayNotBefore2017(int year)
        {
            this.AssertNoHoliday(year, "PANCASILADAY-01");
        }

        [TestMethod]
        [DataRow(2023, 2023, 8, 17)]
        [DataRow(2024, 2024, 8, 17)]
        [DataRow(2025, 2025, 8, 17)]
        [DataRow(2026, 2026, 8, 17)]
        [DataRow(2027, 2027, 8, 17)]
        public void TestIndependenceDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "INDEPENDENCEDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2023, 2023, 12, 25)]
        [DataRow(2024, 2024, 12, 25)]
        [DataRow(2025, 2025, 12, 25)]
        [DataRow(2026, 2026, 12, 25)]
        [DataRow(2027, 2027, 12, 25)]
        public void TestChristmasDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CHRISTMASDAY-01", observedYear, month, day);
        }
    }
}
