using Nager.Date.Extensions;
using Nager.Date.Models;
using Nager.Date.ReligiousProviders;
using System;
using System.Collections.Generic;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Madagascar HolidayProvider
    /// </summary>
    internal sealed class MadagascarHolidayProvider : AbstractHolidayProvider
    {
        private readonly ICatholicProvider _catholicProvider;

        /// <summary>
        /// Madagascar HolidayProvider
        /// </summary>
        /// <param name="catholicProvider"></param>
        public MadagascarHolidayProvider(
            ICatholicProvider catholicProvider) : base(CountryCode.MG)
        {
            this._catholicProvider = catholicProvider;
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
                    Id = "MARTYRSDAY-01",
                    Date = new DateTime(year, 3, 29),
                    EnglishName = "Martyrs' Day",
                    LocalName = "Martyrs' Day",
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
                    Date = new DateTime(year, 6, 26),
                    EnglishName = "Independence Day",
                    LocalName = "Independence Day",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "ASSUMPTIONDAY-01",
                    Date = new DateTime(year, 8, 15),
                    EnglishName = "Assumption Day",
                    LocalName = "Assumption Day",
                    HolidayTypes = HolidayTypes.Public,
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
                    Id = "CHRISTMASDAY-01",
                    Date = new DateTime(year, 12, 25),
                    EnglishName = "Christmas Day",
                    LocalName = "Christmas Day",
                    HolidayTypes = HolidayTypes.Public,
                },
                this._catholicProvider.EasterMonday("Easter Monday", year),
                this._catholicProvider.AscensionDay("Ascension Day", year),
                this._catholicProvider.WhitMonday("Whit Monday", year)
            };

            holidaySpecifications.AddIfNotNull(this.WomensDay(year));
            holidaySpecifications.AddIfNotNull(this.EasterSunday(year));
            holidaySpecifications.AddIfNotNull(this.Pentecost(year));
            holidaySpecifications.AddIfNotNull(this.FirstRepublicDay(year));
            holidaySpecifications.AddIfNotNull(this.FourthRepublicDay(year));
            holidaySpecifications.AddIfNotNull(this.EidAlFitr(year));
            holidaySpecifications.AddIfNotNull(this.EidAlAdha(year));
            holidaySpecifications.AddRange(this.AdditionalHolidays(year));

            return holidaySpecifications;
        }

        private HolidaySpecification? WomensDay(int year)
        {
            //Décret n°99-145 (24 February 1999) amending Décret n°90-073: 8 March is a paid public holiday for women only
            //Confirmed by the annual decrees fixing the list of public holidays (2006-2026)
            if (year < 1999)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "WOMENSDAY-01",
                Date = new DateTime(year, 3, 8),
                EnglishName = "International Women's Day",
                LocalName = "International Women's Day",
                HolidayTypes = HolidayTypes.Optional,
            };
        }

        private HolidaySpecification? EasterSunday(int year)
        {
            //Listed in every annual decree fixing the public holidays since Décret n°2006-002; earlier years not verified
            if (year < 2006)
            {
                return null;
            }

            return this._catholicProvider.EasterSunday("Easter Sunday", year);
        }

        private HolidaySpecification? Pentecost(int year)
        {
            //Listed in every annual decree fixing the public holidays since Décret n°2006-002; earlier years not verified
            if (year < 2006)
            {
                return null;
            }

            return this._catholicProvider.Pentecost("Whit Sunday", year);
        }

        private HolidaySpecification? FirstRepublicDay(int year)
        {
            //14 October, anniversary of the proclamation of the First Republic
            //Décret n°2013-056 (2013); listed for 2014 by Décret n°2014-042 but abrogated by Décret n°2014-1571 (30 September 2014)
            if (year != 2013)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "FIRSTREPUBLICDAY-01",
                Date = new DateTime(year, 10, 14),
                EnglishName = "Anniversary of the First Republic",
                LocalName = "Anniversary of the First Republic",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? FourthRepublicDay(int year)
        {
            //11 December, anniversary of the promulgation of the Fourth Republic
            //Listed in the annual decrees n°2011-012, n°2012-046, n°2013-056 and n°2014-042, not listed from 2015 (Décret n°2015-055)
            if (year < 2011 || year > 2014)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "FOURTHREPUBLICDAY-01",
                Date = new DateTime(year, 12, 11),
                EnglishName = "Anniversary of the Fourth Republic",
                LocalName = "Anniversary of the Fourth Republic",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? EidAlFitr(int year)
        {
            //The date follows the calendar of the Muslim community, only years with a date fixed by decree are listed
            //2015-2018 holiday only for Muslims, from 2019 (Décret n°2019-1065) for everyone
            DateTime? date = year switch
            {
                2015 => new DateTime(2015, 7, 18), //Décret n°2015-524
                2016 => new DateTime(2016, 7, 6), //Décret n°2016-058
                2017 => new DateTime(2017, 6, 25), //Décret n°2017-065
                2018 => new DateTime(2018, 6, 15), //Décret n°2018-090
                2019 => new DateTime(2019, 6, 5), //Décret n°2019-1065
                _ => null
            };

            if (date is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "EIDALFITR-01",
                Date = date.Value,
                EnglishName = "Eid al-Fitr",
                LocalName = "Eid al-Fitr",
                HolidayTypes = year >= 2019 ? HolidayTypes.Public : HolidayTypes.Optional,
            };
        }

        private HolidaySpecification? EidAlAdha(int year)
        {
            //The date follows the calendar of the Muslim community, only years with a date fixed by decree are listed
            //2015-2018 holiday only for Muslims, from 2019 (Décret n°2019-1065) for everyone
            DateTime? date = year switch
            {
                2015 => new DateTime(2015, 9, 24), //Décret n°2015-524
                2016 => new DateTime(2016, 9, 12), //Décret n°2016-058
                2017 => new DateTime(2017, 9, 1), //Décret n°2017-065
                2018 => new DateTime(2018, 8, 22), //Décret n°2018-090
                2019 => new DateTime(2019, 8, 11), //Décret n°2019-1065
                _ => null
            };

            if (date is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "EIDALADHA-01",
                Date = date.Value,
                EnglishName = "Eid al-Adha",
                LocalName = "Eid al-Adha",
                HolidayTypes = year >= 2019 ? HolidayTypes.Public : HolidayTypes.Optional,
            };
        }

        private IEnumerable<HolidaySpecification> AdditionalHolidays(int year)
        {
            //Additional paid days off declared by decree (Code du Travail: any other day requires its own decree)
            var items = new List<(DateTime Date, string EnglishName)>();

            switch (year)
            {
                case 2001:
                    items.Add((new DateTime(2001, 4, 30), "Additional Public Holiday")); //Décret n°2001-351
                    items.Add((new DateTime(2001, 12, 24), "Christmas Eve")); //Décret n°2001-1109
                    items.Add((new DateTime(2001, 12, 31), "New Year's Eve")); //Décret n°2001-1109
                    break;
                case 2005:
                    items.Add((new DateTime(2005, 10, 31), "Additional Public Holiday")); //Décret n°2005-721
                    break;
                case 2007:
                    items.Add((new DateTime(2007, 1, 19), "Presidential Inauguration")); //Décret n°2007-006 Art. 2
                    items.Add((new DateTime(2007, 6, 25), "Bridge Day")); //Décret n°2007-006 Art. 3
                    items.Add((new DateTime(2007, 8, 9), "Opening of the Indian Ocean Island Games")); //Décret n°2007-730
                    items.Add((new DateTime(2007, 12, 24), "Bridge Day")); //Décret n°2007-006 Art. 3
                    break;
                case 2011:
                    items.Add((new DateTime(2011, 6, 3), "Additional Public Holiday")); //Décret n°2011-260
                    break;
                case 2012:
                    items.Add((new DateTime(2012, 6, 25), "Additional Public Holiday")); //Décret n°2012-630
                    items.Add((new DateTime(2012, 11, 2), "Additional Public Holiday")); //Décret n°2012-960
                    items.Add((new DateTime(2012, 12, 31), "New Year's Eve")); //Décret n°2012-1169
                    break;
                case 2015:
                    items.Add((new DateTime(2015, 1, 2), "Additional Public Holiday")); //Décret n°2014-1939
                    break;
                case 2025:
                    items.Add((new DateTime(2025, 4, 23), "Additional Public Holiday")); //Décret n°2025-415
                    break;
                case 2026:
                    items.Add((new DateTime(2026, 1, 2), "Additional Public Holiday")); //Décret n°2025-1974
                    items.Add((new DateTime(2026, 9, 25), "Commemoration of the Events of 25 September 2025")); //Décret n°2026-2212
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
                    LocalName = items[i].EnglishName,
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
                "https://en.wikipedia.org/wiki/Public_holidays_in_Madagascar",
                "https://cnlegis.gov.mg/page_cherche_dir_mots_texte/", //CNLegis: annual decrees "fixant la liste des jours fériés, chômés et payés" 2006-2026 and additional decrees
                "https://cnlegis.gov.mg/uploads/D2019-1617.pdf", //2019
                "https://cnlegis.gov.mg/uploads/D2021-011-VF.pdf", //2021
                "https://cnlegis.gov.mg/uploads/D2023-007-VF.pdf", //2023
                "https://cnlegis.gov.mg/uploads/D2024-108-VF.pdf", //2024
                "https://cnlegis.gov.mg/uploads/D2025-005-VF.pdf", //2025
                "https://cnlegis.gov.mg/uploads/D2025-415-VF.pdf", //2025
                "https://cnlegis.gov.mg/uploads/D2025-1974-VF.pdf", //2026
                "https://cnlegis.gov.mg/uploads/D2026-006-VF.pdf", //2026
                "https://cnlegis.gov.mg/uploads/D2026-2212_VF.pdf", //2026
            ];
        }
    }
}
