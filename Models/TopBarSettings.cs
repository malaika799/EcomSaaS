namespace EcomSaaS.Models
{
    public class TopBarSettings
    {
        public int Id { get; set; }

        // Promo slider messages (store as JSON string or separate table)
        public string PromoMessagesJson { get; set; } // e.g. ["Free shipping over $75", "Summer sale 70% off"]

        // Which currencies to show in the dropdown
        public string AvailableCurrenciesJson { get; set; } // e.g. ["USD","EUR","GBP","PKR"]

        // Which languages to show
        public string AvailableLanguagesJson { get; set; } // e.g. ["English","العربية","اردو"]

        // Default selections
        public string DefaultCurrency { get; set; }
        public string DefaultLanguage { get; set; }
    }
}