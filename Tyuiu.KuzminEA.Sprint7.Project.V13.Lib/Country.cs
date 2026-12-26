using System.ComponentModel;

namespace Tyuiu.KuzminEA.Sprint7.Project.V13.Lib
{
    public class Country
    {
        [DisplayName("Страна")]
        public string Name { get; set; } = string.Empty;

        [DisplayName("Столица")]
        public string Capital { get; set; } = string.Empty;

        [DisplayName("Часть света")]
        public string Continent { get; set; } = string.Empty;

        [DisplayName("Площадь (кв. км)")]
        public double Area { get; set; }

        [DisplayName("Экон. развитая")]
        public bool IsDeveloped { get; set; }

        [DisplayName("Население (чел.)")]
        public long Population { get; set; }

        [DisplayName("Национальность")]
        public string Nationality { get; set; } = string.Empty;

        [DisplayName("Примечание")]
        public string Note { get; set; } = string.Empty;
    }
}
