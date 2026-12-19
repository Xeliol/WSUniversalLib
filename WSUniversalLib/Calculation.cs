using System;

namespace WSUniversalLib
{
    public class Calculation
    {
        public int GetQuantityForOrder(int categoryId, int supplierId, int count, float price, float discount)
        {
            // Проверка корректности количества и цены
            if (count <= 0 || price <= 0)
            {
                return -1;
            }

            // Проверка корректности скидки
            if (discount < 0 || discount >= 100)
            {
                return -1;
            }

            // Коэффициент категории товара
            double categoryCoefficient;
            switch (categoryId)
            {
                case 1:
                    categoryCoefficient = 1.15;
                    break;
                case 2:
                    categoryCoefficient = 1.4;
                    break;
                case 3:
                    categoryCoefficient = 2.05;
                    break;
                default:
                    return -1; // Несуществующий идентификатор категории
            }

            // Процент страхового запаса (потерь при логистике) по поставщику
            double defectRate;
            switch (supplierId)
            {
                case 1:
                    defectRate = 0.003;
                    break;
                case 2:
                    defectRate = 0.0012;
                    break;
                default:
                    return -1; // Несуществующий идентификатор поставщика
            }

            // Расчет базового объема закупки
            double priceWithDiscount = (double)price * (1.0 - (double)discount / 100.0);
            double baseVolume = count * priceWithDiscount * categoryCoefficient;

            // Учет страхового запаса
            double totalVolume = baseVolume / (1.0 - defectRate);

            // Округление до ближайшего большего целого
            return (int)Math.Ceiling(totalVolume);
        }
    }
}
