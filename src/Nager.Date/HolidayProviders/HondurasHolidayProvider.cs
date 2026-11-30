using Nager.Date.Helpers;
using Nager.Date.Models;
using Nager.Date.ReligiousProviders;
using System;
using System.Collections.Generic;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Honduras HolidayProvider
    /// </summary>
    internal sealed class HondurasHolidayProvider : AbstractHolidayProvider
    {
        private readonly ICatholicProvider _catholicProvider;

        /// <summary>
        /// Honduras HolidayProvider
        /// </summary>
        /// <param name="catholicProvider"></param>
        public HondurasHolidayProvider(
            ICatholicProvider catholicProvider) : base(CountryCode.HN)
        {
            this._catholicProvider = catholicProvider;
        }

        /// <inheritdoc/>
        protected override IEnumerable<HolidaySpecification> GetHolidaySpecifications(int year)
        {
            var easterSunday = this._catholicProvider.EasterSunday(year);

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
                    Id = "AMERICASDAY-01",
                    Date = new DateTime(year, 4, 14),
                    EnglishName = "America's Day",
                    LocalName = "America's Day",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "LABOURDAY-01",
                    Date = new DateTime(year, 5, 1),
                    EnglishName = "Labour Day",
                    LocalName = "Labour Day",
                    HolidayTypes = HolidayTypes.Public,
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
                    Id = "CHRISTMASDAY-01",
                    Date = new DateTime(year, 12, 25),
                    EnglishName = "Christmas Day",
                    LocalName = "Navidad",
                    HolidayTypes = HolidayTypes.Public,
                },
                this._catholicProvider.MaundyThursday("Holy Thursday", year),
                this._catholicProvider.GoodFriday("Good Friday", year),
                this._catholicProvider.EasterSaturday("Holy Saturday", year)
            };

            holidaySpecifications.AddRange(this.OctoberHolidays(year));

            return holidaySpecifications;
        }

        private IEnumerable<HolidaySpecification> OctoberHolidays(int year)
        {
            //Labour Code Art. 339: 3 October (Francisco Morazán), 12 October (Columbus Day), 21 October (Army Day)
            DateTime franciscoMorazansDay;
            DateTime columbusDay;
            DateTime armyDay;
            var morazanicWeek = true;

            if (year == 2014)
            {
                //Decree 75-2014 (La Gaceta 33,543, 29 September 2014) moved the three holidays to
                //Wednesday, Thursday and Friday of the last week of October
                franciscoMorazansDay = new DateTime(2014, 10, 29);
                columbusDay = new DateTime(2014, 10, 30);
                armyDay = new DateTime(2014, 10, 31);
            }
            else if (year == 2020)
            {
                //Only for 2020: Decree 126-2020, Decree 145-2020 and Executive Decrees PCM-135-2020 / PCM-148-2020
                //moved the three holidays to 24, 30 and 31 December 2020
                franciscoMorazansDay = new DateTime(2020, 12, 24);
                columbusDay = new DateTime(2020, 12, 30);
                armyDay = new DateTime(2020, 12, 31);
            }
            else if (year >= 2015)
            {
                //Decree 78-2015 (La Gaceta 33,834, 14 September 2015) "Semana Morazánica",
                //the three holidays are grouped from the first Wednesday of October (Wednesday, Thursday, Friday)
                var firstWednesday = DateHelper.FindDay(year, Month.October, DayOfWeek.Wednesday, Occurrence.First);
                franciscoMorazansDay = firstWednesday;
                columbusDay = firstWednesday.AddDays(1);
                armyDay = firstWednesday.AddDays(2);
            }
            else
            {
                franciscoMorazansDay = new DateTime(year, 10, 3);
                columbusDay = new DateTime(year, 10, 12);
                armyDay = new DateTime(year, 10, 21);
                morazanicWeek = false;
            }

            var prefixEnglish = morazanicWeek ? "Morazanic Week: " : string.Empty;

            return
            [
                new HolidaySpecification
                {
                    Id = "FRANCISCOMORAZANSDAY-01",
                    Date = franciscoMorazansDay,
                    EnglishName = $"{prefixEnglish}Francisco Morazán's Day/Soldier's Day",
                    LocalName = morazanicWeek ? "Semana Morazánica" : "Francisco Morazán's Day/Soldier's Day",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "COLUMBUSDAY-01",
                    Date = columbusDay,
                    EnglishName = $"{prefixEnglish}Columbus Day",
                    LocalName = morazanicWeek ? "Semana Morazánica" : "Columbus Day",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "ARMYDAY-01",
                    Date = armyDay,
                    EnglishName = $"{prefixEnglish}Army Day",
                    LocalName = morazanicWeek ? "Semana Morazánica" : "Army Day",
                    HolidayTypes = HolidayTypes.Public,
                }
            ];
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://en.wikipedia.org/wiki/Public_holidays_in_Honduras",
                "https://www.tsc.gob.hn/biblioteca/index.php/varios/581-unificar-y-trasladar-con-fines-turisticos-los-feriados-correspondientes-a-las-festividades-civicas-de-los-dias-3-12-y-21-de-octubre-a-las-fechas-correspondientes-de-los-dias-miercoles-jueves-y-viernes-de-la-ultima-semana-de-octubre", //Decree 75-2014 and Decree 78-2015
                "https://www.tsc.gob.hn/web/leyes/Decreto_78-2015_Traslado_de_Feriados_Octubre.pdf", //Decree 78-2015, since 2015
                "https://www.tsc.gob.hn/web/leyes/PCM-148-2020.pdf", //2020
            ];
        }
    }
}
