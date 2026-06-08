using InventoryService;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using orderService.Models;
using PaymentService;

namespace orderService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : Controller
    {
        private readonly DeductBalance.DeductBalanceClient _balClient;
        private readonly OrderDeduction.OrderDeductionClient _ordClient;
        public OrderController(DeductBalance.DeductBalanceClient balClient, OrderDeduction.OrderDeductionClient ordClient)
        {
            _balClient = balClient;
            _ordClient = ordClient;
        }

        [HttpPost]
        public async Task<IActionResult> PlaceOrder([FromBody] OrderRequest request)
        {
            var inventoryRequest = new OrderDeductionInput();
            foreach (var item in request.Items)
            {
                inventoryRequest.Item.Add(new ItemDetails { Id = item.ItemId, Qty = item.Quantity });
            }
            var Inventoryres = await _ordClient.recieveInventoryReqAsync(inventoryRequest);
            if (!Inventoryres.Success) 
            {
                return BadRequest(Inventoryres.Msg);

            }
            else 
            {
                var balanceRequest = new BalanceDeductionInput();
                balanceRequest.CustId = request.CusId;
                balanceRequest.Total = Inventoryres.Total;

                var Paymentres = await _balClient.recievePaymentReqAsync(balanceRequest);
                if (!Paymentres.Success) 
                {
                    return BadRequest(Paymentres.Msg);

                }
                else
                {
                    return Ok(Paymentres.Msg);

                }

            }

        }

    }
}
