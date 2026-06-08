using Grpc.Core;
using orderService.Services;


namespace orderService
{
    public class OrderGrpcService : OrderGrpc.OrderGrpcBase
    {
        private readonly OrderProcessingService _orderService;

        public OrderGrpcService(OrderProcessingService orderService)
        {
            _orderService = orderService;
        }

        public override async Task<PlaceOrderReply> PlaceOrder(PlaceOrderRequest request, ServerCallContext context)
        {
            var items = request.Items.Select(i => (i.ItemId, i.Quantity)).ToList();
            var result = await _orderService.ProcessOrder(request.CusId, items);

            return new PlaceOrderReply { Success = result.success, Msg = result.msg };
        }
    }
}