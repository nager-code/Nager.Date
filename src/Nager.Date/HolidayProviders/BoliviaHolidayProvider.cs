using Nager.Date.Extensions;
using Nager.Date.Models;
using Nager.Date.ReligiousProviders;
using System;
using System.Collections.Generic;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Bolivia HolidayProvider
    /// </summary>
    internal sealed class BoliviaHolidayProvider : AbstractHolidayProvider, IObservedRuleSetHolidayProvider
    {
        private readonly ICatholicProvider _catholicProvider;

        /// <summary>
        /// Bolivia HolidayProvider
        /// </summary>
        /// <param name="catholicProvider"></param>
        public BoliviaHolidayProvider(
            ICatholicProvider catholicProvider) : base(CountryCode.BO)
        {
            this._catholicProvider = catholicProvider;
        }

        /// <inheritdoc/>
        protected override IEnumerable<HolidaySpecification> GetHolidaySpecifications(int year)
        {
            var easterSunday = this._catholicProvider.EasterSunday(year);

            //Decreto Supremo 14260 (1976) and Decreto Supremo 21060 Art. 68 (1985): national holidays falling on a Sunday are compensated on the following Monday
            //Decreto Supremo 2750 (2016) Art. 3: the following Monday is a holiday, except for Carnival, Good Friday, Corpus Christi and 2 November
            var sundayObservedRuleSet = year >= 1977 ? new ObservedRuleSet
            {
                Sunday = date => date.AddDays(1),
            } : null;

            var holidaySpecifications = new List<HolidaySpecification>
            {
                new HolidaySpecification
                {
                    Id = "NEWYEARSDAY-01",
                    Date = new DateTime(year, 1, 1),
                    EnglishName = "New Year's Day",
                    LocalName = "Año Nuevo",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = sundayObservedRuleSet
                },
                new HolidaySpecification
                {
                    Id = "LABOURDAY-01",
                    Date = new DateTime(year, 5, 1),
                    EnglishName = "Labour Day",
                    LocalName = "Dia del trabajo",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = this.LabourDayObservedRuleSet(year, sundayObservedRuleSet)
                },
                new HolidaySpecification
                {
                    Id = "INDEPENDENCEDAY-01",
                    Date = new DateTime(year, 8, 6),
                    EnglishName = "Independence Day",
                    LocalName = "Dia de la Patria",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = sundayObservedRuleSet
                },
                new HolidaySpecification
                {
                    Id = "CHRISTMASDAY-01",
                    Date = new DateTime(year, 12, 25),
                    EnglishName = "Christmas Day",
                    LocalName = "Navidad",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = sundayObservedRuleSet
                },
                new HolidaySpecification
                {
                    Id = "CARNIVAL-01",
                    Date = easterSunday.AddDays(-48),
                    EnglishName = "Carnival",
                    LocalName = "Feriado por Carnaval",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "CARNIVAL-02",
                    Date = easterSunday.AddDays(-47),
                    EnglishName = "Carnival",
                    LocalName = "Feriado por Carnaval",
                    HolidayTypes = HolidayTypes.Public,
                },
                this._catholicProvider.GoodFriday("Viernes Santo", year),
                this._catholicProvider.CorpusChristi("Corpus Christi", year)
            };

            holidaySpecifications.AddIfNotNull(this.PlurinationalStateFoundationDay(year, sundayObservedRuleSet));
            holidaySpecifications.AddIfNotNull(this.FeastOfTheVirginOfCandelaria(year));
            holidaySpecifications.AddIfNotNull(this.AndeanNewYear(year));
            holidaySpecifications.AddIfNotNull(this.AgrarianReformDay(year));
            holidaySpecifications.AddIfNotNull(this.AllSoulsDay(year, sundayObservedRuleSet));
            holidaySpecifications.AddRange(this.AdditionalHolidays(year));

            return holidaySpecifications;
        }

        private ObservedRuleSet? LabourDayObservedRuleSet(int year, ObservedRuleSet? sundayObservedRuleSet)
        {
            //Decreto Supremo 26597 (20 April 2002) Art. 2: 1 May on a Tuesday moves to the previous Monday,
            //on a Wednesday, Thursday or Friday to the following Monday. Decreto Supremo 27000 (17 April 2003) excluded 1 May
            //from this rule and Decreto Supremo 27185 (22 September 2003) abrogated it, so it only applied in 2002
            if (year == 2002)
            {
                return new ObservedRuleSet
                {
                    Tuesday = date => date.AddDays(-1),
                    Wednesday = date => date.AddDays(5),
                    Thursday = date => date.AddDays(4),
                    Friday = date => date.AddDays(3),
                    Sunday = date => date.AddDays(1),
                };
            }

            return sundayObservedRuleSet;
        }

        private HolidaySpecification? PlurinationalStateFoundationDay(int year, ObservedRuleSet? sundayObservedRuleSet)
        {
            //Decreto Supremo 0405 (20 January 2010): 22 January is a national holiday every year since 2010
            if (year < 2010)
            {
                return null;
            }

            var observedRuleSet = sundayObservedRuleSet;
            if (year == 2026)
            {
                //Decreto Supremo 5521 (13 January 2026) Art. 4: moved from Thursday 22 January to Friday 23 January 2026
                observedRuleSet = new ObservedRuleSet
                {
                    Thursday = date => date.AddDays(1),
                };
            }

            return new HolidaySpecification
            {
                Id = "PLURINATIONALSTATEFOUNDATIONDAY-01",
                Date = new DateTime(year, 1, 22),
                EnglishName = "Plurinational State Foundation Day",
                LocalName = "Día de la Creación del Estado Plurinacional de Bolivia",
                HolidayTypes = HolidayTypes.Public,
                ObservedRuleSet = observedRuleSet
            };
        }

        private HolidaySpecification? FeastOfTheVirginOfCandelaria(int year)
        {
            //Not a national holiday in the official lists since 1980:
            //Decreto Ley 17753 (1980), Decreto Supremo 21060 Art. 67 (1985), Decreto Supremo 2750 (2016)
            //Years before 1980 are not verified
            if (year >= 1980)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "FEASTVIRGINOFCANDELARIA-01",
                Date = new DateTime(year, 2, 2),
                EnglishName = "Feast of the Virgin of Candelaria",
                LocalName = "Fiesta de la Virgen de Candelaria",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? AndeanNewYear(int year)
        {
            //Decreto Supremo 0173 (17 June 2009): 21 June is a national holiday every year since 2009 ("feriado inamovible")
            if (year < 2009)
            {
                return null;
            }

            //Decreto Supremo 2750 (1 May 2016) Art. 3: moved to Monday when it falls on a Sunday
            var observedRuleSet = year >= 2016 ? new ObservedRuleSet
            {
                Sunday = date => date.AddDays(1),
            } : null;

            return new HolidaySpecification
            {
                Id = "ANDEANNEWYEAR-01",
                Date = new DateTime(year, 6, 21),
                EnglishName = "Andean New Year",
                LocalName = "Año Nuevo Andino",
                HolidayTypes = HolidayTypes.Public,
                ObservedRuleSet = observedRuleSet
            };
        }

        private HolidaySpecification? AgrarianReformDay(int year)
        {
            //Not a national holiday in the official lists since 1980:
            //Decreto Ley 17753 (1980), Decreto Supremo 21060 Art. 67 (1985), Decreto Supremo 2750 (2016)
            //Years before 1980 are not verified
            if (year >= 1980)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "AGRARIANREFORMDAY-01",
                Date = new DateTime(year, 8, 2),
                EnglishName = "Agrarian Reform Day",
                LocalName = "Día de la Revolución Agraria",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? AllSoulsDay(int year, ObservedRuleSet? sundayObservedRuleSet)
        {
            //Decreto Ley 17753 (30 October 1980): neither 1 nor 2 November is a national holiday
            if (year >= 1980 && year <= 1981)
            {
                return null;
            }

            //Decreto Supremo 2750 (2016) Art. 3: 2 November is not moved to Monday (2016-2024)
            //Decreto Supremo 5483 (29 October 2025): 2 November is moved to Monday again
            var observedRuleSet = year >= 2016 && year <= 2024 ? null : sundayObservedRuleSet;

            //Decreto Supremo 21060 Art. 67 (29 August 1985): holiday on 1 November (All Saints' Day)
            //Decreto Supremo 22352 (27 October 1989): holiday moved back to 2 November (All Souls' Day)
            if (year >= 1985 && year <= 1988)
            {
                return new HolidaySpecification
                {
                    Id = "ALLSAINTSDAY-01",
                    Date = new DateTime(year, 11, 1),
                    EnglishName = "All Saints' Day",
                    LocalName = "Día de Todos los Santos",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = observedRuleSet
                };
            }

            //Decreto Supremo of 1 November 1982: 2 November (Día de Difuntos) is a national holiday every year
            //Id kept for API compatibility, the holiday on 2 November is All Souls' Day
            return new HolidaySpecification
            {
                Id = "ALLSAINTSDAY-01",
                Date = new DateTime(year, 11, 2),
                EnglishName = "All Souls' Day",
                LocalName = "Día de Todos los Difuntos",
                HolidayTypes = HolidayTypes.Public,
                ObservedRuleSet = observedRuleSet
            };
        }

        private IEnumerable<HolidaySpecification> AdditionalHolidays(int year)
        {
            //One-off national holidays with suspension of public and private activities declared by Decreto Supremo
            var items = new List<(DateTime Date, string EnglishName, string LocalName)>();

            switch (year)
            {
                case 1992:
                    items.Add((new DateTime(1992, 12, 10), "Bicentenary of the Birth of Andrés de Santa Cruz", "Bicentenario del nacimiento del Mariscal Andrés de Santa Cruz")); //Decreto Supremo of 10 December 1992
                    break;
                case 1999:
                    items.Add((new DateTime(1999, 5, 3), "Labour Day Holiday", "Feriado por el Día del Trabajo")); //Decreto Supremo of 28 April 1999
                    break;
                case 2004:
                    items.Add((new DateTime(2004, 5, 3), "Labour Day Holiday", "Feriado por el Día del Trabajo")); //Decreto Supremo of 28 April 2004
                    break;
                case 2012:
                    items.Add((new DateTime(2012, 4, 30), "Labour Day Holiday", "Feriado por el Día del Trabajo")); //Decreto Supremo 1210 (1 May on a Tuesday)
                    break;
                case 2014:
                    items.Add((new DateTime(2014, 5, 2), "Labour Day Holiday", "Feriado por el Día del Trabajo")); //Decreto Supremo 1210 (1 May on a Thursday)
                    break;
                case 2025:
                    items.Add((new DateTime(2025, 8, 7), "Bicentenary of Bolivia", "Bicentenario de Bolivia")); //Decreto Supremo 5438
                    items.Add((new DateTime(2025, 12, 26), "Christmas Holiday", "Feriado por Navidad")); //Decreto Supremo 5506
                    break;
                case 2026:
                    items.Add((new DateTime(2026, 1, 2), "New Year Holiday", "Feriado por Año Nuevo")); //Decreto Supremo 5510
                    items.Add((new DateTime(2026, 6, 5), "Corpus Christi Holiday", "Feriado por Corpus Christi")); //Decreto Supremo 5521 Art. 3
                    items.Add((new DateTime(2026, 8, 7), "Independence Day Holiday", "Feriado por el Día de la Independencia")); //Decreto Supremo 5521 Art. 3
                    break;
            }

            var holidaySpecifications = new List<HolidaySpecification>();
            for (var i = 0; i < items.Count; i++)
            {
                holidaySpecifications.Add(new HolidaySpecification
                {
                    Id = $"ADDITIONALHOLIDAY-{i + 1:00}",
                    Date = items[i].Date,
                    EnglishName = items[i].EnglishName,
                    LocalName = items[i].LocalName,
                    HolidayTypes = HolidayTypes.Public,
                });
            }

            return holidaySpecifications;
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://en.wikipedia.org/wiki/Public_holidays_in_Bolivia",
                "https://www.gacetaoficialdebolivia.gob.bo/normas/descargarPdf/13623", //Decreto Supremo 14260 (1976)
                "https://www.gacetaoficialdebolivia.gob.bo/normas/descargarPdf/5626", //Decreto Ley 17753 (1980)
                "https://www.gacetaoficialdebolivia.gob.bo/normas/descargarPdf/9835", //Decreto Supremo 22352 (1989)
                "https://www.gacetaoficialdebolivia.gob.bo/normas/descargarPdf/24153", //Decreto Supremo 26597 (2002)
                "https://www.gacetaoficialdebolivia.gob.bo/normas/descargarPdf/27573", //Decreto Supremo 0173 (2009)
                "https://www.gacetaoficialdebolivia.gob.bo/normas/descargarPdf/169000", //Decreto Supremo 0405 (2010)
                "https://www.gacetaoficialdebolivia.gob.bo/normas/descargarPdf/139851", //Decreto Supremo 1210 (2012)
                "https://www.gacetaoficialdebolivia.gob.bo/normas/descargarPdf/153653", //Decreto Supremo 2750 (2016)
                "https://www.gacetaoficialdebolivia.gob.bo/normas/descargarPdf/169203", //Decreto Supremo 5019 (2023)
                "https://www.gacetaoficialdebolivia.gob.bo/normas/verGratis_gob/280903", //Decreto Supremo 5483 (2025)
                "https://intranet.mineria.gob.bo/wp-content/uploads/2026/01/DS-5521.pdf", //Decreto Supremo 5521, holiday calendar 2026
                "https://www.gacetaoficialdebolivia.gob.bo/normas/busquedag1?q=feriado", //Gaceta Oficial search: one-off holidays 1992, 1999, 2004, 2025, 2026
            ];
        }
    }
}
