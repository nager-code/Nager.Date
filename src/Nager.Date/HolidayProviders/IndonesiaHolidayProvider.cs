using Nager.Date.Extensions;
using Nager.Date.Models;
using Nager.Date.ReligiousProviders;
using System;
using System.Collections.Generic;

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
            //TODO: Add chinise calendar
            //TODO: Add Balinese Saka calendar support
            //TODO: Add islamic calendar support
            //TODO: Add Buddhist calendar

            //Add Chinese New Year (Tahun Baru Imlek)
            //Add Day of Silence (Hari Raya Nyepi-Tahun Baru Saka)
            //Add Ascension of the Prophet (Isra Mi'raj Nabi Muhammad)
            //Add Eid al-Fitr (Hari Raya Idul Fitri)
            //Add Feast of the Sacrifice (Hari Raya Idul Adha)
            //Add Islamic New Year (Tahun Baru Islam 1440 Hijriah)
            //Add Birth of the Prophet (Maulid Nabi Muhammad)

            //Keppres 8/2024 (29 January 2024) renamed the Christian holidays from "Isa Almasih" to "Yesus Kristus"
            var useYesusKristusNomenclature = year >= 2024;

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
                new HolidaySpecification
                {
                    Id = "CHRISTMASDAY-01",
                    Date = new DateTime(year, 12, 25),
                    EnglishName = "Christmas Day",
                    LocalName = useYesusKristusNomenclature ? "Kelahiran Yesus Kristus" : "Hari Raya Natal",
                    HolidayTypes = HolidayTypes.Public,
                },
                this._catholicProvider.GoodFriday(useYesusKristusNomenclature ? "Wafat Yesus Kristus" : "Wafat Isa Almasih", year),
                this._catholicProvider.AscensionDay(useYesusKristusNomenclature ? "Kenaikan Yesus Kristus" : "Kenaikan Isa Almasih", year)
            };

            holidaySpecifications.AddIfNotNull(this.LabourDay(year));
            holidaySpecifications.AddIfNotNull(this.PancasilaDay(year));
            holidaySpecifications.AddIfNotNull(this.EasterSunday(year));

            return holidaySpecifications;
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

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://en.wikipedia.org/wiki/Public_holidays_in_Indonesia",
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
