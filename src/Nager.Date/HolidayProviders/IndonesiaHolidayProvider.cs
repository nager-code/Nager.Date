using Nager.Date.Extensions;
using Nager.Date.Models;
using Nager.Date.ReligiousProviders;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Indonesia HolidayProvider
    /// </summary>
    internal sealed class IndonesiaHolidayProvider : AbstractHolidayProvider
    {
        private readonly ICatholicProvider _catholicProvider;

        /// <summary>
        /// Indonesia HolidayProvider
        /// </summary>
        /// <param name="catholicProvider"></param>
        public IndonesiaHolidayProvider(
            ICatholicProvider catholicProvider) : base(CountryCode.ID)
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
                    LocalName = "Tahun Baru Masehi",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "INDEPENDENCEDAY-01",
                    Date = new DateTime(year, 8, 17),
                    EnglishName = "Independence Day",
                    LocalName = "Hari Ulang Tahun Kemerdekaan Republik Indonesia",
                    HolidayTypes = HolidayTypes.Public,
                },
                this.ChristmasDay(year),
                this.GoodFriday(year),
                this.AscensionDay(year)
            };

            holidaySpecifications.AddIfNotNull(this.LabourDay(year));
            holidaySpecifications.AddIfNotNull(this.PancasilaDay(year));
            holidaySpecifications.AddIfNotNull(this.EasterSunday(year));
            holidaySpecifications.AddIfNotNull(this.ChineseNewYear(year));

            //The dates of the Islamic, Balinese Saka and Buddhist holidays are set every year by the joint decree
            //of the Ministers of Religious Affairs, Manpower and Administrative Reform (SKB 3 Menteri).
            //They are not calculated, only the years with a published decree are listed.
            holidaySpecifications.AddIfNotNull(this.IsraMiraj(year));
            holidaySpecifications.AddIfNotNull(this.IsraMirajSecondOccurrence(year));
            holidaySpecifications.AddIfNotNull(this.DayOfSilence(year));
            holidaySpecifications.AddIfNotNull(this.EidAlFitrFirstDay(year));
            holidaySpecifications.AddIfNotNull(this.EidAlFitrSecondDay(year));
            holidaySpecifications.AddIfNotNull(this.EidAlAdha(year));
            holidaySpecifications.AddIfNotNull(this.VesakDay(year));
            holidaySpecifications.AddIfNotNull(this.IslamicNewYear(year));
            holidaySpecifications.AddIfNotNull(this.ProphetMuhammadsBirthday(year));

            return holidaySpecifications;
        }

        private HolidaySpecification ChristmasDay(int year)
        {
            //Keppres 8/2024 (29 January 2024) renamed "Hari Raya Natal" to "Kelahiran Yesus Kristus"
            var localName = year >= 2024
                ? "Kelahiran Yesus Kristus"
                : "Hari Raya Natal";

            return new HolidaySpecification
            {
                Id = "CHRISTMASDAY-01",
                Date = new DateTime(year, 12, 25),
                EnglishName = "Christmas Day",
                LocalName = localName,
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification GoodFriday(int year)
        {
            //Keppres 8/2024 (29 January 2024) renamed "Wafat Isa Almasih" to "Wafat Yesus Kristus"
            var localName = year >= 2024
                ? "Wafat Yesus Kristus"
                : "Wafat Isa Almasih";

            return this._catholicProvider.GoodFriday(localName, year);
        }

        private HolidaySpecification AscensionDay(int year)
        {
            //Keppres 8/2024 (29 January 2024) renamed "Kenaikan Isa Almasih" to "Kenaikan Yesus Kristus"
            var localName = year >= 2024
                ? "Kenaikan Yesus Kristus"
                : "Kenaikan Isa Almasih";

            return this._catholicProvider.AscensionDay(localName, year);
        }

        private HolidaySpecification? LabourDay(int year)
        {
            //Keppres 24/2013 (29 July 2013) set 1 May as a national holiday, first observed in 2014
            //(it had been removed as a holiday by Keppres 148/1968)
            if (year < 2014)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "LABOURDAY-01",
                Date = new DateTime(year, 5, 1),
                EnglishName = "Labour Day",
                LocalName = "Hari Buruh Internasional",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? PancasilaDay(int year)
        {
            //Keppres 24/2016 (1 June 2016) set 1 June as a national holiday, valid from 2017
            if (year < 2017)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "PANCASILADAY-01",
                Date = new DateTime(year, 6, 1),
                EnglishName = "Pancasila Day",
                LocalName = "Hari Lahir Pancasila",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? EasterSunday(int year)
        {
            //Easter Sunday (Kebangkitan Yesus Kristus) was added as a national holiday by Keppres 8/2024,
            //the SKB 3 Menteri list for 2023 does not contain it
            if (year < 2024)
            {
                return null;
            }

            return this._catholicProvider.EasterSunday("Kebangkitan Yesus Kristus (Paskah)", year);
        }

        private HolidaySpecification? ChineseNewYear(int year)
        {
            //Keppres 19/2002 (9 April 2002) made Chinese New Year (Tahun Baru Imlek) a national holiday, first observed in 2003
            if (year < 2003)
            {
                return null;
            }

            var chineseCalendar = new ChineseLunisolarCalendar();
            if (year >= chineseCalendar.MaxSupportedDateTime.Year)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "CHINESENEWYEAR-01",
                Date = chineseCalendar.ToGregorianDate(year, 1, 1),
                EnglishName = "Chinese New Year",
                LocalName = "Tahun Baru Imlek",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? IsraMiraj(int year)
        {
            DateTime? date = year switch
            {
                2025 => new DateTime(2025, 1, 27),
                2026 => new DateTime(2026, 1, 16),
                2027 => new DateTime(2027, 1, 5),
                _ => null
            };

            if (date is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "ISRAMIRAJ-01",
                Date = date.Value,
                EnglishName = "Isra and Mi'raj",
                LocalName = "Isra Mikraj Nabi Muhammad SAW",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? IsraMirajSecondOccurrence(int year)
        {
            //The Islamic year is shorter than the Gregorian year, so 27 Rajab can fall twice in one year.
            //In 2027 it falls on 5 January (1448 H) and 26 December (1449 H), the SKB for 2027 lists both dates
            DateTime? date = year switch
            {
                2027 => new DateTime(2027, 12, 26),
                _ => null
            };

            if (date is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "ISRAMIRAJ-02",
                Date = date.Value,
                EnglishName = "Isra and Mi'raj",
                LocalName = "Isra Mikraj Nabi Muhammad SAW",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? DayOfSilence(int year)
        {
            DateTime? date = year switch
            {
                2025 => new DateTime(2025, 3, 29),
                2026 => new DateTime(2026, 3, 19),
                2027 => new DateTime(2027, 3, 8),
                _ => null
            };

            if (date is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "DAYOFSILENCE-01",
                Date = date.Value,
                EnglishName = "Day of Silence",
                LocalName = "Hari Suci Nyepi",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private static DateTime? GetEidAlFitrFirstDay(int year)
        {
            return year switch
            {
                2025 => new DateTime(2025, 3, 31),
                2026 => new DateTime(2026, 3, 21),
                2027 => new DateTime(2027, 3, 10),
                _ => null
            };
        }

        private HolidaySpecification? EidAlFitrFirstDay(int year)
        {
            var firstDay = GetEidAlFitrFirstDay(year);
            if (firstDay is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "EIDALFITR-01",
                Date = firstDay.Value,
                EnglishName = "Eid al-Fitr",
                LocalName = "Idulfitri",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? EidAlFitrSecondDay(int year)
        {
            //Idulfitri is a national holiday on two consecutive days
            var firstDay = GetEidAlFitrFirstDay(year);
            if (firstDay is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "EIDALFITR-02",
                Date = firstDay.Value.AddDays(1),
                EnglishName = "Eid al-Fitr",
                LocalName = "Idulfitri",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? EidAlAdha(int year)
        {
            DateTime? date = year switch
            {
                2025 => new DateTime(2025, 6, 6),
                2026 => new DateTime(2026, 5, 27),
                2027 => new DateTime(2027, 5, 17),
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
                LocalName = "Iduladha",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? VesakDay(int year)
        {
            DateTime? date = year switch
            {
                2025 => new DateTime(2025, 5, 12),
                2026 => new DateTime(2026, 5, 31),
                2027 => new DateTime(2027, 5, 20),
                _ => null
            };

            if (date is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "VESAKDAY-01",
                Date = date.Value,
                EnglishName = "Vesak Day",
                LocalName = "Hari Raya Waisak",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? IslamicNewYear(int year)
        {
            DateTime? date = year switch
            {
                2025 => new DateTime(2025, 6, 27),
                2026 => new DateTime(2026, 6, 16),
                2027 => new DateTime(2027, 6, 6),
                _ => null
            };

            if (date is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "ISLAMICNEWYEAR-01",
                Date = date.Value,
                EnglishName = "Islamic New Year",
                LocalName = "1 Muharam Tahun Baru Islam",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? ProphetMuhammadsBirthday(int year)
        {
            DateTime? date = year switch
            {
                2025 => new DateTime(2025, 9, 5),
                2026 => new DateTime(2026, 8, 25),
                2027 => new DateTime(2027, 8, 15),
                _ => null
            };

            if (date is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "PROPHETMUHAMMADSBIRTHDAY-01",
                Date = date.Value,
                EnglishName = "Prophet Muhammad's Birthday",
                LocalName = "Maulid Nabi Muhammad SAW",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://en.wikipedia.org/wiki/Public_holidays_in_Indonesia",
                "https://peraturan.bpk.go.id/Details/56514/keppres-no-19-tahun-2002", //Keppres 19/2002, Chinese New Year since 2003
                "https://peraturan.go.id/files/13kp024.pdf", //Keppres 24/2013, Labour Day since 2014
                "https://peraturan.bpk.go.id/Details/54321/keppres-no-24-tahun-2016", //Keppres 24/2016, Pancasila Day since 2017
                "https://setkab.go.id/berlaku-mulai-2017-presiden-jokowi-tetapkan-1-juni-sebagai-hari-libur-nasional/", //2017
                "https://peraturan.bpk.go.id/Details/276688/keppres-no-8-tahun-2024", //Keppres 8/2024, Easter Sunday, new nomenclature
                "https://setkab.go.id/inilah-isi-keppres-nomor-8-tahun-2024-tentang-hari-hari-libur/", //2024
                "https://kemenkopmk.go.id/sites/default/files/pengumuman/2022-10/SKB%20LibNas%20dan%20CuBer%202023_0.pdf", //2023
                "https://setkab.go.id/pemerintah-tetapkan-hari-libur-nasional-dan-cuti-bersama-tahun-2025/", //2025
                "https://setneg.go.id/baca/index/inilah_skb_3_menteri_libur_nasional_dan_cuti_bersama_2026", //2026
                "https://setneg.go.id/baca/index/inilah_skb_3_menteri_libur_nasional_dan_cuti_bersama_2027", //2027
            ];
        }
    }
}
