using System;

namespace Dmitriev_Gerber4kurs_PR7_Classes
{
    public class Methods
    {
        public int Calculate(decimal quantityMaterialInProduct, decimal defectsPercentage, int quantityProduct)
        {
            if (quantityMaterialInProduct <= 0 || defectsPercentage <= 0 || quantityProduct <= 0) return -1;
            decimal result = 0;
            result = quantityMaterialInProduct * decimal.Parse(quantityProduct.ToString());
            result += result * defectsPercentage / 100;
            result = Math.Ceiling(result);
            return int.Parse(result.ToString());
        }
    }
}
