using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nager.Date.UnitTest.Countries
{
    [TestClass]
    public class HaitiTest() : BaseTest(CountryCode.HT)
    {
        //National holidays according to the Constitution of 1987, Art. 275-1

        [TestMethod]
        [DataRow(2024, 2024, 1, 1)]
        [DataRow(2025, 2025, 1, 1)]
        [DataRow(2026, 2026, 1, 1)]
        [DataRow(2027, 2027, 1, 1)]
        public void TestIndependenceDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "NEWYEARSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 1, 2)]
        [DataRow(2025, 2025, 1, 2)]
        [DataRow(2026, 2026, 1, 2)]
        [DataRow(2027, 2027, 1, 2)]
        public void TestAncestryDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "ANCESTRYDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 5, 1)]
        [DataRow(2025, 2025, 5, 1)]
        [DataRow(2026, 2026, 5, 1)]
        [DataRow(2027, 2027, 5, 1)]
        public void TestLabourAndAgricultureDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "LABOURANDAGRICULTUREDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 5, 18)]
        [DataRow(2025, 2025, 5, 18)]
        [DataRow(2026, 2026, 5, 18)]
        [DataRow(2027, 2027, 5, 18)]
        public void TestFlagAndUniversitiesDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "FLAGANDUNIVERSITIESDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 11, 18)]
        [DataRow(2025, 2025, 11, 18)]
        [DataRow(2026, 2026, 11, 18)]
        [DataRow(2027, 2027, 11, 18)]
        public void TestBattleOfVertieresDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "BATTLEOFVERTIERESDAY-01", observedYear, month, day);
        }

        //Legal holidays according to the decree of 23 May 1989 (Primature press releases 2022 and 2023)

        [TestMethod]
        [DataRow(2022, 2022, 4, 15)]
        [DataRow(2024, 2024, 3, 29)]
        [DataRow(2025, 2025, 4, 18)]
        [DataRow(2026, 2026, 4, 3)]
        [DataRow(2027, 2027, 3, 26)]
        public void TestGoodFriday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "GOODFRIDAY-01", observedYear, month, day);
        }

        [TestMethod]
        public void TestCarnival2023()
        {
            this.AssertObservedDate(2023, "CARNIVAL-01", 2023, 2, 20);
            this.AssertObservedDate(2023, "CARNIVAL-02", 2023, 2, 21);
            this.AssertObservedDate(2023, "ASHWEDNESDAY-01", 2023, 2, 22);
        }
    }
}
