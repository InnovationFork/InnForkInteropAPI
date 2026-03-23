using InnFork.Blockchain.NEO3;
using InnForkInteropAPI.BlockChain.NeoN3.NeoSC_Helpers.MessagesParsing;
using Neo;
using Neo.Extensions;
using Neo.Network.P2P.Payloads;
using Neo.Network.RPC;
using Neo.Network.RPC.Models;
using Neo.SmartContract;
using Neo.SmartContract.Manifest;
using Neo.VM;
using Neo.Wallets;
using static InnFork.Blockchain.NEO3.NeoRPCClientService;
using AiModeratorContract = InnForkInteropAPI.BlockChain.NeoN3.SC_Wrappers.IFPlatform.Ai_Moderator_API;
using InfrastructureContract = InnForkInteropAPI.BlockChain.NeoN3.SC_Wrappers.IFPlatform.SCPlatform_Infrastructure;
using InvestingContract = InnForkInteropAPI.BlockChain.NeoN3.SC_Wrappers.IFPlatform.SCPlatform_Investing;
using Logic1 = InnForkInteropAPI.BlockChain.NeoN3.SC_Wrappers.IFPlatform.SCPlatform_Logic1;
using Logic2 = InnForkInteropAPI.BlockChain.NeoN3.SC_Wrappers.IFPlatform.SCPlatform_Logic2;
using Logic3 = InnForkInteropAPI.BlockChain.NeoN3.SC_Wrappers.IFPlatform.SCPlatform_Logic3;
using Logic4 = InnForkInteropAPI.BlockChain.NeoN3.SC_Wrappers.IFPlatform.SCPlatform_Logic4;
using Logic5 = InnForkInteropAPI.BlockChain.NeoN3.SC_Wrappers.IFPlatform.SCPlatform_Logic5;
using ProductShopContract = InnForkInteropAPI.BlockChain.NeoN3.SC_Wrappers.IFPlatform.SCPlatform_ProductShop;




namespace InnFork.Blockchain.NEO3
{
    public enum NeoN3Scope { CallByEntry, Global }

    public class SignVerifyResponse
    {
        public string? PublicKey { get; set; }
        public string? Message { get; set; }
        public bool Error { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public interface INeoSCInterop
    {
        static Dictionary<string, UInt160> InnforkGatewayAddresses { get; set; }
        string? DefaultUserWIF { get; set; }
        bool TestNet { get; }

        Task<T?> InvokeAsync<T>(UInt160 contractScriptHash, string methodName, NeoN3Scope scope, ContractParameter[] parameters, int extraNetworkFee = 0, int extraSystemFee = 0, CancellationToken cancellationToken = default);
        Task<T?> InvokeAsync<T>(UInt160 contractScriptHash, string methodName, NeoN3Scope scope, InnFork_RpcStack[] rpcStackArgs, int extraNetworkFee = 0, int extraSystemFee = 0, CancellationToken cancellationToken = default);
        Task<T?> TestInvokeAsync<T>(UInt160 contractScriptHash, string methodName, NeoN3Scope scope, ContractParameter[] parameters, CancellationToken cancellationToken = default);
        Task<T?> TestInvokeAsync<T>(UInt160 contractScriptHash, string methodName, NeoN3Scope scope, InnFork_RpcStack[] rpcStackArgs, CancellationToken cancellationToken = default);
    }

    public partial class NeoSCInterop : INeoSCInterop
    {
        private readonly NeoRpcClientOptions _options;

        public NeoSCInterop(bool useTestNet = true)
            : this(NeoRpcClientOptions.CreateDefault(useTestNet))
        {
            InfrastructureContract.ContractHash = UInt160.Parse("0x16df6ac25d778263d8162f1d1682677a09e682d1");

            Logic1.ContractHash = UInt160.Parse("0x96d4ccac5213ed90f574d70b57087276c4f256c9");
            Logic2.ContractHash = UInt160.Parse("0xd769a0e844a2222720a950a6f84b062ac064bd99");
            Logic3.ContractHash = UInt160.Parse("0x947b18857d4eb8a0b7fa304b18f5a874053e612e");
            Logic4.ContractHash = UInt160.Parse("0x74aaf03ddd6535d250169d95a568d01ab12d7118");
            Logic5.ContractHash = UInt160.Parse("0x34e377b4412f17c51d72be19516550844c74831f");

            ProductShopContract.ContractHash = UInt160.Parse("0xfbb8f364f082f85f5a8474a1c63394c140c3ce8e");
            AiModeratorContract.ContractHash = UInt160.Parse("0xbe0fe0adc0702a7773723517f8d98b36393bb1c2");
            InvestingContract.ContractHash = UInt160.Parse("0x94dca07d1de6c84a3a462f73fbe20bed19671e71");
        }

        public NeoSCInterop(NeoRpcClientOptions options, NeoRPCClientService? clientService = null)
        {
            _options = options ?? throw new ArgumentNullException(nameof(options));
            _clientService = clientService ?? new NeoRPCClientService(_options);


            InfrastructureContract.ContractHash = UInt160.Parse("0x16df6ac25d778263d8162f1d1682677a09e682d1");

            Logic1.ContractHash = UInt160.Parse("0x96d4ccac5213ed90f574d70b57087276c4f256c9");
            Logic2.ContractHash = UInt160.Parse("0xd769a0e844a2222720a950a6f84b062ac064bd99");
            Logic3.ContractHash = UInt160.Parse("0x947b18857d4eb8a0b7fa304b18f5a874053e612e");
            Logic4.ContractHash = UInt160.Parse("0x74aaf03ddd6535d250169d95a568d01ab12d7118");
            Logic5.ContractHash = UInt160.Parse("0x34e377b4412f17c51d72be19516550844c74831f");

            ProductShopContract.ContractHash = UInt160.Parse("0xfbb8f364f082f85f5a8474a1c63394c140c3ce8e");
            AiModeratorContract.ContractHash = UInt160.Parse("0xbe0fe0adc0702a7773723517f8d98b36393bb1c2");
            InvestingContract.ContractHash = UInt160.Parse("0x94dca07d1de6c84a3a462f73fbe20bed19671e71");

            InnforkGatewayAddresses = new Dictionary<string, UInt160>
                    {
                        { "Infrastructure", InfrastructureContract.ContractHash },
                        { "Logic1", Logic1.ContractHash },
                        { "Logic2", Logic2.ContractHash },
                        { "Logic3", Logic3.ContractHash },
                        { "Logic4", Logic4.ContractHash },
                        { "Logic5", Logic5.ContractHash },
                        { "ProductShop", ProductShopContract.ContractHash },
                        { "AiModerator", AiModeratorContract.ContractHash },
                        { "Investing", InvestingContract.ContractHash },
                        { "default", InfrastructureContract.ContractHash }
                    };

        }

        public NeoSCInterop()
        {
        }

        private readonly NeoRPCClientService _clientService;


        public static Dictionary<string, UInt160> InnforkGatewayAddresses { get; set; } = new Dictionary<string, UInt160>
        {
            { "Infrastructure", InfrastructureContract.ContractHash },
            { "Logic1", Logic1.ContractHash },
            { "Logic2", Logic2.ContractHash },
            { "Logic3", Logic3.ContractHash },
            { "Logic4", Logic4.ContractHash },
            { "Logic5", Logic5.ContractHash },
            { "ProductShop", ProductShopContract.ContractHash },
            { "AiModerator", AiModeratorContract.ContractHash },
            { "Investing", InvestingContract.ContractHash },
            { "default", InfrastructureContract.ContractHash }
        };

        public string? DefaultUserWIF { get; set; } = "";

        private RpcClient rpcClient => _clientService.RpcClient;
        private ContractClient ContractClient => _clientService.ContractClient;
        public bool TestNet => _options.UseTestNet;

        // все методы ниже нужно подверхнуть рефакторингу и использовать обобщающий паттерн типизации <T>

        // ----------------------- Generic API -----------------------
        public async Task<T?> InvokeAsync<T>(
            UInt160 contractScriptHash,
            string methodName,
            NeoN3Scope scope,
            InnFork_RpcStack[] rpcStackArgs,
            int extraNetworkFee = 0,
            int extraSystemFee = 0,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(methodName)) throw new ArgumentException("MethodName required", nameof(methodName));
            if (rpcStackArgs is null) throw new ArgumentNullException(nameof(rpcStackArgs));
            if (string.IsNullOrEmpty(DefaultUserWIF)) throw new InvalidOperationException("DefaultUserWIF not set for InvokeAsync<T>");

            // Выполняем invoke и ждем ApplicationLog (универсальная ветка)
            var txHash = await InvokeAsync<string>(
                contractScriptHash,
                methodName,
                scope,
                rpcStackArgs,
                extraNetworkFee,
                extraSystemFee,
                cancellationToken).ConfigureAwait(false);

            if (typeof(T) == typeof(string))
            {
                // Возврат TxId сразу, без ожидания логов
                return (T?)(object?)txHash;
            }

            if (txHash == null) return default;

            var appLog = await GetInvokedResultsExecutionsListByTxIdAsync(txHash, cancellationToken: cancellationToken).ConfigureAwait(false);
            return CastFromApplicationLog<T>(appLog);
        }



        public Task<T?> InvokeAsync<T>(UInt160 contractScriptHash, string methodName, NeoN3Scope scope,
                                        ContractParameter[] parameters, int extraNetworkFee = 0, int extraSystemFee = 0,
                                        CancellationToken cancellationToken = default)
        {
            parameters ??= Array.Empty<ContractParameter>();
            var stacks = parameters.Select(p => new InnFork_RpcStack { Value = p }).ToArray();
            return InvokeAsync<T>(contractScriptHash, methodName, scope, stacks, extraNetworkFee, extraSystemFee, cancellationToken);
        }

        public async Task<T?> TestInvokeAsync<T>(UInt160 contractScriptHash, string methodName, NeoN3Scope scope,
                                                 InnFork_RpcStack[] rpcStackArgs, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(methodName)) throw new ArgumentException("MethodName required", nameof(methodName));
            if (rpcStackArgs is null) throw new ArgumentNullException(nameof(rpcStackArgs));

            // Convert InnFork_RpcStack[] to ContractParameter[] for Neo SDK compatibility
            var contractParameters = InnForkRpcStackConverter.ToContractParameters(rpcStackArgs);
            var invokeRes = await ContractClient.TestInvokeAsync(contractScriptHash, methodName, contractParameters).ConfigureAwait(false);

            if (typeof(T) == typeof(RpcInvokeResult))
                return (T?)(object?)invokeRes;

            // Тестовый вызов не возвращает TxId/ApplicationLog, поддерживаем только RpcInvokeResult как T
            throw new NotSupportedException($"TestInvokeAsync<T>: неподдерживаемый тип результата '{typeof(T).Name}'. Поддерживается только RpcInvokeResult.");
        }

        public Task<T?> TestInvokeAsync<T>(UInt160 contractScriptHash, string methodName, NeoN3Scope scope,
                                            ContractParameter[] parameters, CancellationToken cancellationToken = default)
        {
            parameters ??= Array.Empty<ContractParameter>();
            // Directly use ContractParameter[] without wrapping/unwrapping
            return TestInvokeWithContractParametersAsync<T>(contractScriptHash, methodName, scope, parameters, cancellationToken);
        }

        private async Task<T?> TestInvokeWithContractParametersAsync<T>(UInt160 contractScriptHash, string methodName, NeoN3Scope scope,
                                            ContractParameter[] parameters, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(methodName)) throw new ArgumentException("MethodName required", nameof(methodName));
            parameters ??= Array.Empty<ContractParameter>();

            var invokeRes = await ContractClient.TestInvokeAsync(contractScriptHash, methodName, parameters).ConfigureAwait(false);

            if (typeof(T) == typeof(RpcInvokeResult))
                return (T?)(object?)invokeRes;

            throw new NotSupportedException($"TestInvokeAsync<T>: неподдерживаемый тип результата '{typeof(T).Name}'. Поддерживается только RpcInvokeResult.");
        }

        private static T? CastFromApplicationLog<T>(RpcApplicationLog? appLog)
        {
            if (appLog is null) return default;

            if (typeof(T) == typeof(RpcApplicationLog))
                return (T?)(object?)appLog;

            if (typeof(T) == typeof(RpcInvokeResult))
            {
                var converted = NeoInvokeResultsConverter.ConvertToRpcInvokeResult_RpcApplicationLog(appLog);
                return (T?)(object?)converted;
            }

            if (typeof(T) == typeof(string))
            {
                // Возвращаем TxId из ApplicationLog
                return (T?)(object?)appLog.TxId.ToString();
            }

            throw new NotSupportedException($"Invoke/TestInvoke generic: неподдерживаемый тип результата '{typeof(T).Name}'. Разрешены: RpcApplicationLog, RpcInvokeResult, string (TxId).");
        }


        private async Task<RpcApplicationLog?> GetInvokedResultsExecutionsListByTxIdAsync(string txId, int maxAttempts = 30, int delayMs = 2000, CancellationToken cancellationToken = default)
        {
            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    RpcApplicationLog rpcLog = await rpcClient.GetApplicationLogAsync(txId).ConfigureAwait(false);
                    if (rpcLog?.Executions?.Count > 0 && rpcLog.Executions[0].Stack != null)
                    {
                        return rpcLog;
                    }
                }
                catch when (attempt < maxAttempts - 1)
                {
                }

                if (attempt < maxAttempts - 1)
                {
                    await Task.Delay(delayMs, cancellationToken).ConfigureAwait(false);
                }
            }

#if DEBUG
            Console.WriteLine($"RpcLog is NULL. time out of get txid data! : {txId}");
#endif

            return null;
        }
    }
}




/*
// --------------------- End Generic API ---------------------

[Obsolete("Используйте InvokeAsync<RpcApplicationLog>")]
public async Task<RpcApplicationLog?> InvokeSC(UInt160 contractScriptHash, string methodName, NeoN3Scope scope, InnFork_RpcStack[] rpcStackArgs, int extraNetworkFee = 0, int extraSystemFee = 0, CancellationToken cancellationToken = default)
    => await InvokeAsync<RpcApplicationLog>(contractScriptHash, methodName, scope, rpcStackArgs, extraNetworkFee, extraSystemFee, cancellationToken).ConfigureAwait(false);

[Obsolete("Используйте TestInvokeAsync<RpcInvokeResult>")]
public async Task<RpcInvokeResult?> TestInvokeSC(UInt160 contractScriptHash, string methodName, NeoN3Scope scope, InnFork_RpcStack[] rpcStackArgs, int extraNetworkFee = 0, int extraSystemFee = 0, CancellationToken cancellationToken = default)
    => await TestInvokeAsync<RpcInvokeResult>(contractScriptHash, methodName, scope, rpcStackArgs, cancellationToken).ConfigureAwait(false);

public async Task<RpcInvokeResult?> NeoContractClient_TestInvoke(UInt160 contractScriptHash, string methodName, RpcStack[] rpcStackArgs, string projectId, CancellationToken cancellationToken = default)
{
    try
    {
        _ = projectId;
        var parameters = rpcStackArgs?.Select(InnForkRpcStackConverter.FromRpcStack).Select(stack => stack.ToContractParameter()).ToArray() ?? Array.Empty<ContractParameter>();
        return await ContractClient.TestInvokeAsync(contractScriptHash, methodName, parameters).ConfigureAwait(false);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Exception in ContractClientTestInvokeAsync: {ex.Message}");
        return null;
    }
}

[Obsolete("Используйте TestInvokeAsync<RpcInvokeResult> с ContractParameter[]")]
public Task<RpcInvokeResult?> TestInvokeSCWithContractParamenets(UInt160 contractHash, string method, ContractParameter[] contractParameters, CancellationToken cancellationToken = default)
    => TestInvokeAsync<RpcInvokeResult>(contractHash, method, NeoN3Scope.Global, contractParameters, cancellationToken);

[Obsolete("Используйте TestInvokeAsync<RpcInvokeResult> с ContractParameter[] и WIF не требуется")]
public async Task<RpcInvokeResult?> TestInvokeSC_WithWIF(UInt160 contractScriptHash, string methodName, ContractParameter[] parameters, string wif, NeoN3Scope scope = NeoN3Scope.CallByEntry, CancellationToken cancellationToken = default)
{
    if (string.IsNullOrWhiteSpace(methodName)) throw new ArgumentException("MethodName is required", nameof(methodName));
    if (parameters is null) throw new ArgumentNullException(nameof(parameters));
    _ = scope;

    return await ContractClient.TestInvokeAsync(contractScriptHash, methodName, parameters).ConfigureAwait(false);
}

[Obsolete("Используйте TestInvokeAsync<RpcInvokeResult>")]
public async Task<RpcInvokeResult?> TestInvokeSC_RpcStack_WithWIF(UInt160 contractScriptHash, string methodName, InnFork_RpcStack[] rpcStacks, string wif, NeoN3Scope scope = NeoN3Scope.CallByEntry, CancellationToken cancellationToken = default)
{
    var parameters = InnForkRpcStackConverter.ToContractParameters(rpcStacks);
    return await TestInvokeSC_WithWIF(contractScriptHash, methodName, parameters, wif, scope, cancellationToken).ConfigureAwait(false);
}

[Obsolete("Используйте InvokeAsync<string> или InvokeAsync<RpcApplicationLog>")]
public async Task<string?> InvokeSC_WithWIF(UInt160 contractScriptHash, string methodName, ContractParameter[] parameters, string wif,
    NeoN3Scope scope = NeoN3Scope.CallByEntry, long extraSystemFee = 0, long extraNetworkFee = 0, CancellationToken cancellationToken = default)
{
    if (string.IsNullOrWhiteSpace(wif)) throw new ArgumentException("WIF is required", nameof(wif));
    if (string.IsNullOrWhiteSpace(methodName)) throw new ArgumentException("MethodName is required", nameof(methodName));
    parameters ??= Array.Empty<ContractParameter>();

    KeyPair keyPair = Neo.Network.RPC.Utility.GetKeyPair(wif);

    using ScriptBuilder sb = new();
    sb.EmitDynamicCall(contractScriptHash, methodName, parameters);
    byte[] script = sb.ToArray();

    cancellationToken.ThrowIfCancellationRequested();

    UInt160 account = Contract.CreateSignatureRedeemScript(keyPair.PublicKey).ToScriptHash();
    var signers = new[]
    {
                new Signer
                {
                    Scopes = ResolveScope(scope),
                    Account = account
                }
            };

    var tmFactory = new TransactionManagerFactory(rpcClient);
    var txManager = await tmFactory.MakeTransactionAsync(script, signers).ConfigureAwait(false);
    var tx = await txManager.AddSignature(keyPair).SignAsync().ConfigureAwait(false);

    cancellationToken.ThrowIfCancellationRequested();

    await rpcClient.SendRawTransactionAsync(tx).ConfigureAwait(false);
    return tx.Hash.ToString();
}

[Obsolete("Используйте InvokeAsync<string>")]
public async Task<string?> InvokeSC_RpcStack_WithWIF(UInt160 contractScriptHash, string methodName, InnFork_RpcStack[] rpcStacks, string wif, NeoN3Scope scope = NeoN3Scope.CallByEntry, long extraSystemFee = 0, long extraNetworkFee = 0, CancellationToken cancellationToken = default)
{
    var parameters = InnForkRpcStackConverter.ToContractParameters(rpcStacks);
    return await InvokeSC_WithWIF(contractScriptHash, methodName, parameters, wif, scope, extraSystemFee, extraNetworkFee, cancellationToken).ConfigureAwait(false);
}

*/