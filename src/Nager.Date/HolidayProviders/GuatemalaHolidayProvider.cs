using Nager.Date.Models;
using Nager.Date.ReligiousProviders;
using System;
using System.Collections.Generic;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Guatemala HolidayProvider
    /// </summary>
    internal sealed class GuatemalaHolidayProvider : AbstractHolidayProvider, IObservedRuleSetHolidayProvider
    {
        private readonly ICatholicProvider _catholicProvider;

        /// <summary>
        /// Guatemala HolidayProvider
        /// </summary>
        /// <param name="catholicProvider"></param>
        public GuatemalaHolidayProvider(
            ICatholicProvider catholicProvider) : base(CountryCode.GT)
        {
            this._catholicProvider = catholicProvider;
        }

        /// <inheritdoc/>
        protected override IEnumerable<HolidaySpecification> GetHolidaySpecifications(int year)
        {
            //Decree 19-2018 (reform of the Domestic Tourism Law, Decree 42-2010), in force since 18 October 2018:
            //the rest day of 1 May, 30 June and 20 October is taken on the previous Monday if the holiday falls on
            //Tuesday or Wednesday, and on the following Monday if it falls on Thursday, Friday, Saturday or Sunday.
            //The Constitutional Court (case 5536-2018, ruling of 16 April 2020) removed 1 May and 20 October from this rule.
            var mondayObservedRuleSet = new ObservedRuleSet
            {
                Tuesday = date => date.AddDays(-1),
                Wednesday = date => date.AddDays(-2),
                Thursday = date => date.AddDays(4),
                Friday = date => date.AddDays(3),
                Saturday = date => date.AddDays(2),
                Sunday = date => date.AddDays(1),
            };

            var holidaySpecifications = new List<HolidaySpecification>
            {
                new HolidaySpecification
                {
                    Id = "NEWYEARSDAY-01",
                    Date = new DateTime(year, 1, 1),
                    EnglishName = "New Year's Day",
                    LocalName = "New Year's Day",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "INTERNATIONALWORKERSDAY-01",
                    Date = new DateTime(year, 5, 1),
                    EnglishName = "International Workers' Day",
                    LocalName = "International Workers' Day",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = year == 2019 ? mondayObservedRuleSet : null,
                },
                new HolidaySpecification
                {
                    Id = "ARMYDAY-01",
                    Date = new DateTime(year, 6, 30),
                    EnglishName = "Army Day",
                    LocalName = "Army Day",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = year >= 2019 ? mondayObservedRuleSet : null,
                },
                new HolidaySpecification
                {
                    Id = "INDEPENDENCEDAY-01",
                    Date = new DateTime(year, 9, 15),
                    EnglishName = "Independence Day",
                    LocalName = "Independence Day",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "REVOLUTIONDAY-01",
                    Date = new DateTime(year, 10, 20),
                    EnglishName = "Revolution Day",
                    LocalName = "Revolution Day",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = year is 2018 or 2019 ? mondayObservedRuleSet : null,
                },
                new HolidaySpecification
                {
                    Id = "ALLSAINTSDAY-01",
                    Date = new DateTime(year, 11, 1),
                    EnglishName = "All Saints' Day",
                    LocalName = "All Saints' Day",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "CHRISTMASEVE-01",
                    Date = new DateTime(year, 12, 24),
                    EnglishName = "Christmas Eve",
                    LocalName = "Christmas Eve",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "CHRISTMASDAY-01",
                    Date = new DateTime(year, 12, 25),
                    EnglishName = "Christmas Day",
                    LocalName = "Christmas Day",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "NEWYEARSEVE-01",
                    Date = new DateTime(year, 12, 31),
                    EnglishName = "New Year's Eve",
                    LocalName = "New Year's Eve",
                    HolidayTypes = HolidayTypes.Public,
                },
                this._catholicProvider.MaundyThursday("Maundy Thursday", year),
                this._catholicProvider.GoodFriday("Good Friday", year),
                this._catholicProvider.EasterSaturday("Holy Saturday", year),
                this._catholicProvider.EasterSunday("Easter Sunday", year)
            };

            return holidaySpecifications;
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://en.wikipedia.org/wiki/Public_holidays_in_Guatemala",
                "https://agn.gt/mintrab-asueto-del-30-de-junio-debera-trasladarse-para-el-lunes-28/", //2021, Decree 19-2018 rule
                "https://agn.gt/asueto-del-dia-del-ejercito-se-gozara-el-lunes-3-de-julio/", //2023
                "https://agn.gt/asuetos-y-feriados-en-guatemala-para-el-2024/", //2024
                "https://agn.gt/asuetos-y-feriados-en-guatemala-para-el-2025/", //2025
            ];
        }
    }
}
