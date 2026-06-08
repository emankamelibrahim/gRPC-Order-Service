

using Google.Protobuf;
using Grpc.Core;

namespace InventoryService.Services
{
    public class OrderDeductionService :OrderDeduction.OrderDeductionBase
    {
        static Dictionary<int, (int qty, double price)> items = new Dictionary<int, (int qty, double price)>
        {
            { 1, (100, 9.99) },
            { 2, (50, 24.99) },
            { 3, (75, 4.99) }
        };
        public override Task<OrderDeductionOutput> recieveInventoryReq(OrderDeductionInput request, ServerCallContext context)
        {
            foreach (var item in request.Item)
            {
                if (!items.ContainsKey(item.Id))
                {
                    return Task.FromResult(new OrderDeductionOutput { Success = false, Msg = "Item not found" });
                }
                else
                {
                    if (items[item.Id].qty < item.Qty)
                    {
                        return Task.FromResult(new OrderDeductionOutput { Success = false, Msg = "Not enough stock" });

                    }

                }
            }
            double total = 0;
            foreach (var item in request.Item)
            {
                var current = items[item.Id];
                items[item.Id] = (current.qty - item.Qty, current.price);
                total += item.Qty * current.price;
            }
            return Task.FromResult(new OrderDeductionOutput { Success = true, Msg = "Successful stock deduction", Total = total });
        }
    }
}
