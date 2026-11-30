using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nager.Date.UnitTest.Countries
{
    [TestClass]
    public class MadagascarTest() : BaseTest(CountryCode.MG)
    {
        [TestMethod]
        [DataRow(2024, 2024, 1, 1)]
        [DataRow(2025, 2025, 1, 1)]
        [DataRow(2026, 2026, 1, 1)]
        [DataRow(2027, 2027, 1, 1)]
        public void TestNewYearsDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "NEWYEARSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1999, 1999, 3, 8)]
        [DataRow(2024, 2024, 3, 8)]
        [DataRow(2025, 2025, 3, 8)]
        [DataRow(2026, 2026, 3, 8)]
        [DataRow(2027, 2027, 3, 8)]
        public void TestWomensDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "WOMENSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1980)]
        [DataRow(1998)]
        public void TestWomensDayNotBefore1999(int year)
        {
            this.AssertNoHoliday(year, "WOMENSDAY-01");
        }

        [TestMethod]
        [DataRow(2024, 2024, 3, 29)]
        [DataRow(2025, 2025, 3, 29)]
        [DataRow(2026, 2026, 3, 29)]
        [DataRow(2027, 2027, 3, 29)]
        public void TestMartyrsDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "MARTYRSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2006, 2006, 4, 16)]
        [DataRow(2024, 2024, 3, 31)]
        [DataRow(2025, 2025, 4, 20)]
        [DataRow(2026, 2026, 4, 5)]
        [DataRow(2027, 2027, 3, 28)]
        public void TestEasterSunday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "EASTERSUNDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 4, 1)]
        [DataRow(2025, 2025, 4, 21)]
        [DataRow(2026, 2026, 4, 6)]
        [DataRow(2027, 2027, 3, 29)]
        public void TestEasterMonday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "EASTERMONDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 5, 1)]
        [DataRow(2025, 2025, 5, 1)]
        [DataRow(2026, 2026, 5, 1)]
        [DataRow(2027, 2027, 5, 1)]
        public void TestLabourDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "LABOURDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 5, 9)]
        [DataRow(2025, 2025, 5, 29)]
        [DataRow(2026, 2026, 5, 14)]
        [DataRow(2027, 2027, 5, 6)]
        public void TestAscensionDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "ASCENSIONDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2006, 2006, 6, 4)]
        [DataRow(2024, 2024, 5, 19)]
        [DataRow(2025, 2025, 6, 8)]
        [DataRow(2026, 2026, 5, 24)]
        [DataRow(2027, 2027, 5, 16)]
        public void TestPentecost(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "PENTECOST-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 5, 20)]
        [DataRow(2025, 2025, 6, 9)]
        [DataRow(2026, 2026, 5, 25)]
        [DataRow(2027, 2027, 5, 17)]
        public void TestWhitMonday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "WHITMONDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2005)]
        public void TestEasterSundayAndPentecostNotBefore2006(int year)
        {
            this.AssertNoHoliday(year, "EASTERSUNDAY-01");
            this.AssertNoHoliday(year, "PENTECOST-01");
        }

        [TestMethod]
        [DataRow(2024, 2024, 6, 26)]
        [DataRow(2025, 2025, 6, 26)]
        [DataRow(2026, 2026, 6, 26)]
        [DataRow(2027, 2027, 6, 26)]
        public void TestIndependenceDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "INDEPENDENCEDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 8, 15)]
        [DataRow(2025, 2025, 8, 15)]
        [DataRow(2026, 2026, 8, 15)]
        [DataRow(2027, 2027, 8, 15)]
        public void TestAssumptionDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "ASSUMPTIONDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 11, 1)]
        [DataRow(2025, 2025, 11, 1)]
        [DataRow(2026, 2026, 11, 1)]
        [DataRow(2027, 2027, 11, 1)]
        public void TestAllSaintsDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "ALLSAINTSDAY-01", observedYear, month, day);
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
        [DataRow(2011, 2011, 12, 11)]
        [DataRow(2014, 2014, 12, 11)]
        public void TestFourthRepublicDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "FOURTHREPUBLICDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2010)]
        [DataRow(2015)]
        [DataRow(2024)]
        public void TestNoFourthRepublicDay(int year)
        {
            this.AssertNoHoliday(year, "FOURTHREPUBLICDAY-01");
        }

        [TestMethod]
        [DataRow(2013, 2013, 10, 14)]
        public void TestFirstRepublicDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "FIRSTREPUBLICDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2012)]
        [DataRow(2014)]
        public void TestNoFirstRepublicDay(int year)
        {
            this.AssertNoHoliday(year, "FIRSTREPUBLICDAY-01");
        }

        [TestMethod]
        [DataRow(2015, 2015, 7, 18)]
        [DataRow(2018, 2018, 6, 15)]
        [DataRow(2019, 2019, 6, 5)]
        public void TestEidAlFitr(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "EIDALFITR-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2015, 2015, 9, 24)]
        [DataRow(2018, 2018, 8, 22)]
        [DataRow(2019, 2019, 8, 11)]
        public void TestEidAlAdha(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "EIDALADHA-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2001, "ADDITIONALHOLIDAY-01", 2001, 4, 30)]
        [DataRow(2001, "ADDITIONALHOLIDAY-02", 2001, 12, 24)]
        [DataRow(2001, "ADDITIONALHOLIDAY-03", 2001, 12, 31)]
        [DataRow(2007, "ADDITIONALHOLIDAY-01", 2007, 1, 19)]
        [DataRow(2012, "ADDITIONALHOLIDAY-03", 2012, 12, 31)]
        [DataRow(2015, "ADDITIONALHOLIDAY-01", 2015, 1, 2)]
        [DataRow(2025, "ADDITIONALHOLIDAY-01", 2025, 4, 23)]
        [DataRow(2026, "ADDITIONALHOLIDAY-01", 2026, 1, 2)]
        [DataRow(2026, "ADDITIONALHOLIDAY-02", 2026, 9, 25)]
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
