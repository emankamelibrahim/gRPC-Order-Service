using Grpc.Core;

namespace PaymentService.Services
{
    public class BalanceDeductionService: DeductBalance.DeductBalanceBase 
    {
        static Dictionary<int, double> custData = new Dictionary<int, double>
        {
            {1,1000},
            {2,2000},
            {3,1},

        };
        public override Task<BalanceDeductionOutput> recievePaymentReq(BalanceDeductionInput response, ServerCallContext context)
        {
            if (!custData.ContainsKey(response.CustId)){
                return Task.FromResult(new BalanceDeductionOutput { Success = false, Msg = "Customer not found" });

            }
            else
            {
                if(response.Total> custData[response.CustId])
                {
                    return Task.FromResult(new BalanceDeductionOutput { Success = false, Msg = "Not enough balance" });
                }
                else
                {
                    custData[response.CustId] -= response.Total;
                    return Task.FromResult(new BalanceDeductionOutput { Success = true, Msg = "Successful transaction" });

                }
            }
        }
    }
}
