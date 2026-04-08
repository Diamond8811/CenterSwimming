using System;
using System.ComponentModel;

namespace CenterSwimming.Model
{
    public partial class Service
    {
        public double? FinalPrice
        {
            get
            {
                if (Discount.HasValue && Discount.Value > 0)
                    return (double)Cost * (1 - Discount.Value / 100.0);
                return null;
            }
        }

        public string OriginalPriceDisplay => Cost.ToString("F2") + " руб.";

        public string FinalPriceDisplay => FinalPrice.HasValue ? FinalPrice.Value.ToString("F2") + " руб." : null;

        public string CardBackground => (Discount ?? 0) > 15 ? "#2E8B57" : "#FFFFFF";

        public System.Windows.Visibility StrikeThroughVisibility =>
            (Discount ?? 0) > 0 ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;

        public System.Windows.Visibility FinalPriceVisibility =>
            (Discount ?? 0) > 0 ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;

        public string DiscountPercent => Discount.HasValue ? Discount.Value.ToString("F0") + "%" : "0%";

        public string LessonsCount => Count + " занятий";

        public string DurationText => DurationInMinutes + " мин.";
    }
}