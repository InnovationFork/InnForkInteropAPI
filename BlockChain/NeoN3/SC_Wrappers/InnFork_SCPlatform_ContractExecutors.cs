using InnFork.Blockchain.NEO3;
using InnForkInteropAPI.BlockChain.NeoN3.NeoSC_Helpers.MessagesParsing;
using Neo;
using Neo.Extensions;
using Neo.Network.RPC.Models;
using Neo.SmartContract;
using Neo.VM.Types;
using System.Collections;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using static InnFork.Blockchain.NEO3.NeoRPCClientService;

namespace InnForkInteropAPI.BlockChain.NeoN3.SC_Wrappers;

public partial class IFPlatform
{
    private static readonly AsyncLocal<bool> s_serverSideInvoke = new();
    private static readonly AsyncLocal<string?> s_scopedWif = new();

    public static IDisposable BeginServerSideInvoke(string? wif = null) => new ServerSideInvokeScope(wif);

    private sealed class ServerSideInvokeScope : IDisposable
    {
        private readonly bool _prevFlag;
        private readonly string? _prevWif;
        private bool _disposed;

        public ServerSideInvokeScope(string? wif)
        {
            _prevFlag = s_serverSideInvoke.Value;
            _prevWif = s_scopedWif.Value;
            s_serverSideInvoke.Value = true;
            if (!string.IsNullOrWhiteSpace(wif))
                s_scopedWif.Value = wif;
        }

        public void Dispose()
        {
            if (_disposed) return;
            s_serverSideInvoke.Value = _prevFlag;
            s_scopedWif.Value = _prevWif;
            _disposed = true;
        }
    }

    internal static string ConvertToFirstCharLower(string methodName)
    {
        if (string.IsNullOrEmpty(methodName))
            throw new ArgumentNullException(nameof(methodName));
        Span<char> chars = stackalloc char[methodName.Length];
        methodName.AsSpan().CopyTo(chars);
        chars[0] = char.ToLower(chars[0]);
        return new string(chars);
    }

    public static RpcInvokeResult? ExecuteContract(UInt160 address, string methodName, bool useTestNet,
                                                   bool testInvoke, string? defaultWif, ContractParameter[] parameters)
    {
        try
        {
            methodName = ConvertToFirstCharLower(methodName);
            bool effectiveServerSide = s_serverSideInvoke.Value;
            string? wifToUse = s_scopedWif.Value ?? defaultWif;

            if (!effectiveServerSide)
            {
                if (testInvoke && ExternalTestInvokeAsync is not null)
                {
                    RpcInvokeResult? extTestResult = ExternalTestInvokeAsync(address, methodName, parameters)
                                                     .ConfigureAwait(false)
                                                     .GetAwaiter()
                                                     .GetResult();
                    return extTestResult;
                }

                if (!testInvoke && UseInnForkStacksForInvoke && ExternalInvokeAsync_InnFork_RpcStack is not null)
                {
                    try
                    {
                        InnFork_RpcStack[] innForkStacks = InnForkRpcStackConverter.FromContractParameters(parameters);
                        RpcApplicationLog? extLog = ExternalInvokeAsync_InnFork_RpcStack(address, methodName, innForkStacks)
                                                    .ConfigureAwait(false)
                                                    .GetAwaiter()
                                                    .GetResult();
                        return extLog is null ? null : NeoInvokeResultsConverter.ConvertToRpcInvokeResult_RpcApplicationLog(extLog);
                    }
                    catch (Exception ex)
                    {
                        var name = ex.GetType().Name;
                        var inner = ex.InnerException?.GetType().Name;
                        if (string.Equals(name, nameof(WalletUserRejectedException), StringComparison.Ordinal) ||
                            string.Equals(inner, nameof(WalletUserRejectedException), StringComparison.Ordinal))
                            return null;

                        if (string.Equals(name, "JsRuntimeUnavailableException", StringComparison.Ordinal) ||
                            string.Equals(inner, "JsRuntimeUnavailableException", StringComparison.Ordinal) ||
                            string.Equals(name, "WalletNotConnectedException", StringComparison.Ordinal) ||
                            string.Equals(inner, "WalletNotConnectedException", StringComparison.Ordinal))
                        {
                            if (ExternalTestInvokeAsync is not null)
                            {
                                return ExternalTestInvokeAsync(address, methodName, parameters)
                                       .ConfigureAwait(false)
                                       .GetAwaiter()
                                       .GetResult();
                            }
                            NeoSCInterop interopFallback = new(useTestNet);
                            return interopFallback.TestInvokeAsync<RpcInvokeResult>(address, methodName, NeoN3Scope.Global, parameters)
                                                  .ConfigureAwait(false)
                                                  .GetAwaiter()
                                                  .GetResult();
                        }
                        throw;
                    }
                }

                if (testInvoke && ExternalInvokeAsync_ContractParameters is not null)
                {
                    try
                    {
                        RpcApplicationLog? extLog = ExternalInvokeAsync_ContractParameters(address, methodName, parameters)
                                                    .ConfigureAwait(false)
                                                    .GetAwaiter()
                                                    .GetResult();
                        return extLog is null
                            ? null
                            : NeoInvokeResultsConverter.ConvertToRpcInvokeResult_RpcApplicationLog(extLog);
                    }
                    catch (Exception ex)
                    {
                        var name = ex.GetType().Name;
                        var inner = ex.InnerException?.GetType().Name;

                        if (string.Equals(name, nameof(WalletUserRejectedException), StringComparison.Ordinal) ||
                            string.Equals(inner, nameof(WalletUserRejectedException), StringComparison.Ordinal))
                            return null;

                        if (string.Equals(name, "JsRuntimeUnavailableException", StringComparison.Ordinal) ||
                            string.Equals(inner, "JsRuntimeUnavailableException", StringComparison.Ordinal) ||
                            string.Equals(name, "WalletNotConnectedException", StringComparison.Ordinal) ||
                            string.Equals(inner, "WalletNotConnectedException", StringComparison.Ordinal))
                        {
                            if (ExternalTestInvokeAsync is not null)
                            {
                                return ExternalTestInvokeAsync(address, methodName, parameters)
                                       .ConfigureAwait(false)
                                       .GetAwaiter()
                                       .GetResult();
                            }
                            NeoSCInterop interopFallback = new(useTestNet);
                            return interopFallback.TestInvokeAsync<RpcInvokeResult>(address, methodName, NeoN3Scope.Global, parameters)
                                                  .ConfigureAwait(false)
                                                  .GetAwaiter()
                                                  .GetResult();
                        }
                        throw;
                    }
                }

                return null;
            }
            else
            {
                NeoSCInterop interop2 = new(useTestNet);
                if (!string.IsNullOrWhiteSpace(wifToUse)) interop2.DefaultUserWIF = wifToUse;
                if (!testInvoke)
                {
                    var appLog = interop2.InvokeAsync<RpcApplicationLog>(address, methodName, NeoN3Scope.CallByEntry,
                        parameters, 0, 0, default).ConfigureAwait(false).GetAwaiter().GetResult();
                    return appLog is null ? null : NeoInvokeResultsConverter.ConvertToRpcInvokeResult_RpcApplicationLog(appLog);
                }
                return interop2.TestInvokeAsync<RpcInvokeResult>(address, methodName, NeoN3Scope.Global, parameters)
                               .ConfigureAwait(false)
                               .GetAwaiter()
                               .GetResult();
            }
        }
        catch (Exception ex)
        {
            throw new SmartContractInvocationException(address, methodName, ex);
        }
    }

    public static async Task<RpcInvokeResult?> ExecuteContractAsync(UInt160 address,
                                                                     string methodName,
                                                                     bool useTestNet,
                                                                     bool testInvoke,
                                                                     string? defaultWif,
                                                                     ContractParameter[] parameters)
    {
        try
        {
            methodName = ConvertToFirstCharLower(methodName);
            bool effectiveServerSide = s_serverSideInvoke.Value;
            string? wifToUse = s_scopedWif.Value ?? defaultWif;

            if (!effectiveServerSide)
            {
                if (testInvoke && ExternalTestInvokeAsync is not null)
                    return await ExternalTestInvokeAsync(address, methodName, parameters).ConfigureAwait(false);

                if (!testInvoke && UseInnForkStacksForInvoke && ExternalInvokeAsync_InnFork_RpcStack is not null)
                {
                    try
                    {
                        InnFork_RpcStack[] innForkStacks = InnForkRpcStackConverter.FromContractParameters(parameters);
                        RpcApplicationLog? extLog = await ExternalInvokeAsync_InnFork_RpcStack(address, methodName, innForkStacks).ConfigureAwait(false);
                        return extLog is null ? null : NeoInvokeResultsConverter.ConvertToRpcInvokeResult_RpcApplicationLog(extLog);
                    }
                    catch (Exception ex)
                    {
                        var name = ex.GetType().Name;
                        var inner = ex.InnerException?.GetType().Name;
                        if (string.Equals(name, nameof(WalletUserRejectedException), StringComparison.Ordinal) ||
                            string.Equals(inner, nameof(WalletUserRejectedException), StringComparison.Ordinal))
                            return null;

                        if (string.Equals(name, "JsRuntimeUnavailableException", StringComparison.Ordinal) ||
                            string.Equals(inner, "JsRuntimeUnavailableException", StringComparison.Ordinal) ||
                            string.Equals(name, "WalletNotConnectedException", StringComparison.Ordinal) ||
                            string.Equals(inner, "WalletNotConnectedException", StringComparison.Ordinal))
                        {
                            if (ExternalTestInvokeAsync is not null)
                                return await ExternalTestInvokeAsync(address, methodName, parameters).ConfigureAwait(false);

                            NeoSCInterop interopFallback = new(useTestNet);
                            return await interopFallback.TestInvokeAsync<RpcInvokeResult>(address, methodName, NeoN3Scope.Global, parameters).ConfigureAwait(false);
                        }
                        throw;
                    }
                }

                if (!testInvoke && ExternalInvokeAsync_ContractParameters is not null)
                {
                    try
                    {
                        RpcApplicationLog? extLog = await ExternalInvokeAsync_ContractParameters(address, methodName, parameters).ConfigureAwait(false);
                        return extLog is null ? null : NeoInvokeResultsConverter.ConvertToRpcInvokeResult_RpcApplicationLog(extLog);
                    }
                    catch (Exception ex)
                    {
                        var name = ex.GetType().Name;
                        var inner = ex.InnerException?.GetType().Name;
                        if (string.Equals(name, nameof(WalletUserRejectedException), StringComparison.Ordinal) ||
                            string.Equals(inner, nameof(WalletUserRejectedException), StringComparison.Ordinal))
                            return null;

                        if (string.Equals(name, "JsRuntimeUnavailableException", StringComparison.Ordinal) ||
                            string.Equals(inner, "JsRuntimeUnavailableException", StringComparison.Ordinal) ||
                            string.Equals(name, "WalletNotConnectedException", StringComparison.Ordinal) ||
                            string.Equals(inner, "WalletNotConnectedException", StringComparison.Ordinal))
                        {
                            if (ExternalTestInvokeAsync is not null)
                                return await ExternalTestInvokeAsync(address, methodName, parameters).ConfigureAwait(false);

                            NeoSCInterop interopFallback = new(useTestNet);
                            return await interopFallback.TestInvokeAsync<RpcInvokeResult>(address, methodName, NeoN3Scope.Global, parameters).ConfigureAwait(false);
                        }
                        throw;
                    }
                }
            }

            NeoSCInterop interop = new(useTestNet);
            if (!string.IsNullOrWhiteSpace(wifToUse)) interop.DefaultUserWIF = wifToUse;
            if (!testInvoke)
            {
                var appLog = await interop.InvokeAsync<RpcApplicationLog>(address, methodName, NeoN3Scope.CallByEntry, parameters, 0, 0, default).ConfigureAwait(false);
                return appLog is null ? null : NeoInvokeResultsConverter.ConvertToRpcInvokeResult_RpcApplicationLog(appLog);
            }
            return await interop.TestInvokeAsync<RpcInvokeResult>(address, methodName, NeoN3Scope.Global, parameters).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            throw new SmartContractInvocationException(address, methodName, ex);
        }
    }

    public static Func<UInt160, string, ContractParameter[], Task<RpcApplicationLog?>>? ExternalInvokeAsync_ContractParameters { get; set; }
    public static Func<UInt160, string, InnFork_RpcStack[], Task<RpcApplicationLog?>>? ExternalInvokeAsync_InnFork_RpcStack { get; set; }
    public static Func<UInt160, string, ContractParameter[], Task<RpcInvokeResult?>>? ExternalTestInvokeAsync { get; set; }
    public static bool UseInnForkStacksForInvoke { get; set; } = true;

    private static async Task ExecuteContractWithoutResultAsync(UInt160 address,
                                                                string methodName,
                                                                bool useTestNet,
                                                                bool testInvoke,
                                                                string? defaultWif,
                                                                params ContractParameter[] parameters)
    {
        _ = await ExecuteContractAsync(address, methodName, useTestNet, testInvoke, defaultWif, parameters).ConfigureAwait(false);
    }

    private static void ExecuteContractWithoutResult(UInt160 address,
                                                     string methodName,
                                                     bool useTestNet,
                                                     bool testInvoke,
                                                     string? defaultWif,
                                                     params ContractParameter[] parameters)
    {
        _ = ExecuteContract(address, methodName, useTestNet, testInvoke, defaultWif, parameters);
    }

    private static async Task<T?> ExecuteContractWithResultAsync<T>(UInt160 address,
                                                                    string methodName,
                                                                    bool useTestNet,
                                                                    bool testInvoke,
                                                                    string? defaultWif,
                                                                    params ContractParameter[] parameters)
    {
        RpcInvokeResult? result = await ExecuteContractAsync(address, methodName, useTestNet, testInvoke, defaultWif, parameters).ConfigureAwait(false);
        return ExtractResult<T>(result);
    }

    private static T? ExecuteContractWithResult<T>(UInt160 address,
                                                   string methodName,
                                                   bool useTestNet,
                                                   bool testInvoke,
                                                   string? defaultWif,
                                                   params ContractParameter[] parameters)
    {
        RpcInvokeResult? result = ExecuteContract(address, methodName, useTestNet, testInvoke, defaultWif, parameters);
        return ExtractResult<T>(result);
    }

    // REFACTORED: извлечение через InnForkRpcStackConverter
    private static T? ExtractResult<T>(RpcInvokeResult? invokeResult)
    {
        if (invokeResult?.Stack is null || invokeResult.Stack.Length == 0) return default;

        StackItem first = invokeResult.Stack[0];
        // Конвертация StackItem -> ContractParameter

        ContractParameter? parameter = NeoStackItemConverter.ConvertStackItemToContractParameter(first);

        if (parameter is null) return default;

        // Получаем InnFork представление (использование InnForkRpcStackConverter)
        InnFork_RpcStack innFork = InnForkRpcStackConverter.ToInnForkRpcStack(parameter);

        // Специализированные преобразования для UInt160 / UInt256
        Type target = typeof(T);
        if (target == typeof(UInt160))
        {
            if (parameter.Type == ContractParameterType.Hash160 && parameter.Value is UInt160 h160Direct)
                return (T)(object)h160Direct;

            if (parameter.Type == ContractParameterType.ByteArray && parameter.Value is byte[] b160 && b160.Length == 20)
                return (T)(object)new UInt160(b160);

            if (parameter.Type == ContractParameterType.String && parameter.Value is string s160 && UInt160.TryParse(s160, out var parsed160))
                return (T)(object)parsed160;

            if (innFork.Type == nameof(NeoRpcStackFabric.RpcEnumTypes.Hash160) &&
                innFork.Value is string hex160 &&
                UInt160.TryParse(hex160, out var parsedByInnFork160))
                return (T)(object)parsedByInnFork160;
        }
        else if (target == typeof(UInt256))
        {
            if (parameter.Type == ContractParameterType.Hash256 && parameter.Value is UInt256 h256Direct)
                return (T)(object)h256Direct;

            if (parameter.Type == ContractParameterType.ByteArray && parameter.Value is byte[] b256 && b256.Length == 32)
                return (T)(object)new UInt256(b256);

            if (parameter.Type == ContractParameterType.String && parameter.Value is string s256 && UInt256.TryParse(s256, out var parsed256))
                return (T)(object)parsed256;

            if (innFork.Type == nameof(NeoRpcStackFabric.RpcEnumTypes.Hash256) &&
                innFork.Value is string hex256 &&
                UInt256.TryParse(hex256, out var parsedByInnFork256))
                return (T)(object)parsedByInnFork256;
        }

        // Универсальное извлечение сырых CLR значений из ContractParameter
        object? raw = parameter.Value;

        if (raw is null)
            return default;

        else return (T)Convert.ChangeType(raw, typeof(T)); // Универсальное приведение типов


    }




    // NEW BuildParameters using InnForkRpcStackConverter
    private static ContractParameter[] BuildParameters(params object?[] args)
    {
        if (args is null || args.Length == 0) return System.Array.Empty<ContractParameter>();

        List<ContractParameter> parameters = new(args.Length);

        foreach (object? arg in args)
        {
            if (arg is null)
                throw new ArgumentNullException(nameof(arg), "Параметр не должен быть null.");

            InnFork_RpcStack innFork = InnForkRpcStackConverter.FromClrObject(arg);  // Использовать FromClrObject
            ContractParameter param = InnForkRpcStackConverter.ToContractParameter(innFork);
            parameters.Add(param);
        }


        return parameters.ToArray();
    }



}