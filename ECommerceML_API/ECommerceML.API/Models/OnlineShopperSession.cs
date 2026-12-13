
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using System.Collections.Generic;


namespace ECommerceML.API.Models
{
    [Table("onlineshoppersessions")]
    public class OnlineShopperSession
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("administrative")]
        public int Administrative { get; set; }

        [Column("administrativeduration")]
        public double AdministrativeDuration { get; set; }

        [Column("informational")]
        public int Informational { get; set; }

        [Column("informationalduration")]
        public double InformationalDuration { get; set; }

        [Column("productrelated")]
        public int ProductRelated { get; set; }

        [Column("productrelatedduration")]
        public double ProductRelatedDuration { get; set; }

        [Column("bouncerates")]
        public double BounceRates { get; set; }

        [Column("exitrates")]
        public double ExitRates { get; set; }

        [Column("pagevalues")]
        public double PageValues { get; set; }

        [Column("specialday")]
        public double SpecialDay { get; set; }

        [Column("month")]
        public string Month { get; set; } = string.Empty;

        [Column("operatingsystems")]
        public int OperatingSystems { get; set; }

        [Column("browser")]
        public int Browser { get; set; }

        [Column("region")]
        public int Region { get; set; }

        [Column("traffictype")]
        public int TrafficType { get; set; }

        [Column("visitortype")]
        public string VisitorType { get; set; } = string.Empty;

        [Column("weekend")]
        public bool Weekend { get; set; }

        [Column("revenue")]
        public bool Revenue { get; set; }

    public ICollection<Prediction> Predictions { get; set; } = new List<Prediction>();

    }

}
