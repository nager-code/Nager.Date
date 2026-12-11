using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nager.Date.UnitTest.Countries
{
    [TestClass]
    public class ParaguayTest() : BaseTest(CountryCode.PY)
    {
        //Fixed holidays according to Ley 8/1990 and Ley 7.544/2025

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
        [DataRow(2024, 2024, 5, 1)]
        [DataRow(2025, 2025, 5, 1)]
        [DataRow(2026, 2026, 5, 1)]
        [DataRow(2027, 2027, 5, 1)]
        public void TestLabourDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "LABOURDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 5, 15)]
        [DataRow(2025, 2025, 5, 15)]
        [DataRow(2026, 2026, 5, 15)]
        [DataRow(2027, 2027, 5, 15)]
        public void TestIndependenceDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "INDEPENDENCE-02", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 8, 15)]
        [DataRow(2025, 2025, 8, 15)]
        [DataRow(2026, 2026, 8, 15)]
        [DataRow(2027, 2027, 8, 15)]
        public void TestFoundingOfAsuncion(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "FOUNDINGOFASUNCION-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 12, 8)]
        [DataRow(2025, 2025, 12, 8)]
        [DataRow(2026, 2026, 12, 8)]
        [DataRow(2027, 2027, 12, 8)]
        public void TestVirginOfCaacupe(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "VIRGINOFCAACUPE-01", observedYear, month, day);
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

        //14 May: Ley 4.316/2011 (2011) and Ley 4.531/2011 (since 2012)

        [TestMethod]
        [DataRow(1991)]
        [DataRow(2010)]
        public void TestIndependenceMay14NotBetween1991And2010(int year)
        {
            this.AssertNoHoliday(year, "INDEPENDENCE-01");
        }

        [TestMethod]
        [DataRow(2011, 2011, 5, 14)]
        [DataRow(2012, 2012, 5, 14)]
        [DataRow(2024, 2024, 5, 14)]
        [DataRow(2025, 2025, 5, 14)]
        [DataRow(2026, 2026, 5, 14)]
        [DataRow(2027, 2027, 5, 14)]
        public void TestIndependenceMay14(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "INDEPENDENCE-01", observedYear, month, day);
        }

        [TestMethod]
        public void TestIndependenceBicentennial()
        {
            this.AssertObservedDate(2011, "INDEPENDENCEBICENTENNIAL-01", 2011, 5, 16);
            this.AssertNoHoliday(2010, "INDEPENDENCEBICENTENNIAL-01");
            this.AssertNoHoliday(2012, "INDEPENDENCEBICENTENNIAL-01");
        }

        //Movable holidays, moved by yearly decree (Ley 1.723/2001, Ley 7.544/2025)

        [TestMethod]
        [DataRow(2018, 2018, 2, 26)]
        [DataRow(2019, 2019, 3, 4)]
        [DataRow(2022, 2022, 2, 28)]
        [DataRow(2023, 2023, 2, 27)]
        [DataRow(2024, 2024, 3, 1)]
        [DataRow(2025, 2025, 3, 3)]
        [DataRow(2026, 2026, 3, 1)]
        [DataRow(2027, 2027, 3, 1)]
        public void TestHeroesDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "HEROESDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2018, 2018, 6, 11)]
        [DataRow(2019, 2019, 6, 17)]
        [DataRow(2020, 2020, 6, 12)]
        [DataRow(2024, 2024, 6, 10)]
        [DataRow(2025, 2025, 6, 16)]
        [DataRow(2026, 2026, 6, 12)]
        [DataRow(2027, 2027, 6, 12)]
        public void TestChacoArmistice(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CHACOARMISTICE-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2026, 2026, 6, 22)]
        [DataRow(2027, 2027, 6, 20)]
        public void TestConstitutionDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CONSTITUTIONDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024)]
        [DataRow(2025)]
        public void TestConstitutionDayNotBefore2026(int year)
        {
            this.AssertNoHoliday(year, "CONSTITUTIONDAY-01");
        }

        [TestMethod]
        [DataRow(1995, 1995, 9, 29)]
        [DataRow(2015, 2015, 9, 28)]
        [DataRow(2017, 2017, 10, 2)]
        [DataRow(2021, 2021, 9, 27)]
        [DataRow(2022, 2022, 10, 3)]
        [DataRow(2024, 2024, 9, 30)]
        [DataRow(2025, 2025, 9, 29)]
        [DataRow(2027, 2027, 9, 29)]
        public void TestBoqueronBattleVictoryDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "BOQUERONBATTLEVICTORYDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1990)]
        [DataRow(1994)]
        public void TestBoqueronBattleVictoryDayNotBetween1990And1994(int year)
        {
            this.AssertNoHoliday(year, "BOQUERONBATTLEVICTORYDAY-01");
        }

        //Additional holidays by decree (Ley 7.544/2025 Art. 4)

        [TestMethod]
        [DataRow(2025, "ADDITIONALHOLIDAY-01", 2025, 9, 5)]
        [DataRow(2025, "ADDITIONALHOLIDAY-02", 2025, 12, 26)]
        [DataRow(2026, "ADDITIONALHOLIDAY-01", 2026, 6, 30)]
        [DataRow(2026, "ADDITIONALHOLIDAY-02", 2026, 12, 7)]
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
