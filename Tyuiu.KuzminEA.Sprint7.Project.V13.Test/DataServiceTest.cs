using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.KuzminEA.Sprint7.Project.V13.Lib;

namespace Tyuiu.KuzminEA.Sprint7.Project.V13.Test
{
    [TestClass]
    public class DataServiceTest
    {
        private readonly DataService ds = new DataService();

        private List<Country> CreateSampleData()
        {
            return new List<Country>
            {
                new Country
                {
                    Name = "Россия",
                    Capital = "Москва",
                    Continent = "Евразия",
                    Area = 17098246.5,
                    IsDeveloped = true,
                    Population = 146000000,
                    Nationality = "Русские",
                    Note = "Крупнейшая страна"
                },
                new Country
                {
                    Name = "Германия",
                    Capital = "Берлин",
                    Continent = "Евразия",
                    Area = 357022.0,
                    IsDeveloped = true,
                    Population = 84000000,
                    Nationality = "Немцы",
                    Note = "Промышленность"
                },
                new Country
                {
                    Name = "Бразилия",
                    Capital = "Бразилиа",
                    Continent = "Южная Америка",
                    Area = 8515767.0,
                    IsDeveloped = false,
                    Population = 214000000,
                    Nationality = "Бразильцы",
                    Note = "Южная Америка"
                }
            };
        }

        [TestMethod]
        public void CheckSaveAndLoadCsv()
        {
            string tempFile = Path.Combine(Path.GetTempPath(), $"countries_test_{Guid.NewGuid():N}.csv");
            try
            {
                List<Country> sample = CreateSampleData();
                ds.SaveToCsv(tempFile, sample);
                List<Country> loaded = ds.LoadFromCsv(tempFile);

                Assert.AreEqual(3, loaded.Count);
                Assert.AreEqual("Россия", loaded[0].Name);
                Assert.AreEqual(17098246.5, loaded[0].Area, 0.01);
                Assert.IsTrue(loaded[0].IsDeveloped);
                Assert.AreEqual(214000000, loaded[2].Population);
                Assert.IsFalse(loaded[2].IsDeveloped);
            }
            finally
            {
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }
        }

        [TestMethod]
        public void CheckFilterBySearchContinentAndDeveloped()
        {
            List<Country> sample = CreateSampleData();

            List<Country> filtered = ds.FilterAndSort(
                sample,
                searchText: "берл",
                continentFilter: "Евразия",
                developedFilter: "Да",
                sortBy: "Без сортировки",
                ascending: true);

            Assert.AreEqual(1, filtered.Count);
            Assert.AreEqual("Германия", filtered[0].Name);
        }

        [TestMethod]
        public void CheckSortByPopulationDescending()
        {
            List<Country> sample = CreateSampleData();

            List<Country> sorted = ds.FilterAndSort(
                sample,
                searchText: string.Empty,
                continentFilter: "Все",
                developedFilter: "Все",
                sortBy: "Население",
                ascending: false);

            Assert.AreEqual("Бразилия", sorted[0].Name);
            Assert.AreEqual("Россия", sorted[1].Name);
            Assert.AreEqual("Германия", sorted[2].Name);
        }

        [TestMethod]
        public void CheckCalculateStatistics()
        {
            List<Country> sample = CreateSampleData();
            CountryStatistics stats = ds.CalculateStatistics(sample);

            Assert.AreEqual(3, stats.Count);
            Assert.AreEqual(2, stats.DevelopedCount);
            Assert.AreEqual(444000000, stats.TotalPopulation);
            Assert.AreEqual(84000000, stats.MinPopulation);
            Assert.AreEqual(214000000, stats.MaxPopulation);
            Assert.AreEqual(25971035.5, stats.TotalArea, 0.01);
            Assert.AreEqual(357022.0, stats.MinArea, 0.01);
            Assert.AreEqual(17098246.5, stats.MaxArea, 0.01);
        }

        [TestMethod]
        public void CheckGetPopulationByContinent()
        {
            List<Country> sample = CreateSampleData();
            Dictionary<string, long> chartData = ds.GetPopulationByContinent(sample);

            Assert.AreEqual(2, chartData.Count);
            Assert.AreEqual(230000000, chartData["Евразия"]);
            Assert.AreEqual(214000000, chartData["Южная Америка"]);
        }
    }
}
