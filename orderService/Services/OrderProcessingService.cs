using InventoryService;
using PaymentService;

namespace orderService.Services
{
    public class OrderProcessingService
    {
        private readonly DeductBalance.DeductBalanceClient _balClient;
        private readonly OrderDeduction.OrderDeductionClient _ordClient;

        public OrderProcessingService(DeductBalance.DeductBalanceClient balClient, OrderDeduction.OrderDeductionClient ordClient)
        {
            _balClient = balClient;
            _ordClient = ordClient;
        }

        public async Task<(bool success, string msg)> ProcessOrder(int cusId, List<(int itemId, int quantity)> items)
        {
            var inventoryRequest = new OrderDeductionInput();
            foreach (var item in items)
            {
                inventoryRequest.Item.Add(new ItemDetails { Id = item.itemId, Qty = item.quantity });
            }

            var inventoryRes = await _ordClient.recieveInventoryReqAsync(inventoryRequest);
            if (!inventoryRes.Success)
                return (false, inventoryRes.Msg);

            var balanceRequest = new BalanceDeductionInput
            {
                CustId = cusId,
                Total = inventoryRes.Total
            };

            var paymentRes = await _balClient.recievePaymentReqAsync(balanceRequest);
            if (!paymentRes.Success)
                return (false, paymentRes.Msg);

            return (true, paymentRes.Msg);
        }
    }
}