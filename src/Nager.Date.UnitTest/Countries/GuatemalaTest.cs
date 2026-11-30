using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nager.Date.UnitTest.Countries
{
    [TestClass]
    public class GuatemalaTest() : BaseTest(CountryCode.GT)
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
        [DataRow(2018, 2018, 6, 30)] //Before Decree 19-2018 came into force (18 October 2018)
        [DataRow(2019, 2019, 7, 1)]
        [DataRow(2021, 2021, 6, 28)] //AGN / Mintrab 2021
        [DataRow(2022, 2022, 7, 4)]
        [DataRow(2023, 2023, 7, 3)] //AGN 2023
        [DataRow(2024, 2024, 7, 1)] //AGN 2024
        [DataRow(2025, 2025, 6, 30)] //AGN 2025
        [DataRow(2026, 2026, 6, 29)] //AGN 2026
        [DataRow(2027, 2027, 6, 28)]
        public void TestArmyDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "ARMYDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2018, 2018, 5, 1)]
        [DataRow(2019, 2019, 4, 29)] //Decree 19-2018, before the Constitutional Court ruling of April 2020
        [DataRow(2020, 2020, 5, 1)]
        [DataRow(2024, 2024, 5, 1)] //AGN 2024
        [DataRow(2025, 2025, 5, 1)] //AGN 2025
        [DataRow(2026, 2026, 5, 1)]
        [DataRow(2027, 2027, 5, 1)]
        public void TestInternationalWorkersDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "INTERNATIONALWORKERSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2017, 2017, 10, 20)]
        [DataRow(2018, 2018, 10, 22)] //Decree 19-2018
        [DataRow(2019, 2019, 10, 21)] //Decree 19-2018
        [DataRow(2020, 2020, 10, 20)] //Constitutional Court case 5536-2018
        [DataRow(2024, 2024, 10, 20)] //AGN 2024
        [DataRow(2025, 2025, 10, 20)] //AGN 2025
        [DataRow(2026, 2026, 10, 20)] //AGN 2026, not moved
        [DataRow(2027, 2027, 10, 20)]
        public void TestRevolutionDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "REVOLUTIONDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 9, 15)]
        [DataRow(2025, 2025, 9, 15)]
        [DataRow(2026, 2026, 9, 15)]
        [DataRow(2027, 2027, 9, 15)]
        public void TestIndependenceDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "INDEPENDENCEDAY-01", observedYear, month, day);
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
        [DataRow(2024, 2024, 3, 28)]
        [DataRow(2025, 2025, 4, 17)]
        [DataRow(2026, 2026, 4, 2)]
        [DataRow(2027, 2027, 3, 25)]
        public void TestMaundyThursday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "MAUNDYTHURSDAY-01", observedYear, month, day);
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
