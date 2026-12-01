using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;

namespace Nager.Date.UnitTest.Countries
{
    [TestClass]
    public class IndonesiaTest() : BaseTest(CountryCode.ID)
    {
        //Sources: Keppres 19/2002 (Chinese New Year), Keppres 8/2024 (2024), SKB 3 Menteri 2025, 2026 and 2027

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

        [TestMethod]
        [DataRow(2025, 17)]
        [DataRow(2026, 17)]
        [DataRow(2027, 18)]
        public void TestNumberOfNationalHolidays(int year, int expectedCount)
        {
            //The SKB 3 Menteri lists 17 national holidays for 2025 and 2026 and 18 for 2027
            var holidays = HolidaySystem.GetHolidays(year, CountryCode.ID);
            Assert.AreEqual(expectedCount, holidays.Count());
        }

        [TestMethod]
        [DataRow(2003, 2003, 2, 1)]
        [DataRow(2025, 2025, 1, 29)]
        [DataRow(2026, 2026, 2, 17)]
        [DataRow(2027, 2027, 2, 6)]
        public void TestChineseNewYear(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CHINESENEWYEAR-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1980)]
        [DataRow(2002)]
        public void TestChineseNewYearNotBefore2003(int year)
        {
            this.AssertNoHoliday(year, "CHINESENEWYEAR-01");
        }

        [TestMethod]
        [DataRow(2025, 2025, 1, 27)]
        [DataRow(2026, 2026, 1, 16)]
        [DataRow(2027, 2027, 1, 5)]
        public void TestIsraMiraj(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "ISRAMIRAJ-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2027, 2027, 12, 26)]
        public void TestIsraMirajSecondOccurrence(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "ISRAMIRAJ-02", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2025)]
        [DataRow(2026)]
        public void TestIsraMirajNoSecondOccurrence(int year)
        {
            this.AssertNoHoliday(year, "ISRAMIRAJ-02");
        }

        [TestMethod]
        [DataRow(2025, 2025, 3, 29)]
        [DataRow(2026, 2026, 3, 19)]
        [DataRow(2027, 2027, 3, 8)]
        public void TestDayOfSilence(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "DAYOFSILENCE-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2025, 2025, 3, 31)]
        [DataRow(2026, 2026, 3, 21)]
        [DataRow(2027, 2027, 3, 10)]
        public void TestEidAlFitrFirstDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "EIDALFITR-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2025, 2025, 4, 1)]
        [DataRow(2026, 2026, 3, 22)]
        [DataRow(2027, 2027, 3, 11)]
        public void TestEidAlFitrSecondDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "EIDALFITR-02", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2025, 2025, 6, 6)]
        [DataRow(2026, 2026, 5, 27)]
        [DataRow(2027, 2027, 5, 17)]
        public void TestEidAlAdha(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "EIDALADHA-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2025, 2025, 5, 12)]
        [DataRow(2026, 2026, 5, 31)]
        [DataRow(2027, 2027, 5, 20)]
        public void TestVesakDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "VESAKDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2025, 2025, 6, 27)]
        [DataRow(2026, 2026, 6, 16)]
        [DataRow(2027, 2027, 6, 6)]
        public void TestIslamicNewYear(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "ISLAMICNEWYEAR-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2025, 2025, 9, 5)]
        [DataRow(2026, 2026, 8, 25)]
        [DataRow(2027, 2027, 8, 15)]
        public void TestProphetMuhammadsBirthday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "PROPHETMUHAMMADSBIRTHDAY-01", observedYear, month, day);
        }
    }
}
