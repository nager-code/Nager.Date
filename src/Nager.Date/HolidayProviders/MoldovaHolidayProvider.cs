using Nager.Date.Extensions;
using Nager.Date.Models;
using Nager.Date.ReligiousProviders;
using System;
using System.Collections.Generic;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Moldova HolidayProvider
    /// </summary>
    internal sealed class MoldovaHolidayProvider : AbstractHolidayProvider
    {
        private readonly IOrthodoxProvider _orthodoxProvider;

        /// <summary>
        /// Moldova HolidayProvider
        /// </summary>
        /// <param name="orthodoxProvider"></param>
        public MoldovaHolidayProvider(
            IOrthodoxProvider orthodoxProvider) : base(CountryCode.MD)
        {
            this._orthodoxProvider = orthodoxProvider;
        }

        /// <inheritdoc/>
        protected override IEnumerable<HolidaySpecification> GetHolidaySpecifications(int year)
        {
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
                    Id = "OCHRISTMAS-01",
                    Date = new DateTime(year, 1, 7),
                    EnglishName = "Christmas Day (Orthodox)",
                    LocalName = "Craciun pe stil Vechi (Orthodox Christmas)",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "OCHRISTMAS-02",
                    Date = new DateTime(year, 1, 8),
                    EnglishName = "Christmas Day (Orthodox)",
                    LocalName = "Craciun pe stil Vechi (Orthodox Christmas)",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "VETERANSDAY-01",
                    Date = new DateTime(year, 2, 23),
                    EnglishName = "Day of Veterans of the Armed Forces and Law Enforcement Agencies",
                    LocalName = "Day of Veterans of the Armed Forces and Law Enforcement Agencies",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "INTERNATIONALWOMENSDAY-01",
                    Date = new DateTime(year, 3, 8),
                    EnglishName = "International Women's Day",
                    LocalName = "International Women's Day",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "LABOURDAY-01",
                    Date = new DateTime(year, 5, 1),
                    EnglishName = "Labour Day (Moldova)",
                    LocalName = "Labour Day (Moldova)",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "VICTORYCOMMEMORATIONDAY-01",
                    Date = new DateTime(year, 5, 9),
                    EnglishName = "Victory and Commemoration Day",
                    LocalName = "Victory and Commemoration Day",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "BALTIDAY-01",
                    Date = new DateTime(year, 5, 22),
                    EnglishName = "Bălţi Day",
                    LocalName = "Bălţi Day",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "INDEPENDENCEDAY-01",
                    Date = new DateTime(year, 8, 27),
                    EnglishName = "Independence Day (Moldova)",
                    LocalName = "Independence Day",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "NATIONALLANGUAGEDAY-01",
                    Date = new DateTime(year, 8, 31),
                    EnglishName = "Limba Noastra (National Language Day)",
                    LocalName = "Limba Noastra",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "ARMYDAY-01",
                    Date = new DateTime(year, 9, 3),
                    EnglishName = "Day of the Moldovan National Army",
                    LocalName = "Day of the Moldovan National Army",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "CAPITALSDAY-01",
                    Date = new DateTime(year, 10, 14),
                    EnglishName = "Capital's Day",
                    LocalName = "Capital's Day",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "SOUTHCAPITALSDAYCAHUL-01",
                    Date = new DateTime(year, 11, 21),
                    EnglishName = "South Capital's Day Cahul",
                    LocalName = "South Capital's Day Cahul",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "CHRISTMASDAY-01",
                    Date = new DateTime(year, 12, 25),
                    EnglishName = "Christmas Day",
                    LocalName = "Craciun pe stil Nou (Western Christmas)",
                    HolidayTypes = HolidayTypes.Public,
                },
                this._orthodoxProvider.EasterSunday("Orthodox Easter", year),
                //Labour Code art. 111: the first and second day of Easter are non-working holidays
                this._orthodoxProvider.EasterMonday("Orthodox Easter Monday", year),
                this.MemorialDay(year)
            };

            holidaySpecifications.AddIfNotNull(this.ChildrensDay(year));

            return holidaySpecifications;
        }

        private HolidaySpecification MemorialDay(int year)
        {
            //Labour Code art. 111: Memorial Day (Pastele Blajinilor) is the Monday one week after Orthodox Easter
            var date = this._orthodoxProvider.EasterSunday(year).AddDays(8);

            if (year == 2020)
            {
                //COVID-19: moved to 8 June 2020 by Disposition No. 17 of 13 April 2020 of the Commission for Exceptional Situations
                date = new DateTime(2020, 6, 8);
            }

            return new HolidaySpecification
            {
                Id = "MEMORIALDAY-01",
                Date = date,
                EnglishName = "Memorial Day",
                LocalName = "Memorial Day",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? ChildrensDay(int year)
        {
            //Parliament Decision No. 114 of 27 May 2016 added 1 June (Children's Protection Day) as a day of rest
            //to Parliament Decision No. 433/1990 on commemorative days, holidays and days of rest
            if (year < 2016)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "CHILDRENSDAY-01",
                Date = new DateTime(year, 6, 1),
                EnglishName = "Children's Day",
                LocalName = "Ziua Ocrotirii Copilului",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://en.wikipedia.org/wiki/Public_holidays_in_Moldova",
                "https://www.agepi.gov.md/ro/node/14311", //2020, Easter, Easter Monday and Memorial Day per Labour Code, Memorial Day moved to 8 June 2020
                "https://igm.gov.md/en/recommendations-for-foreign-citizens-visiting-moldova-during-the-2025-easter-holidays", //2025
                "https://old2.ombudsman.md/wp-content/uploads/2021/06/RASPUNS-LA-NR.04-2-6-DE-LA-MSMPS-AL-RM-DIN-01.06.2021.pdf", //Children's Day, Parliament Decision No. 114/2016
                "https://particip.gov.md/ro/download_attachment/44204" //2026
            ];
        }
    }
}
