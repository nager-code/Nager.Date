using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Nager.Date.UnitTest.Countries
{
    [TestClass]
    public class SwedenTest() : BaseTest(CountryCode.SE)
    {
        [TestMethod]
        [DataRow(2000, false)]
        [DataRow(2004, false)]
        [DataRow(2005, true)]
        [DataRow(2020, true)]
        public void CheckThatNationalDayIsAddedAsPublicHolidayYear2005AndOnwards(int year, bool expectedIsPublicHoliday)
        {
            var date = new DateTime(year, 6, 6);
            var isPublicHoliday = HolidaySystem.IsPublicHoliday(date, CountryCode.SE);
            Assert.AreEqual(expectedIsPublicHoliday, isPublicHoliday, date.ToString());
        }

        [TestMethod]
        [DataRow(2000, 6, 12, true)]
        [DataRow(2004, 5, 31, true)]
        [DataRow(2005, 5, 16, false)]
        [DataRow(2020, 6, 01, false)]
        public void CheckThatPentecostMondayIsRemovedAsPublicHolidayAfterYear2004(int year, int month, int day, bool expectedIsPublicHoliday)
        {
            var date = new DateTime(year, month, day);
            var isPublicHoliday = HolidaySystem.IsPublicHoliday(date, CountryCode.SE);
            Assert.AreEqual(expectedIsPublicHoliday, isPublicHoliday);
        }

        //National Day is a public holiday from 2005, Lag (2004:1320), Prop. 2004/05:23
        [TestMethod]
        [DataRow(2005)]
        [DataRow(2026)]
        public void TestNationalDay(int year)
        {
            this.AssertObservedDate(year, "NATIONALDAY-01", year, 6, 6);
        }

        [TestMethod]
        [DataRow(1980)]
        [DataRow(2004)]
        public void TestNationalDayNotBefore2005(int year)
        {
            this.AssertNoHoliday(year, "NATIONALDAY-01");
        }

        //Whit Monday is a public holiday until 2004, Lag (2004:1320), Prop. 2004/05:23
        [TestMethod]
        [DataRow(1980, 1980, 5, 26)]
        [DataRow(1989, 1989, 5, 15)]
        [DataRow(1990, 1990, 6, 4)]
        [DataRow(2004, 2004, 5, 31)]
        public void TestWhitMonday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "WHITMONDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2005)]
        [DataRow(2026)]
        public void TestWhitMondayNotAfter2004(int year)
        {
            this.AssertNoHoliday(year, "WHITMONDAY-01");
        }

        //Midsummer Day is the Saturday between 20 and 26 June, Lag (1989:253) § 2
        [TestMethod]
        [DataRow(1980, 1980, 6, 21)]
        [DataRow(2004, 2004, 6, 26)]
        [DataRow(2026, 2026, 6, 20)]
        [DataRow(2027, 2027, 6, 26)]
        public void TestMidsummerDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "MIDSUMMERDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1980, 1980, 6, 20)]
        [DataRow(2026, 2026, 6, 19)]
        [DataRow(2027, 2027, 6, 25)]
        public void TestMidsummerEve(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "MIDSUMMEREVE-01", observedYear, month, day);
        }

        //All Saints' Day is the Saturday between 31 October and 6 November, Lag (1989:253) § 2
        [TestMethod]
        [DataRow(1980, 1980, 11, 1)]
        [DataRow(2004, 2004, 11, 6)]
        [DataRow(2026, 2026, 10, 31)]
        [DataRow(2027, 2027, 11, 6)]
        public void TestAllSaintsDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "ALLSAINTSDAY-01", observedYear, month, day);
        }
    }
}
