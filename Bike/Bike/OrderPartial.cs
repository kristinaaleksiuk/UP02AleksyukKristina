using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bike
{
    public partial class Orders
    {
        /// <summary>
        /// Формирует строку состава заказа вида "Артикул, Количество, ...".
        /// </summary>
        public string ArticlesSummary => string.Join(", ", OrderItems.Select(oi => $"{oi.Products.Article}, {oi.Quantity}"));
    }
}

