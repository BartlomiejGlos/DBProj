using Dapper;

using DBModel.ModelDapper;
namespace stDbSetup
{
    public static class DapperQuery
    {
        public static async Task GetMostSoldCategoriesAsync()
        {
            var startInput = CreationHelpers.InputForFieldNClr("Enter start date (yyyy-MM-dd): ");
            var endInput = CreationHelpers.InputForFieldNClr("Enter end date (yyyy-MM-dd): ");
            var startDate = DateTime.Parse(startInput);
            var endDate = DateTime.Parse(endInput);
            var db = new DapperDbContext();
            using var conn = db.CreateConnection();
            var sql = @"
        SELECT c.GPCID, c.GPCName, SUM(iq.Quantity) AS TotalQuantity
        FROM OrderDetails od
        JOIN ItemsOrderQuantities iq ON od.Id = iq.FK_OrderDetailsId
        JOIN ItemHeaders ih ON iq.FK_ItemHeaderId = ih.Id
        JOIN AttributeItemJuctions aij ON ih.FK_ItemId = aij.FK_Item
        JOIN GPCAttributesJunction gpcAttr ON aij.FK_ClassAttributeJunction = gpcAttr.Id
        JOIN GPCClassification c ON gpcAttr.FK_GPCId = c.Id
        WHERE od.PurchaseDate >= @StartDate AND od.PurchaseDate < @EndDate
        GROUP BY c.GPCID, c.GPCName
        ORDER BY SUM(iq.Quantity) DESC
        ";
            var result = await conn.QueryAsync<DapperMostSoldCategory>(sql, new { StartDate = startDate, EndDate = endDate });
            foreach (var row in result)
            {
                Console.WriteLine("GPCID: " + row.GPCID + " GPCName: " + row.GPCName + " TotalQuantity: " + row.TotalQuantity);
            }
        }
    }
}
