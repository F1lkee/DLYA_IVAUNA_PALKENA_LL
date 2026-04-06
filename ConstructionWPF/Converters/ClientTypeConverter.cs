using System;
using System.Globalization;
using System.Windows.Data;
using ConstructionLib.Models;

namespace ConstructionWPF.Converters  // ✅ ПРОВЕРЬТЕ ЭТО!
{
    public class ClientTypeConverter : IValueConverter  // ✅ public и IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ClientType clientType)
            {
                return clientType switch
                {
                    ClientType.Individual => "Физ. лицо",
                    ClientType.LegalEntity => "Юр. лицо",
                    ClientType.Government => "Гос. заказчик",
                    _ => clientType.ToString()
                };
            }
            return value?.ToString() ?? "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}