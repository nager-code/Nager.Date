using Nager.Date.Extensions;
using Nager.Date.Models;
using Nager.Date.ReligiousProviders;
using System;
using System.Collections.Generic;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Paraguay HolidayProvider
    /// </summary>
    internal sealed class ParaguayHolidayProvider : AbstractHolidayProvider
    {
        private readonly ICatholicProvider _catholicProvider;

        /// <summary>
        /// Paraguay HolidayProvider
        /// </summary>
        /// <param name="catholicProvider"></param>
        public ParaguayHolidayProvider(
            ICatholicProvider catholicProvider) : base(CountryCode.PY)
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
                    LocalName = "Año Nuevo",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "HEROESDAY-01",
                    Date = this.GetHeroesDayDate(year),
                    EnglishName = "Heroes' day",
                    LocalName = "Dia de los héroes",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "LABOURDAY-01",
                    Date = new DateTime(year, 5, 1),
                    EnglishName = "Labour Day",
                    LocalName = "Día de los Trabajadores",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "INDEPENDENCE-02",
                    Date = new DateTime(year, 5, 15),
                    EnglishName = "Paraguayan Independence",
                    LocalName = "Independencia",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "CHACOARMISTICE-01",
                    Date = this.GetChacoArmisticeDate(year),
                    EnglishName = "Chaco Armistice",
                    LocalName = "Dia de la Paz del Chaco",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "FOUNDINGOFASUNCION-01",
                    Date = new DateTime(year, 8, 15),
                    EnglishName = "Founding of Asunción",
                    LocalName = "Fundación de Asunción",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "VIRGINOFCAACUPE-01",
                    Date = new DateTime(year, 12, 8),
                    EnglishName = "Virgin of Caacupe",
                    LocalName = "Virgen de Caacupé",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "CHRISTMASDAY-01",
                    Date = new DateTime(year, 12, 25),
                    EnglishName = "Christmas Day",
                    LocalName = "Día de Navidad",
                    HolidayTypes = HolidayTypes.Public,
                },
                this._catholicProvider.MaundyThursday("Jueves Santo", year),
                this._catholicProvider.GoodFriday("Viernes Santo", year)
            };

            holidaySpecifications.AddIfNotNull(this.IndependenceMay14(year));
            holidaySpecifications.AddIfNotNull(this.IndependenceBicentennial(year));
            holidaySpecifications.AddIfNotNull(this.ConstitutionDay(year));
            holidaySpecifications.AddIfNotNull(this.BoqueronBattleVictoryDay(year));
            holidaySpecifications.AddRange(this.AdditionalHolidays(year));

            return holidaySpecifications;
        }

        /// <summary>
        /// Movable holidays (1 March, 12 June, 20 June, 29 September) can be moved by yearly decree
        /// to the Monday before or after (Ley 1.723/2001, since 2025 Ley 7.544/2025 Art. 2 and 3).
        /// Only moves confirmed by an official source are listed, all other years use the legal date.
        /// </summary>
        private DateTime GetHeroesDayDate(int year)
        {
            return year switch
            {
                2018 => new DateTime(2018, 2, 26), //Decreto 8.108/2017
                2019 => new DateTime(2019, 3, 4), //Moved by the executive for 2019 (Paraguay TV, 2019-06-11)
                2022 => new DateTime(2022, 2, 28), //Decreto 6.618/2022
                2023 => new DateTime(2023, 2, 27), //Decreto 7.915/2022
                2025 => new DateTime(2025, 3, 3), //Decreto 3.047/2024
                _ => new DateTime(year, 3, 1)
            };
        }

        private DateTime GetChacoArmisticeDate(int year)
        {
            return year switch
            {
                2018 => new DateTime(2018, 6, 11), //Decreto 8.108/2017
                2019 => new DateTime(2019, 6, 17), //Decreto 913/2018
                2024 => new DateTime(2024, 6, 10), //IPS Circular PR/DTH 050/2024
                2025 => new DateTime(2025, 6, 16), //Decreto 3.047/2024
                _ => new DateTime(year, 6, 12)
            };
        }

        private HolidaySpecification? IndependenceMay14(int year)
        {
            //Ley 8/1990 (promulgated 1990-05-31) only lists 15 May as Independence Day.
            //14 May was declared a holiday for 2011 by Ley 4.316/2011 and restored every year by Ley 4.531/2011 (promulgated 2011-11-21).
            if (year >= 1991 && year <= 2010)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "INDEPENDENCE-01",
                Date = new DateTime(year, 5, 14),
                EnglishName = "Paraguayan Independence",
                LocalName = "Independencia",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? IndependenceBicentennial(int year)
        {
            //Ley 4.316/2011 declares Saturday 14 May and Monday 16 May 2011 national holidays for the bicentennial of independence
            if (year != 2011)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "INDEPENDENCEBICENTENNIAL-01",
                Date = new DateTime(2011, 5, 16),
                EnglishName = "Bicentennial of Independence",
                LocalName = "Bicentenario de la Independencia Nacional",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? ConstitutionDay(int year)
        {
            //Introduced by Ley 7.544/2025 (promulgated 2025-09-03), first observed in 2026, movable holiday
            if (year < 2026)
            {
                return null;
            }

            var date = year switch
            {
                2026 => new DateTime(2026, 6, 22), //Decreto 6.215/2026
                _ => new DateTime(year, 6, 20)
            };

            return new HolidaySpecification
            {
                Id = "CONSTITUTIONDAY-01",
                Date = date,
                EnglishName = "Constitution Day",
                LocalName = "Día de la Jura de la Constitución Nacional",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? BoqueronBattleVictoryDay(int year)
        {
            //Not part of Ley 8/1990 (promulgated 1990-05-31)
            //Added by Ley 715/1995 (for five years) and permanently by Ley 1.601/2000
            if (year >= 1990 && year <= 1994)
            {
                return null;
            }

            var date = year switch
            {
                2015 => new DateTime(2015, 9, 28), //Decreto 2.755/2015
                2017 => new DateTime(2017, 10, 2), //Decreto 6.292/2016
                2021 => new DateTime(2021, 9, 27), //Decreto 5.958/2021
                2022 => new DateTime(2022, 10, 3), //Decreto 6.618/2022
                2024 => new DateTime(2024, 9, 30), //Announced by the government spokesperson 2024-06-11, IPS Circular PR/DTH 078/2024
                _ => new DateTime(year, 9, 29)
            };

            return new HolidaySpecification
            {
                Id = "BOQUERONBATTLEVICTORYDAY-01",
                Date = date,
                EnglishName = "Boqueron Battle Victory Day",
                LocalName = "Victoria de Boquerón",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private IEnumerable<HolidaySpecification> AdditionalHolidays(int year)
        {
            //Ley 7.544/2025 Art. 4 allows the executive to declare up to three additional national holidays per year by decree
            var items = new List<(DateTime Date, string EnglishName, string LocalName)>();

            switch (year)
            {
                case 2025:
                    items.Add((new DateTime(2025, 9, 5), "National Holiday (FIFA World Cup qualification)", "Feriado Nacional")); //Decreto 4.522/2025
                    items.Add((new DateTime(2025, 12, 26), "National Holiday", "Feriado Nacional")); //Decreto 5.040/2025
                    break;
                case 2026:
                    items.Add((new DateTime(2026, 6, 30), "National Holiday (FIFA World Cup)", "Feriado Nacional")); //Decreto 6.280/2026
                    items.Add((new DateTime(2026, 12, 7), "National Holiday", "Feriado Nacional")); //Presidencia, 2026-11-27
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
                "https://en.wikipedia.org/wiki/Public_holidays_in_Paraguay",
                "https://www.bacn.gov.py/leyes-paraguayas/2358/ley-n-8--por-la-cual-se-determinan-los-feriados-de-la-republica", //Ley 8/1990
                "https://www.bacn.gov.py/leyes-paraguayas/792/ley-n-715--amplia-la-ley-no-0890-", //Ley 715/1995
                "https://www.bacn.gov.py/leyes-paraguayas/1677/ley-n-1601--modifica-el-articulo-1-de-la-ley-no-71595-que-amplia-la-ley-n-0890-por-la-cual-se-determinan-los-feriados-de-la-republica", //Ley 1.601/2000
                "https://www.bacn.gov.py/leyes-paraguayas/634/ley-n-1723--autoriza-al-poder-ejecutivo-a-trasladar-los-feriados-nacionales-al-dia-lunes", //Ley 1.723/2001
                "https://www.bacn.gov.py/leyes-paraguayas/2778/ley-n-4316-declara-feriado-nacional-los-dias-sabado-14-y-lunes-16-de-mayo-de-2011-con-motivo-de-la-celebracion-del-bicentenario-de-la-independencia-nacional", //Ley 4.316/2011
                "https://www.bacn.gov.py/leyes-paraguayas/3831/ley-n-4531-restablece-el-dia-14-de-mayo-de-cada-ano-como-feriado-nacional", //Ley 4.531/2011
                "https://www.bacn.gov.py/leyes-paraguayas/12908/ley-n-75442025--que-determina-los-feriados-nacionales-de-la-repblica-del-paraguay-se-establecen-los-feriados-mviles-y-se-faculta-al-poder-ejecutivo-a-instituir-otros-feriados-en-situaciones-especiales", //Ley 7.544/2025
                "https://www.ip.gov.py/ip/2015/09/23/feriado-del-29-de-setiembre-se-adelanta-un-dia/", //2015
                "https://www.ip.gov.py/ip/2017/09/25/el-domingo-1-de-octubre-se-adelanta-la-hora-oficial/", //2017
                "https://www.ip.gov.py/ip/2017/11/21/ejecutivo-decreta-traslado-de-dias-feriados-en-el-2018/", //2018
                "https://www.paraguaytv.gov.py/2019/06/11/feriado-por-la-paz-del-chaco-pasa-al-lunes-17-de-junio/", //2019
                "https://www.ip.gov.py/ip/ejecutivo-mantiene-feriado-por-la-paz-del-chaco-en-el-viernes-12-de-junio/", //2020
                "https://ip.gov.py/ip/ejecutivo-oficializa-traslado-del-feriado-por-la-batalla-de-boqueron-para-el-lunes-27", //2021
                "https://www.ip.gov.py/ip/2022/02/05/por-decreto-trasladan-feriados-del-1-de-marzo-y-29-de-setiembre/", //2022
                "https://www.ip.gov.py/ip/ejecutivo-oficializa-traslado-de-feriado-del-1-de-marzo-al-27-de-febrero/", //2023
                "https://portal.ips.gov.py/sistemas/ipsportal/contenido.php?c=355", //2024
                "https://www.ip.gov.py/ip/2024/06/11/ejecutivo-oficializa-traslado-del-feriado-por-la-batalla-de-boqueron-para-el-lunes-30/", //2024
                "https://www.ip.gov.py/ip/2024/12/18/ejecutivo-dispone-traslado-de-dos-feriados-en-el-2025-para-fomentar-el-turismo/", //2025
                "https://www.ip.gov.py/ip/2025/09/04/clasificacion-de-la-albirroja-pena-oficializa-feriado-de-este-viernes/", //2025
                "https://www.ip.gov.py/ip/2025/12/04/presidente-oficializa-feriado-del-26-de-diciembre-anadiendo-un-dia-para-compartir-en-las-fiestas/", //2025
                "https://ip.gov.py/ip/2026/06/09/gobierno-traslada-feriado-por-la-jura-de-la-constitucion-de-1992-al-lunes-22", //2026
                "https://www.presidencia.gov.py/noticias/presidente-pena-decreta-feriado-nacional-tras-la-historica-clasificacion-de-la-albirroja/", //2026
                "https://www.presidencia.gov.py/noticias/presidente-pedro-alliana-anuncia-reduccion-de-g-600-por-kilo-del-gas-de-petropar-y-declara-feriado-el-7-de-diciembre/", //2026
            ];
        }
    }
}
