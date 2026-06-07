using Solnet.Rpc;

namespace FinGuard.Api.Services;

public class SolanaService
{
    private readonly IRpcClient _client;

    public SolanaService()
    {
        // Connecting to Solana Mainnet
        _client = ClientFactory.GetClient(Cluster.MainNet);
    }

    public async Task<decimal> GetWalletBalance(string address)
    {
        var result = await _client.GetBalanceAsync(address);
        if (result.WasSuccessful)
        {
            // Solana balances are in Lamports (1 SOL = 1,000,000,000 Lamports)
            return (decimal)result.Result.Value / 1000000000;
        }
        return 0;
    }
}