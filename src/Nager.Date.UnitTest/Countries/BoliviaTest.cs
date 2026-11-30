using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nager.Date.UnitTest.Countries
{
    [TestClass]
    public class BoliviaTest() : BaseTest(CountryCode.BO)
    {
        [TestMethod]
        [DataRow(2023, 2023, 1, 2)] //Sunday, moved to Monday (Decreto Supremo 2750 Art. 3)
        [DataRow(2024, 2024, 1, 1)]
        [DataRow(2025, 2025, 1, 1)]
        [DataRow(2026, 2026, 1, 1)]
        [DataRow(2027, 2027, 1, 1)]
        public void TestNewYearsDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "NEWYEARSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2010, 2010, 1, 22)]
        [DataRow(2023, 2023, 1, 23)] //Sunday, moved to Monday (Decreto Supremo 2750 Art. 3)
        [DataRow(2024, 2024, 1, 22)]
        [DataRow(2025, 2025, 1, 22)]
        [DataRow(2026, 2026, 1, 23)] //Decreto Supremo 5521 Art. 4
        [DataRow(2027, 2027, 1, 22)]
        public void TestPlurinationalStateFoundationDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "PLURINATIONALSTATEFOUNDATIONDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1980)]
        [DataRow(2009)]
        public void TestPlurinationalStateFoundationDayNotBefore2010(int year)
        {
            this.AssertNoHoliday(year, "PLURINATIONALSTATEFOUNDATIONDAY-01");
        }

        [TestMethod]
        [DataRow(2024, 2024, 2, 12)]
        [DataRow(2025, 2025, 3, 3)]
        [DataRow(2026, 2026, 2, 16)]
        [DataRow(2027, 2027, 2, 8)]
        public void TestCarnivalMonday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CARNIVAL-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 2, 13)]
        [DataRow(2025, 2025, 3, 4)]
        [DataRow(2026, 2026, 2, 17)]
        [DataRow(2027, 2027, 2, 9)]
        public void TestCarnivalTuesday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CARNIVAL-02", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 3, 29)]
        [DataRow(2025, 2025, 4, 18)]
        [DataRow(2026, 2026, 4, 3)]
        [DataRow(2027, 2027, 3, 26)]
        public void TestGoodFriday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "GOODFRIDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2002, 2002, 5, 6)] //Decreto Supremo 26597 Art. 2
        [DataRow(2022, 2022, 5, 2)] //Sunday, moved to Monday (Decreto Supremo 2750 Art. 3)
        [DataRow(2024, 2024, 5, 1)]
        [DataRow(2025, 2025, 5, 1)]
        [DataRow(2026, 2026, 5, 1)]
        [DataRow(2027, 2027, 5, 1)]
        public void TestLabourDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "LABOURDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 5, 30)]
        [DataRow(2025, 2025, 6, 19)]
        [DataRow(2026, 2026, 6, 4)]
        [DataRow(2027, 2027, 5, 27)]
        public void TestCorpusChristi(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CORPUSCHRISTI-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2009, 2009, 6, 21)] //Decreto Supremo 0173, "feriado inamovible"
        [DataRow(2015, 2015, 6, 21)] //Decreto Supremo 0173, "feriado inamovible"
        [DataRow(2020, 2020, 6, 22)] //Sunday, moved to Monday (Decreto Supremo 2750 Art. 3)
        [DataRow(2024, 2024, 6, 21)]
        [DataRow(2025, 2025, 6, 21)]
        [DataRow(2026, 2026, 6, 22)] //Decreto Supremo 5521 Art. 4
        [DataRow(2027, 2027, 6, 21)]
        public void TestAndeanNewYear(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "ANDEANNEWYEAR-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1980)]
        [DataRow(2008)]
        public void TestAndeanNewYearNotBefore2009(int year)
        {
            this.AssertNoHoliday(year, "ANDEANNEWYEAR-01");
        }

        [TestMethod]
        [DataRow(2024, 2024, 8, 6)]
        [DataRow(2025, 2025, 8, 6)]
        [DataRow(2026, 2026, 8, 6)]
        [DataRow(2027, 2027, 8, 6)]
        public void TestIndependenceDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "INDEPENDENCEDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1982, 1982, 11, 2)]
        [DataRow(1985, 1985, 11, 1)] //Decreto Supremo 21060 Art. 67
        [DataRow(1988, 1988, 11, 1)] //Decreto Supremo 21060 Art. 67
        [DataRow(1989, 1989, 11, 2)] //Decreto Supremo 22352
        [DataRow(2014, 2014, 11, 3)] //Sunday, compensated on Monday (Decreto Supremo 21060 Art. 68)
        [DataRow(2024, 2024, 11, 2)]
        [DataRow(2025, 2025, 11, 3)] //Sunday, moved to Monday (Decreto Supremo 5483)
        [DataRow(2026, 2026, 11, 2)]
        [DataRow(2027, 2027, 11, 2)]
        public void TestAllSoulsDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "ALLSAINTSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1980)]
        [DataRow(1981)]
        public void TestAllSoulsDayNotIn1980And1981(int year)
        {
            this.AssertNoHoliday(year, "ALLSAINTSDAY-01");
        }

        [TestMethod]
        [DataRow(2024, 2024, 12, 25)]
        [DataRow(2025, 2025, 12, 25)]
        [DataRow(2026, 2026, 12, 25)]
        [DataRow(2027, 2027, 12, 25)]
        public void TestChristmasDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CHRISTMASDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1980)]
        [DataRow(2024)]
        [DataRow(2025)]
        [DataRow(2026)]
        [DataRow(2027)]
        public void TestNoFeastOfTheVirginOfCandelariaAndAgrarianReformDay(int year)
        {
            this.AssertNoHoliday(year, "FEASTVIRGINOFCANDELARIA-01");
            this.AssertNoHoliday(year, "AGRARIANREFORMDAY-01");
        }

        [TestMethod]
        [DataRow(1992, "ADDITIONALHOLIDAY-01", 1992, 12, 10)]
        [DataRow(1999, "ADDITIONALHOLIDAY-01", 1999, 5, 3)]
        [DataRow(2004, "ADDITIONALHOLIDAY-01", 2004, 5, 3)]
        [DataRow(2012, "ADDITIONALHOLIDAY-01", 2012, 4, 30)]
        [DataRow(2014, "ADDITIONALHOLIDAY-01", 2014, 5, 2)]
        [DataRow(2025, "ADDITIONALHOLIDAY-01", 2025, 8, 7)]
        [DataRow(2025, "ADDITIONALHOLIDAY-02", 2025, 12, 26)]
        [DataRow(2026, "ADDITIONALHOLIDAY-01", 2026, 1, 2)]
        [DataRow(2026, "ADDITIONALHOLIDAY-02", 2026, 6, 5)]
        [DataRow(2026, "ADDITIONALHOLIDAY-03", 2026, 8, 7)]
        public void TestAdditionalHolidays(int year, string holidayId, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, holidayId, observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024)]
        [DataRow(2027)]
        public void TestNoAdditionalHolidays(int year)
        {
            this.AssertNoHoliday(year, "ADDITIONALHOLIDAY-01");
        }
    }
}
