using InnForkInteropAPI.BlockChain.NeoN3.NeoSC_Helpers.MessagesParsing;
using Neo;
using Neo.Extensions;
using Neo.Json;
using Neo.Network.RPC;
using Neo.Network.RPC.Models;
using Neo.SmartContract;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace InnFork.Blockchain.NEO3;

/// <summary>
/// Wrapper around <see cref="RpcClient"/> that encapsulates creation, configuration and helper
/// conversions required for working with InnFork specific RPC stack payloads.
/// </summary>
public class NeoRPCClientService
{
    private readonly NeoRpcClientOptions _options;
    private readonly Lazy<RpcClient> _rpcClientLazy;
    private readonly Lazy<ContractClient> _contractClientLazy;

    public NeoRPCClientService(NeoRpcClientOptions? options = null, HttpMessageHandler? httpMessageHandler = null)
    {
        _options = options ?? NeoRpcClientOptions.CreateFromEnvironment();

        // »нициализаци€ rpcClient использу€ именованный параметр protocolSettings
        _rpcClientLazy = new Lazy<RpcClient>(() => new RpcClient(_options.RpcUri, protocolSettings: _options.ProtocolSettings));

        _contractClientLazy = new Lazy<ContractClient>(() => new ContractClient(RpcClient));
    }

    public static NeoRPCClientService CreateDefault(bool useTestNet = true) => new(NeoRpcClientOptions.CreateDefault(useTestNet));

    public NeoRpcClientOptions Options => _options;
    public RpcClient RpcClient => _rpcClientLazy.Value;
    public ContractClient ContractClient => _contractClientLazy.Value;






#if !IFPLATFORM_EXCEPTIONS_DEFINED
    internal sealed class SmartContractInvocationException : Exception
    {
        public SmartContractInvocationException(UInt160 contractAddress, string methodName, Exception inner)
            : base($"Invocation of '{methodName}' on contract '{contractAddress}' failed: {inner.Message}", inner)
        {
            ContractAddress = contractAddress;
            MethodName = methodName;
        }
        public UInt160 ContractAddress { get; }
        public string MethodName { get; }
    }

    internal sealed class WalletUserRejectedException : Exception
    {
        public WalletUserRejectedException(string message, Exception? inner = null) : base(message, inner) { }
    }
#endif

}




public sealed class NeoRpcClientOptions
{
    private const string TestNetFlag = "test";

    public const string DefaultTestNetUrl = "http://seed1t5.neo.org:20332";
    public const string DefaultMainNetUrl = "https://rpc.t1.n3.nspcc.ru:20331";

    public const string DefaultTestNetProtocolConfig = "./settings/neo/config.TestNet.json";
    public const string DefaultMainNetProtocolConfig = "./settings/neo/config.mainnet.json";

    public static bool DefaultUseTestNet { get; set; } = true;

    public NeoRpcClientOptions(Uri rpcUri,
                               ProtocolSettings protocolSettings,
                               bool useTestNet,
                               long defaultExtraNetworkFee = 1_000_000,
                               long defaultExtraSystemFee = 50_000,
                               string? protocolConfigPath = null)
    {
        RpcUri = rpcUri ?? throw new ArgumentNullException(nameof(rpcUri));
        ProtocolSettings = protocolSettings ?? throw new ArgumentNullException(nameof(protocolSettings));
        UseTestNet = useTestNet;
        DefaultExtraNetworkFee = defaultExtraNetworkFee;
        DefaultExtraSystemFee = defaultExtraSystemFee;
        ProtocolConfigPath = protocolConfigPath;
    }

    public Uri RpcUri { get; }
    public ProtocolSettings ProtocolSettings { get; }
    public bool UseTestNet { get; }
    public long DefaultExtraNetworkFee { get; }
    public long DefaultExtraSystemFee { get; }
    public string? ProtocolConfigPath { get; }

    public static NeoRpcClientOptions CreateDefault(bool useTestNet = true)
    {
        return useTestNet ? CreateTestNetDefaults() : CreateMainNetDefaults();
    }

    public static NeoRpcClientOptions CreateFromEnvironment(bool? useTestNetOverride = null)
    {
        string? rpcUrlFromEnv = Environment.GetEnvironmentVariable("NEO_RPC_ENDPOINT");
        string? protocolConfig = Environment.GetEnvironmentVariable("NEO_PROTOCOL_CONFIG");
        string? network = Environment.GetEnvironmentVariable("NEO_NETWORK");
        string? systemFee = Environment.GetEnvironmentVariable("NEO_EXTRA_SYSTEM_FEE");
        string? networkFee = Environment.GetEnvironmentVariable("NEO_EXTRA_NETWORK_FEE");

        bool useTestNet = useTestNetOverride ?? ResolveNetwork(network);

        var defaults = CreateDefault(useTestNet);
        var rpcUri = !string.IsNullOrWhiteSpace(rpcUrlFromEnv) ? new Uri(rpcUrlFromEnv) : defaults.RpcUri;

        long parsedSystemFee = ParseFee(systemFee, defaults.DefaultExtraSystemFee);
        long parsedNetworkFee = ParseFee(networkFee, defaults.DefaultExtraNetworkFee);

        ProtocolSettings protocolSettings = ResolveProtocolSettings(protocolConfig, defaults.ProtocolSettings);

        return new NeoRpcClientOptions(rpcUri, protocolSettings, useTestNet, parsedNetworkFee, parsedSystemFee, protocolConfig ?? defaults.ProtocolConfigPath);
    }

    private static bool ResolveNetwork(string? network)
    {
        if (string.IsNullOrWhiteSpace(network))
        {
            return DefaultUseTestNet;
        }

        network = network.Trim();
        if (network.Equals("main", StringComparison.OrdinalIgnoreCase) ||
            network.Equals("mainnet", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (network.Equals("TestNet", StringComparison.OrdinalIgnoreCase) ||
            network.Equals(TestNetFlag, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        // fall back to boolean parsing
        if (bool.TryParse(network, out bool boolValue))
        {
            return boolValue;
        }

        return DefaultUseTestNet;
    }

    private static long ParseFee(string? value, long defaultValue)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return defaultValue;
        }

        if (long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out long parsed))
        {
            return parsed;
        }

        return defaultValue;
    }

    private static NeoRpcClientOptions CreateTestNetDefaults()
    {
        ProtocolSettings settings = ResolveProtocolSettings(DefaultTestNetProtocolConfig, ProtocolSettings.Default);
        return new NeoRpcClientOptions(new Uri(DefaultTestNetUrl), settings, useTestNet: true, protocolConfigPath: DefaultTestNetProtocolConfig);
    }

    private static NeoRpcClientOptions CreateMainNetDefaults()
    {
        ProtocolSettings settings = ResolveProtocolSettings(DefaultMainNetProtocolConfig, ProtocolSettings.Default);
        return new NeoRpcClientOptions(new Uri(DefaultMainNetUrl), settings, useTestNet: false, protocolConfigPath: DefaultMainNetProtocolConfig);
    }

    private static ProtocolSettings ResolveProtocolSettings(string? path, ProtocolSettings fallback)
    {
        if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
        {
            try
            {
                return ProtocolSettings.Load(path);
            }
            catch
            {
                // fall back to provided default
            }
        }

        return fallback ?? ProtocolSettings.Default;
    }
}


















