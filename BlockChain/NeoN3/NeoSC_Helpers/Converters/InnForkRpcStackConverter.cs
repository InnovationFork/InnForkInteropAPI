using InnFork.Blockchain.NEO3;
using Neo;
using Neo.Extensions;
using Neo.Json;
using Neo.Network.RPC.Models;
using Neo.SmartContract;
using Neo.VM;
using Neo.VM.Types;
using System.Collections;
using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Linq; // Added for LINQ extension methods

namespace InnForkInteropAPI.BlockChain.NeoN3.NeoSC_Helpers.MessagesParsing;












/// <summary>
/// Provides bidirectional conversions between InnFork specific RPC stack representations, native
/// NEO RPC models and <see cref="ContractParameter"/> values.
/// </summary>
public static class InnForkRpcStackConverter
{
    private static readonly string[] TrueLiterals = new[] { "true", "1", "yes", "y", "on" }; // support common truthy values
    private static readonly string[] FalseLiterals = new[] { "false", "0", "no", "n", "off" }; // support common falsy values

    public static bool TryConvertToClrValue(NeoRpcStackFabric.RpcEnumTypes type, string? rawValue, out object? value, out string? error)
    {
        try
        {
            value = ConvertToClrValueCore(type, rawValue);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = null;
            error = ex.Message;
            return false;
        }
    }

    public static ContractParameter ToContractParameter(InnFork_RpcStack stack)
    {
        if (stack is null)
        {
            throw new ArgumentNullException(nameof(stack));
        }

        var type = ParseRpcEnum(stack.Type);
        return ToContractParameter(type, stack.Value);
    }

    public static ContractParameter ToContractParameter(NeoRpcStackFabric.RpcEnumTypes type, object? value)
    {
        return type switch
        {
            NeoRpcStackFabric.RpcEnumTypes.Any => new ContractParameter(ContractParameterType.Any) { Value = null },
            NeoRpcStackFabric.RpcEnumTypes.Boolean => new ContractParameter(ContractParameterType.Boolean) { Value = ConvertToBoolean(value) },
            NeoRpcStackFabric.RpcEnumTypes.Integer => new ContractParameter(ContractParameterType.Integer) { Value = ConvertToBigInteger(value) },
            NeoRpcStackFabric.RpcEnumTypes.ByteArray => new ContractParameter(ContractParameterType.ByteArray) { Value = ConvertToByteArray(value) },
            NeoRpcStackFabric.RpcEnumTypes.String => new ContractParameter(ContractParameterType.String) { Value = value?.ToString() ?? string.Empty },
            NeoRpcStackFabric.RpcEnumTypes.Hash160 => new ContractParameter(ContractParameterType.Hash160) { Value = UInt160.Parse(value?.ToString() ?? throw new ArgumentNullException(nameof(value))) },
            NeoRpcStackFabric.RpcEnumTypes.Hash256 => new ContractParameter(ContractParameterType.Hash256) { Value = UInt256.Parse(value?.ToString() ?? throw new ArgumentNullException(nameof(value))) },

            NeoRpcStackFabric.RpcEnumTypes.PublicKey => new ContractParameter(ContractParameterType.PublicKey)
            {
                Value = Neo.Cryptography.ECC.ECPoint.Parse(value?.ToString() ??
            throw new ArgumentNullException(nameof(value)), Neo.Cryptography.ECC.ECCurve.Secp256r1)
            },

            NeoRpcStackFabric.RpcEnumTypes.Array => CreateArrayParameter(value),
            NeoRpcStackFabric.RpcEnumTypes.Void => new ContractParameter(ContractParameterType.Void) { Value = null },
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unsupported RPC stack type")
        };
    }

    public static InnFork_RpcStack ToInnForkRpcStack(ContractParameter parameter)
    {
        if (parameter is null)
        {
            throw new ArgumentNullException(nameof(parameter));
        }

        var (type, value) = ConvertContractParameter(parameter, new HashSet<ContractParameter>());
        return new InnFork_RpcStack { Type = type, Value = value };
    }

    public static RpcStack ToRpcStack(NeoRpcStackFabric.RpcEnumTypes type, object? value)
    {
        return new RpcStack
        {
            Type = type.ToString(),
            Value = ToJTokenValue(value)
        };
    }

    // Added helpers to convert JToken/JArray representations into InnFork_RpcStack sequences
    public static RpcStack[] ToRpcStacks(JToken? token)
    {
        if (token is null) return System.Array.Empty<RpcStack>();
        if (token is JArray jArray)
        {
            var stacks = jArray
                .OfType<JObject>()
                .Select(obj => new InnFork_RpcStack
                {
                    Type = obj["type"]?.AsString() ?? NeoRpcStackFabric.RpcEnumTypes.Any.ToString(),
                    Value = NormalizeRpcValue(obj["value"]) // reuse existing normalization
                });
            return ToRpcStacks(stacks);
        }
        // Single object treated as one stack item if has type
        if (token is JObject jobj)
        {
            var single = new InnFork_RpcStack
            {
                Type = jobj["type"]?.AsString() ?? NeoRpcStackFabric.RpcEnumTypes.Any.ToString(),
                Value = NormalizeRpcValue(jobj["value"])
            };
            return ToRpcStacks(new[] { single });
        }
        return System.Array.Empty<RpcStack>();
    }

    // Existing overload retained
    public static RpcStack[] ToRpcStacks(IEnumerable<InnFork_RpcStack>? stacks)
    {
        if (stacks is null)
        {
            return System.Array.Empty<RpcStack>();
        }

        return stacks.Select(stack => new RpcStack
        {
            Type = ParseRpcEnum(stack.Type).ToString(),
            Value = ToJTokenValue(stack.Value)
        }).ToArray();
    }

    public static ContractParameter[] ToContractParameters(IEnumerable<InnFork_RpcStack>? stacks)
    {
        if (stacks is null)
        {
            return System.Array.Empty<ContractParameter>();
        }

        return stacks.Select(ToContractParameter).ToArray();
    }

    public static InnFork_RpcStack[] FromContractParameters(IEnumerable<ContractParameter>? parameters)
    {
        if (parameters is null)
        {
            return System.Array.Empty<InnFork_RpcStack>();
        }

        return parameters.Select(ToInnForkRpcStack).ToArray();
    }

    public static InnFork_RpcStack[] FromRpcStacks(IEnumerable<RpcStack>? stacks)
    {
        if (stacks is null)
        {
            return System.Array.Empty<InnFork_RpcStack>();
        }

        return stacks.Select(FromRpcStack).ToArray();
    }

    public static InnFork_RpcStack FromRpcStack(RpcStack stack)
    {
        if (stack is null)
        {
            throw new ArgumentNullException(nameof(stack));
        }

        return new InnFork_RpcStack
        {
            Type = stack.Type,
            Value = NormalizeRpcValue(stack.Value)
        };
    }

    public static NeoRpcStackFabric.RpcEnumTypes ParseRpcEnum(string? type)
    {
        if (string.IsNullOrWhiteSpace(type))
        {
            return NeoRpcStackFabric.RpcEnumTypes.Any;
        }

        if (Enum.TryParse<NeoRpcStackFabric.RpcEnumTypes>(type, true, out var result))
        {
            return result;
        }

        throw new ArgumentException($"Unknown RPC stack type '{type}'", nameof(type));
    }

    public static object? ConvertToClrValueCore(NeoRpcStackFabric.RpcEnumTypes type, string? rawValue)
    {
        return type switch
        {
            NeoRpcStackFabric.RpcEnumTypes.Any => null,
            NeoRpcStackFabric.RpcEnumTypes.Boolean => ConvertToBoolean(rawValue),
            NeoRpcStackFabric.RpcEnumTypes.Integer => ConvertToBigInteger(rawValue),
            NeoRpcStackFabric.RpcEnumTypes.ByteArray => ConvertToByteArray(rawValue),
            NeoRpcStackFabric.RpcEnumTypes.String => rawValue ?? string.Empty,
            NeoRpcStackFabric.RpcEnumTypes.Hash160 => rawValue is null ? throw new ArgumentNullException(nameof(rawValue)) : UInt160.Parse(rawValue),
            NeoRpcStackFabric.RpcEnumTypes.Hash256 => rawValue is null ? throw new ArgumentNullException(nameof(rawValue)) : UInt256.Parse(rawValue),
            NeoRpcStackFabric.RpcEnumTypes.PublicKey => rawValue is null ? throw new ArgumentNullException(nameof(rawValue)) : Neo.Cryptography.ECC.ECPoint.Parse(rawValue, Neo.Cryptography.ECC.ECCurve.Secp256r1),
            NeoRpcStackFabric.RpcEnumTypes.Array => ConvertToArray(rawValue),
            NeoRpcStackFabric.RpcEnumTypes.Void => null,
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unsupported RPC stack type")
        };
    }

    public static object? NormalizeRpcValue(object? value)
    {
        return value switch
        {
            null => null,
            JToken token => token is JArray arr ? arr.OfType<JObject>().Select(o => new InnFork_RpcStack { Type = o["type"]?.AsString() ?? NeoRpcStackFabric.RpcEnumTypes.Any.ToString(), Value = NormalizeRpcValue(o["value"]) }).ToArray() : (object?)ConvertJToken(token),
            JsonElement element => ConvertJsonElement(element),
            RpcStack stack => NormalizeRpcValue(stack.Value),
            InnFork_RpcStack stack => NormalizeRpcValue(stack.Value),
            IEnumerable<InnFork_RpcStack> innForkStacks => innForkStacks.Select(s => s.ToJson()).ToArray(),
            IEnumerable enumerable when value is not string => enumerable.Cast<object?>().Select(NormalizeRpcValue).ToArray(),
            _ => value
        };
    }

    public static ContractParameter CreateArrayParameter(object? value)
    {
        if (value is null)
        {
            return new ContractParameter(ContractParameterType.Array) { Value = new List<ContractParameter>() };
        }

        if (value is IEnumerable enumerable)
        {
            var list = new List<ContractParameter>();
            foreach (var item in enumerable)
            {
                if (item is ContractParameter cp)
                {
                    list.Add(cp);
                }
                else if (item is InnFork_RpcStack innFork)
                {
                    list.Add(ToContractParameter(innFork));
                }
                else
                {
                    // fallback treat as string value
                    list.Add(new ContractParameter(ContractParameterType.String) { Value = item?.ToString() ?? string.Empty });
                }
            }

            return new ContractParameter(ContractParameterType.Array) { Value = list };
        }

        if (value is string json)
        {
            var parsed = ConvertToArray(json);
            return CreateArrayParameter(parsed);
        }

        throw new ArgumentException("Unsupported array value type", nameof(value));
    }

    public static IEnumerable<InnFork_RpcStack> ConvertToArray(string? rawValue)
    {
        if (string.IsNullOrWhiteSpace(rawValue))
        {
            return System.Array.Empty<InnFork_RpcStack>();
        }

        using JsonDocument doc = JsonDocument.Parse(rawValue);
        if (doc.RootElement.ValueKind != JsonValueKind.Array)
        {
            throw new ArgumentException("Array values must be JSON arrays", nameof(rawValue));
        }

        var result = new List<InnFork_RpcStack>();
        foreach (var element in doc.RootElement.EnumerateArray())
        {
            if (element.ValueKind == JsonValueKind.Object && element.TryGetProperty("type", out var typeProperty))
            {
                var type = typeProperty.GetString();
                object? value = null;
                if (element.TryGetProperty("value", out var valueProperty))
                {
                    value = ConvertJsonElement(valueProperty);
                }

                result.Add(new InnFork_RpcStack { Type = type ?? nameof(NeoRpcStackFabric.RpcEnumTypes.Any), Value = value });
            }
            else
            {
                result.Add(new InnFork_RpcStack { Type = nameof(NeoRpcStackFabric.RpcEnumTypes.String), Value = ConvertJsonElement(element) });
            }
        }

        return result;
    }

    public static object? ConvertJsonElement(JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.Null => null,
            JsonValueKind.String => element.GetString(),
            JsonValueKind.Number => element.TryGetInt64(out var longValue) ? longValue : element.GetDouble(),
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.Object => element.ToString(),
            JsonValueKind.Array => element.ToString(),
            _ => element.ToString()
        };
    }

    public static object? ConvertJToken(JToken token)
    {
        // Normalize NeoN3.Json.JToken into simple CLR representations
        return token switch
        {
            JObject obj => obj,
            JArray array => array,
            _ => token.ToString()
        };
    }

    public static JToken ToJTokenValue(object? value)
    {
        switch (value)
        {
            case null:
                return JToken.Null;
            case JToken token:
                return token;
            case bool b:
                return new JBoolean(b);
            case string s:
                return new JString(s);
            case sbyte or byte or short or ushort or int or uint or long or ulong:
                return new JNumber(Convert.ToDouble(value, CultureInfo.InvariantCulture));
            case float or double or decimal:
                return new JNumber(Convert.ToDouble(value, CultureInfo.InvariantCulture));
            case BigInteger bi:
                // Represent BigInteger as string to avoid precision loss
                return new JString(bi.ToString(CultureInfo.InvariantCulture));
            case IEnumerable<InnFork_RpcStack> innForkStacks:
                {
                    var jarr = new JArray();
                    foreach (var s in innForkStacks)
                        jarr.Add(s.ToJson());
                    return jarr;
                }
            case IEnumerable enumerable when value is not string:
                {
                    var jarr = new JArray();
                    foreach (var item in enumerable)
                        jarr.Add(ToJTokenValue(item));
                    return jarr;
                }
            case ContractParameter cp:
                return NeoRpcStackFabric.ContractParameterToJson(cp);
            case InnFork_RpcStack stack:
                return stack.ToJson();
            default:
                return new JString(value?.ToString() ?? string.Empty);
        }
    }

    public static bool ConvertToBoolean(object? value)
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value), "Boolean value cannot be null");
        }

        if (value is bool b)
        {
            return b;
        }

        if (value is string s)
        {
            var trimmed = s.Trim();
            if (bool.TryParse(trimmed, out bool boolValue))
            {
                return boolValue;
            }

            if (System.Array.Exists(TrueLiterals, literal => literal.Equals(trimmed, StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }

            if (System.Array.Exists(FalseLiterals, literal => literal.Equals(trimmed, StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }

            if (long.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out long numeric))
            {
                if (numeric is 0 or 1)
                {
                    return numeric == 1;
                }
            }

            throw new FormatException($"Cannot convert '{value}' to boolean");
        }

        if (value is sbyte or byte or short or int or long)
        {
            return Convert.ToInt64(value, CultureInfo.InvariantCulture) != 0;
        }

        if (value is BigInteger bigInteger)
        {
            return !bigInteger.IsZero;
        }

        throw new FormatException($"Cannot convert value of type {value.GetType()} to boolean");
    }

    public static BigInteger ConvertToBigInteger(object? value)
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        if (value is BigInteger bi)
        {
            return bi;
        }

        if (value is string s)
        {
            return BigInteger.Parse(s.Trim(), CultureInfo.InvariantCulture);
        }

        if (value is sbyte or byte or short or int or long or ulong)
        {
            return new BigInteger(Convert.ToInt64(value, CultureInfo.InvariantCulture));
        }

        if (value is uint or ushort)
        {
            return new BigInteger(Convert.ToInt64(value, CultureInfo.InvariantCulture));
        }

        throw new FormatException($"Cannot convert value of type {value.GetType()} to BigInteger");
    }

    public static byte[] ConvertToByteArray(object? value)
    {
        if (value is null)
        {
            return System.Array.Empty<byte>();
        }

        if (value is byte[] bytes)
        {
            return bytes;
        }

        if (value is string s)
        {
            var trimmed = s.Trim();
            if (trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            {
                trimmed = trimmed[2..];
            }

            if (trimmed.Length % 2 == 0 && trimmed.All(IsHexDigit))
            {
                var buffer = new byte[trimmed.Length / 2];
                for (int i = 0; i < buffer.Length; i++)
                {
                    buffer[i] = Convert.ToByte(trimmed.Substring(i * 2, 2), 16);
                }

                return buffer;
            }

            try
            {
                return Convert.FromBase64String(trimmed);
            }
            catch (FormatException)
            {
                throw new FormatException("ByteArray values must be valid hex or Base64 encoded strings");
            }
        }

        throw new FormatException($"Cannot convert value of type {value.GetType()} to byte array");
    }

    public static bool IsHexDigit(char c) => c is >= '0' and <= '9' or >= 'a' and <= 'f' or >= 'A' and <= 'F';

    public static (string Type, object? Value) ConvertContractParameter(ContractParameter parameter, HashSet<ContractParameter> context)
    {
        if (context.Contains(parameter))
        {
            return (parameter.Type.ToString(), null);
        }

        context.Add(parameter);

        switch (parameter.Value)
        {
            case null:
                return (parameter.Type.ToString(), null);

            case byte[] data:
                return (parameter.Type.ToString(), data.ToHexString());

            case UInt160 u160: // ensure hash160 serialized as hex string
                return (parameter.Type.ToString(), u160.ToString());

            case UInt256 u256: // ensure hash256 serialized as hex string
                return (parameter.Type.ToString(), u256.ToString());

            case Neo.Cryptography.ECC.ECPoint ec: // public key as string
                return (parameter.Type.ToString(), ec.ToString());

            case IList<ContractParameter> list:
                var array = new List<InnFork_RpcStack>();
                foreach (var item in list)
                {
                    array.Add(ToInnForkRpcStack(item));
                }
                return (parameter.Type.ToString(), array);

            case IList<KeyValuePair<ContractParameter, ContractParameter>> map:
                var jArray = new JArray();
                foreach (var pair in map)
                {
                    var key = ToInnForkRpcStack(pair.Key);
                    var value = ToInnForkRpcStack(pair.Value);
                    JObject obj = new();
                    obj["key"] = key.ToJson();
                    obj["value"] = value.ToJson();
                    jArray.Add(obj);
                }
                return (parameter.Type.ToString(), jArray);

            default:
                return (parameter.Type.ToString(), parameter.Value);
        }
    }

    public static InnFork_RpcStack FromClrObject(object? arg)
    {
        if (arg is null)
        {
            return new InnFork_RpcStack
            {
                Type = NeoRpcStackFabric.RpcEnumTypes.Void.ToString(),
                Value = null
            };
        }
        if (arg is ContractParameter cp)
        {
            return ToInnForkRpcStack(cp);
        }
        if (arg is bool)
        {
            return new InnFork_RpcStack
            {
                Type = NeoRpcStackFabric.RpcEnumTypes.Boolean.ToString(),
                Value = arg
            };
        }
        if (arg is BigInteger)
        {
            return new InnFork_RpcStack
            {
                Type = NeoRpcStackFabric.RpcEnumTypes.Integer.ToString(),
                Value = arg.ToString()
            };
        }
        if (arg is byte[])
        {
            return new InnFork_RpcStack
            {
                Type = NeoRpcStackFabric.RpcEnumTypes.ByteArray.ToString(),
                Value = ((byte[])arg).ToHexString()
            };
        }
        if (arg is UInt160 u160)
            return new InnFork_RpcStack { Type = NeoRpcStackFabric.RpcEnumTypes.Hash160.ToString(), Value = u160.ToString() };

        if (arg is UInt256 u256)
            return new InnFork_RpcStack { Type = NeoRpcStackFabric.RpcEnumTypes.Hash256.ToString(), Value = u256.ToString() };

        if (arg is Neo.Cryptography.ECC.ECPoint pubKey)
            return new InnFork_RpcStack { Type = NeoRpcStackFabric.RpcEnumTypes.PublicKey.ToString(), Value = pubKey.ToString() };

        return new InnFork_RpcStack
        {
            Type = NeoRpcStackFabric.RpcEnumTypes.String.ToString(),
            Value = arg.ToString()
        };
    }
}


public class NeoInvokeResultsConverter
{


    public static RpcInvokeResult ConvertToRpcInvokeResult(string executionJson, string txId)
    {
        if (string.IsNullOrEmpty(executionJson)) return null;

        JToken? jsonObject = null;
        try
        {
            jsonObject = JToken.Parse(executionJson);
        }
        catch { return null; }


        RpcInvokeResult rpcInvokeResult = new RpcInvokeResult
        {
            Script = null,
            State = jsonObject["vmstate"]?.GetEnum<VMState>() ?? VMState.NONE,
            GasConsumed = long.Parse(jsonObject["gasconsumed"]?.AsString() ?? "")
        };

        rpcInvokeResult.Exception = jsonObject["exception"]?.AsString() ?? "";
        rpcInvokeResult.Session = jsonObject["session"]?.AsString() ?? "";


        //rpcInvokeResult.Tx = txId;

        try
        {
            rpcInvokeResult.Stack = ((JArray)jsonObject["stack"]).Select((p) => Neo.Network.RPC.Utility.StackItemFromJson((JObject)p)).ToArray();
        }
        catch { }

        try
        {
            rpcInvokeResult.Script = jsonObject["script"]?.AsString();
        }
        catch { }

        rpcInvokeResult.Tx = jsonObject["tx"]?.AsString();

        return rpcInvokeResult;
    }

    public static RpcInvokeResult ConvertToRpcInvokeResult_JObject(JObject executionJson, string txId)
    {
        return ConvertToRpcInvokeResult(executionJson.ToString(), txId);
    }

    public static RpcInvokeResult ConvertToRpcInvokeResult_RpcApplicationLog(RpcApplicationLog rpcAppLog_Param)
    {
        return ConvertToRpcInvokeResult_JObject(rpcAppLog_Param.Executions[0].ToJson(), rpcAppLog_Param.TxId.ToString());
    }

}


public class NeoStackItemConverter
{
    public static T GetValue<T>(RpcInvokeResult rpcInvokeResult, T defaultValue = default)
    {

        if (rpcInvokeResult != null && rpcInvokeResult.Stack != null && rpcInvokeResult.Stack.Length > 0)
        {
            StackItem item = rpcInvokeResult.Stack[0];

            if (item == null || item.Type.Equals(StackItemType.Any))
                return defaultValue;
            if (item is Neo.VM.Types.Boolean booleanValue)
                return (T)(object)booleanValue.GetBoolean();
            if (item is Neo.VM.Types.Integer integerValue)
                return (T)(object)integerValue.GetInteger();
            if (item is Neo.VM.Types.ByteString stringValue)
                return (T)(object)stringValue.GetString();
            if (item is Neo.VM.Types.Array arrayValue)
                return (T)(object)arrayValue.ToArray();
            if (item is Neo.VM.Types.Map mapValue)
                return (T)(object)mapValue.ToDictionary();
            if (item is Neo.VM.Types.Buffer BufferValue)
                return (T)(object)BufferValue.InnerBuffer.ToArray();

        }

        return defaultValue;
    }

    public static T GetValueFromParameter<T>(RpcInvokeResult rpcInvokeResult, int ValueIndex, T defaultValue = default)
    {
        if (rpcInvokeResult != null && rpcInvokeResult.Stack != null && rpcInvokeResult.Stack.Length > ValueIndex)
        {
            ContractParameter item = rpcInvokeResult.Stack[ValueIndex].ToParameter();

            object itemValue = item.Value; // ѕолучаем значение из ContractParameter
            ContractParameterType Type = item.Type;// 

            // ѕровер€ем тип значени€ и приводим его к нужному типу
            if (itemValue == null)
                return defaultValue;

            if (Type == ContractParameterType.Boolean && itemValue is bool boolValue)
            {
                return (T)(object)boolValue;
            }
            else if (Type == ContractParameterType.Integer && itemValue is BigInteger bigIntValue)
            {
                return (T)(object)bigIntValue;
            }
            else if (Type == ContractParameterType.ByteArray && itemValue is byte[] byteArray)
            {
                return (T)(object)byteArray;
            }
            else if (Type == ContractParameterType.String && itemValue is string stringValue)
            {
                return (T)(object)stringValue;
            }
            else if (Type == ContractParameterType.Hash160 && itemValue is UInt160 uint160Value)
            {
                return (T)(object)uint160Value;
            }
            else if (Type == ContractParameterType.Hash256 && itemValue is UInt256 uint256Value)
            {
                return (T)(object)uint256Value;
            }
            else if (Type == ContractParameterType.PublicKey && itemValue is Neo.Cryptography.ECC.ECPoint ecPoint)
            {
                return (T)(object)ecPoint;
            }
            else if (Type == ContractParameterType.Array && itemValue is Neo.VM.Types.Array arrayValue)
            {
                return (T)(object)arrayValue.ToArray();
            }
            else if (Type == ContractParameterType.Map && itemValue is Neo.VM.Types.Map mapValue)
            {
                return (T)(object)mapValue.ToDictionary();
            }
            else if (Type == ContractParameterType.InteropInterface && itemValue is Neo.VM.Types.InteropInterface interopValue)
            {
                return (T)(object)interopValue;
            }
            else if (Type == ContractParameterType.Void && itemValue == null)
            {
                return defaultValue;
            }
            else if (Type == ContractParameterType.Signature && itemValue is byte[] signatureBytes)
            {
                return (T)(object)signatureBytes;
            }
            else if (Type == ContractParameterType.Any)
            {
                return (T)itemValue; // ¬озвращаем значение как есть, если тип Any
            }

        }
        return defaultValue;

    }

    public static ContractParameter ConvertStackItemToContractParameter(StackItem item)
    {
        if (item == null) return null;
        StackItemType type = item.Type;

        ContractParameter parameter;

        switch (type)
        {
            case StackItemType.Any:
                parameter = new ContractParameter(ContractParameterType.Any);
                break;

            case StackItemType.Boolean:
                parameter = new ContractParameter(ContractParameterType.Boolean);
                parameter.Value = item.GetBoolean();
                break;

            case StackItemType.Integer:
                parameter = new ContractParameter(ContractParameterType.Integer);
                parameter.Value = item.GetInteger();
                break;

            case StackItemType.ByteString:
                // ѕытаемс€ преобразовать в строку, если это возможно
                try
                {
                    string str = item.GetString();
                    parameter = new ContractParameter(ContractParameterType.String);
                    parameter.Value = str;
                }
                catch
                {
                    // ≈сли не удалось преобразовать в строку, возвращаем как байтовый массив
                    byte[] bytes = item.GetSpan().ToArray();
                    parameter = new ContractParameter(ContractParameterType.ByteArray);
                    parameter.Value = bytes;
                }
                break;

            case StackItemType.Buffer:
                var bufferItem = (Neo.VM.Types.Buffer)item;
                parameter = new ContractParameter(ContractParameterType.ByteArray);
                parameter.Value = bufferItem.InnerBuffer.ToArray();
                break;

            case StackItemType.Array:
            case StackItemType.Struct:
                var arrayItem = (Neo.VM.Types.Array)item;
                parameter = new ContractParameter(ContractParameterType.Array);
                var arrayValue = new List<ContractParameter>();

                foreach (var element in arrayItem)
                {
                    var paramElement = ConvertStackItemToContractParameter(element);
                    if (paramElement != null)
                    {
                        arrayValue.Add(paramElement);
                    }
                }
                parameter.Value = arrayValue;
                break;

            case StackItemType.Map:
                var mapItem = (Neo.VM.Types.Map)item;
                parameter = new ContractParameter(ContractParameterType.Map);
                var mapValue = new List<KeyValuePair<ContractParameter, ContractParameter>>();

                foreach (var kvp in mapItem)
                {
                    var keyParam = ConvertStackItemToContractParameter(kvp.Key);
                    var valueParam = ConvertStackItemToContractParameter(kvp.Value);

                    if (keyParam != null && valueParam != null)
                    {
                        mapValue.Add(new KeyValuePair<ContractParameter, ContractParameter>(keyParam, valueParam));
                    }
                }
                parameter.Value = mapValue;
                break;

            case StackItemType.InteropInterface:
                parameter = new ContractParameter(ContractParameterType.InteropInterface);
                parameter.Value = item;
                break;

            case StackItemType.Pointer:
                try
                {
                    var pointerItem = (Neo.VM.Types.Pointer)item;
                    parameter = new ContractParameter(ContractParameterType.Integer);
                    parameter.Value = pointerItem.Position;
                }
                catch
                {
                    parameter = new ContractParameter(ContractParameterType.Any);
                }
                break;

            default:
                throw new NotSupportedException($"Ќеподдерживаемый тип StackItem: {type}");
        }

        return parameter;
    }

    public static async Task<string[]> GetSerializedStringArray(StackItem[] stackItems)
    {
        List<string> finalResults = new List<string>();
        foreach (var item in stackItems)
        {
            if (item is Neo.VM.Types.ByteString byteString)
            {

                StackItem deserializedItem = Neo.SmartContract.BinarySerializer.Deserialize(byteString.GetSpan().ToArray(), new ExecutionEngineLimits(), null);
                if (deserializedItem is Neo.VM.Types.Array array)
                {
                    foreach (var innerItem in array)
                    {
                        if (innerItem is Neo.VM.Types.Array innerArray)
                        {
                            foreach (var innerInnerItem in innerArray)
                            {
                                if (innerInnerItem is Neo.VM.Types.ByteString)
                                {
                                    string String = BitConverter.ToString(innerInnerItem.GetSpan().ToArray()).Replace("-", "");

                                    finalResults.Add(String);
                                }
                            }
                        }
                        else if (innerItem is Neo.VM.Types.ByteString)
                        {
                            string innerString = innerItem.GetString();
                            finalResults.Add(innerString);
                        }
                    }
                }
                else if (deserializedItem is Neo.VM.Types.ByteString)
                {
                    string innerString = deserializedItem.GetString();
                    finalResults.Add(innerString);
                }
            }
        }
        return finalResults.ToArray();
    }

    public static async Task<StackItem> GetSerializedStackItem(StackItem[] stackItems, int ValueIndex)
    {
        if (stackItems == null || stackItems.Length <= ValueIndex) return null;

        StackItem item = stackItems[ValueIndex];

        if (item is Neo.VM.Types.ByteString byteString)
        {
            //   string String = BitConverter.ToString(byteString.GetSpan().ToArray()).Replace("-", "");
            StackItem deserialized = Neo.SmartContract.BinarySerializer.Deserialize(byteString, new ExecutionEngineLimits(), null);

            return deserialized;

            StackItem deserializedItem;
            try
            {
                deserializedItem = Neo.SmartContract.BinarySerializer.Deserialize(byteString.GetSpan().ToArray(), new ExecutionEngineLimits(), null);
            }
            catch
            {
                return null;
            }

            return deserializedItem;
        }

        return null;
    }


}




