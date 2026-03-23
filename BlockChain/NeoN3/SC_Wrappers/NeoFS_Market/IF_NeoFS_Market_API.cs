using InnFork.NeoN3;

using Neo.SmartContract.Native;
using System;
using System.Numerics;
using InnFork.Blockchain.NEO3;
using Neo;
using Neo.SmartContract;
using Neo.VM.Types;
using Neo.SmartContract.Framework.Native;
using System.Threading.Tasks;

namespace InnForkInteropAPI.BlockChain.NeoN3.SC_Wrappers
{

    public partial class IFPlatform
    {






        public class SCPlatform_ProductShop
        {
            public static UInt160 ContractHash = UInt160.Parse("0xfbb8f364f082f85f5a8474a1c63394c140c3ce8e");
            public static bool TestNet = true;
            public static bool TestInvoke = false;
            public static string? DefaultUserWif { get; set; } = "";

            public static BigInteger CalculateFinallyProductPrice(UInt160 productId, UInt160 addonId, BigInteger Quantity)
            {
                return ExecuteContractWithResult<BigInteger>(ContractHash,
                                                         nameof(CalculateFinallyProductPrice),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(productId, addonId, Quantity));
            }
            public static Task<BigInteger> CalculateFinallyProductPriceAsync(UInt160 productId, UInt160 addonId, BigInteger Quantity)
 => ExecuteContractWithResultAsync<BigInteger>(ContractHash, nameof(CalculateFinallyProductPrice), TestNet, TestInvoke, DefaultUserWif, BuildParameters(productId, addonId, Quantity));


            public static void cancelOrder(UInt160 orderId, UInt160 customerAddress)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(cancelOrder),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(orderId, customerAddress));
            }
            public static Task cancelOrderAsync(UInt160 orderId, UInt160 customerAddress)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(cancelOrder), TestNet, TestInvoke, DefaultUserWif, BuildParameters(orderId, customerAddress));


            public static void confirmOrder(UInt160 orderId, UInt160 manufacturerAddress, UInt160 paymentTokenHash)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(confirmOrder),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(orderId, manufacturerAddress, paymentTokenHash));
            }
            public static Task confirmOrderAsync(UInt160 orderId, UInt160 manufacturerAddress, UInt160 paymentTokenHash)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(confirmOrder), TestNet, TestInvoke, DefaultUserWif, BuildParameters(orderId, manufacturerAddress, paymentTokenHash));


            public static void convertToFLMStableCoin()
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(convertToFLMStableCoin),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters());
            }
            public static Task convertToFLMStableCoinAsync()
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(convertToFLMStableCoin), TestNet, TestInvoke, DefaultUserWif, BuildParameters());


            public static void createManufacturerAccount(UInt160 manufacturerAddress, string name, byte[] publicKey)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(createManufacturerAccount),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(manufacturerAddress, name, publicKey));
            }
            public static Task createManufacturerAccountAsync(UInt160 manufacturerAddress, string name, byte[] publicKey)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(createManufacturerAccount), TestNet, TestInvoke, DefaultUserWif, BuildParameters(manufacturerAddress, name, publicKey));


            public static void createOrder(UInt160 orderId, UInt160 productId, UInt160 customerId, BigInteger quantity, UInt160 customerAddress)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(createOrder),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(orderId, productId, customerId, quantity, customerAddress));
            }
            public static Task createOrderAsync(UInt160 orderId, UInt160 productId, UInt160 customerId, BigInteger quantity, UInt160 customerAddress)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(createOrder), TestNet, TestInvoke, DefaultUserWif, BuildParameters(orderId, productId, customerId, quantity, customerAddress));


            public static void depositCustomerFunds(UInt160 customerAddress, UInt160 token, BigInteger amount)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(depositCustomerFunds),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(customerAddress, token, amount));
            }
            public static Task depositCustomerFundsAsync(UInt160 customerAddress, UInt160 token, BigInteger amount)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(depositCustomerFunds), TestNet, TestInvoke, DefaultUserWif, BuildParameters(customerAddress, token, amount));


            public static void doRequest()
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(doRequest),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters());
            }
            public static Task doRequestAsync()
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(doRequest), TestNet, TestInvoke, DefaultUserWif, BuildParameters());


            public static ManufacturerAccount getManufacturerAccount(UInt160 manufacturerAddress)
            {
                return ExecuteContractWithResult<ManufacturerAccount>(ContractHash,
                                                         nameof(getManufacturerAccount),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(manufacturerAddress));
            }
            public static Task<ManufacturerAccount> getManufacturerAccountAsync(UInt160 manufacturerAddress)
 => ExecuteContractWithResultAsync<ManufacturerAccount>(ContractHash, nameof(getManufacturerAccount), TestNet, TestInvoke, DefaultUserWif, BuildParameters(manufacturerAddress));


            public static Dictionary<string, BigInteger> getManufacturerSalesAnalytics(UInt160 manufacturerAddress)
            {
                return ExecuteContractWithResult<Dictionary<string, BigInteger>>(ContractHash,
                                                                          nameof(getManufacturerSalesAnalytics),
                                                                          TestNet,
                                                                          TestInvoke,
                                                                          DefaultUserWif,
                                                                          BuildParameters(manufacturerAddress));
            }
            public static Task<Dictionary<string, BigInteger>> getManufacturerSalesAnalyticsAsync(UInt160 manufacturerAddress)
 => ExecuteContractWithResultAsync<Dictionary<string, BigInteger>>(ContractHash, nameof(getManufacturerSalesAnalytics), TestNet, TestInvoke, DefaultUserWif, BuildParameters(manufacturerAddress));

            public static Order getOrder(UInt160 orderId)
            {
                return ExecuteContractWithResult<Order>(ContractHash,
                                                         nameof(getOrder),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(orderId));
            }
            public static Task<Order> getOrderAsync(UInt160 orderId)
 => ExecuteContractWithResultAsync<Order>(ContractHash, nameof(getOrder), TestNet, TestInvoke, DefaultUserWif, BuildParameters(orderId));


            public static ProductSalesStats getProductStatistics(UInt160 productId)
            {
                return ExecuteContractWithResult<ProductSalesStats>(ContractHash,
                                                         nameof(getProductStatistics),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(productId));
            }
            public static Task<ProductSalesStats> getProductStatisticsAsync(UInt160 productId)
 => ExecuteContractWithResultAsync<ProductSalesStats>(ContractHash, nameof(getProductStatistics), TestNet, TestInvoke, DefaultUserWif, BuildParameters(productId));


            public static string GetResponse()
            {
                return ExecuteContractWithResult<string>(ContractHash,
                                                         nameof(GetResponse),
                                                         TestNet,
                                                         true,
                                                         DefaultUserWif,
                                                         BuildParameters()) ?? string.Empty;
            }
            public static async Task<string> GetResponseAsync()
 => await ExecuteContractWithResultAsync<string>(ContractHash, nameof(GetResponse), TestNet, true, DefaultUserWif, BuildParameters()) ?? string.Empty;


            public static BigInteger getSwapRate(UInt160 fromToken, UInt160 toToken)
            {
                return ExecuteContractWithResult<BigInteger>(ContractHash,
                                                         nameof(getSwapRate),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(fromToken, toToken));
            }
            public static Task<BigInteger> getSwapRateAsync(UInt160 fromToken, UInt160 toToken)
 => ExecuteContractWithResultAsync<BigInteger>(ContractHash, nameof(getSwapRate), TestNet, TestInvoke, DefaultUserWif, BuildParameters(fromToken, toToken));


            public static BigInteger getTotalBackerRewards(string projectId, UInt160 backerAddress)
            {
                return ExecuteContractWithResult<BigInteger>(ContractHash,
                                                         nameof(getTotalBackerRewards),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, backerAddress));
            }
            public static Task<BigInteger> getTotalBackerRewardsAsync(string projectId, UInt160 backerAddress)
 => ExecuteContractWithResultAsync<BigInteger>(ContractHash, nameof(getTotalBackerRewards), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, backerAddress));


            public static void onOracleFlamingoPriceResponse(string requestedUrl, object userData, OracleResponseCode oracleResponse, string jsonString)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(onOracleFlamingoPriceResponse),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(requestedUrl, userData, oracleResponse, jsonString));
            }
            public static Task onOracleFlamingoPriceResponseAsync(string requestedUrl, object userData, OracleResponseCode oracleResponse, string jsonString)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(onOracleFlamingoPriceResponse), TestNet, TestInvoke, DefaultUserWif, BuildParameters(requestedUrl, userData, oracleResponse, jsonString));


            public static void OracleCallback(ByteString userKey, ByteString result)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(OracleCallback),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(userKey, result));
            }
            public static Task OracleCallbackAsync(ByteString userKey, ByteString result)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(OracleCallback), TestNet, TestInvoke, DefaultUserWif, BuildParameters(userKey, result));



            public static UInt160 purchaseProduct(UInt160 productId, UInt160 customerAddress, BigInteger quantity, UInt160 paymentToken)
            {
                return ExecuteContractWithResult<UInt160>(ContractHash,
                                                         nameof(purchaseProduct),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(productId, customerAddress, quantity, paymentToken)) ?? UInt160.Zero;
            }
            public static async Task<UInt160> purchaseProductAsync(UInt160 productId, UInt160 customerAddress, BigInteger quantity, UInt160 paymentToken)
 => await ExecuteContractWithResultAsync<UInt160>(ContractHash, nameof(purchaseProduct), TestNet, TestInvoke, DefaultUserWif, BuildParameters(productId, customerAddress, quantity, paymentToken)) ?? UInt160.Zero;


            public static ByteString Query(string key)
            {
                return ExecuteContractWithResult<ByteString>(ContractHash,
                                                         nameof(Query),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(key));
            }
            public static Task<ByteString> QueryAsync(string key)
 => ExecuteContractWithResultAsync<ByteString>(ContractHash, nameof(Query), TestNet, TestInvoke, DefaultUserWif, BuildParameters(key));


            public static void registerCustomer(UInt160 customerAddress)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(registerCustomer),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(customerAddress));
            }
            public static Task registerCustomerAsync(UInt160 customerAddress)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(registerCustomer), TestNet, TestInvoke, DefaultUserWif, BuildParameters(customerAddress));


            public static UInt160 registerProduct(UInt160 manufacturerAddress, string projectId, string name, string description, string neoFSContainerId, string neoFSObjectId, BigInteger price, UInt160 priceToken, BigInteger quantity)
            {
                return ExecuteContractWithResult<UInt160>(ContractHash,
                                                         nameof(registerProduct),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(manufacturerAddress, projectId, name, description, neoFSContainerId, neoFSObjectId, price, priceToken, quantity)) ?? UInt160.Zero;
            }
            public static async Task<UInt160> registerProductAsync(UInt160 manufacturerAddress, string projectId, string name, string description, string neoFSContainerId, string neoFSObjectId, BigInteger price, UInt160 priceToken, BigInteger quantity)
 => await ExecuteContractWithResultAsync<UInt160>(ContractHash, nameof(registerProduct), TestNet, TestInvoke, DefaultUserWif, BuildParameters(manufacturerAddress, projectId, name, description, neoFSContainerId, neoFSObjectId, price, priceToken, quantity)) ?? UInt160.Zero;


            public static void RequestObject(string containerId, string objectId, string userKey)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(RequestObject),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(containerId, objectId, userKey));
            }
            public static Task RequestObjectAsync(string containerId, string objectId, string userKey)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(RequestObject), TestNet, TestInvoke, DefaultUserWif, BuildParameters(containerId, objectId, userKey));


            public static void setProductDiscount(UInt160 productId, bool isActive, BigInteger discountPercent)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(setProductDiscount),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(productId, isActive, discountPercent));
            }
            public static Task setProductDiscountAsync(UInt160 productId, bool isActive, BigInteger discountPercent)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(setProductDiscount), TestNet, TestInvoke, DefaultUserWif, BuildParameters(productId, isActive, discountPercent));


            public static void setSwapRate(UInt160 fromToken, UInt160 toToken, BigInteger rate)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(setSwapRate),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(fromToken, toToken, rate));
            }
            public static Task setSwapRateAsync(UInt160 fromToken, UInt160 toToken, BigInteger rate)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(setSwapRate), TestNet, TestInvoke, DefaultUserWif, BuildParameters(fromToken, toToken, rate));


            public static BigInteger swapTokenToFUSD(UInt160 userAddress, UInt160 fromToken, BigInteger amount)
            {
                return ExecuteContractWithResult<BigInteger>(ContractHash,
                                                         nameof(swapTokenToFUSD),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(userAddress, fromToken, amount));
            }
            public static Task<BigInteger> swapTokenToFUSDAsync(UInt160 userAddress, UInt160 fromToken, BigInteger amount)
 => ExecuteContractWithResultAsync<BigInteger>(ContractHash, nameof(swapTokenToFUSD), TestNet, TestInvoke, DefaultUserWif, BuildParameters(userAddress, fromToken, amount));


            public static void updateProductStock(UInt160 productId, BigInteger newQuantity)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(updateProductStock),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(productId, newQuantity));
            }
            public static Task updateProductStockAsync(UInt160 productId, BigInteger newQuantity)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(updateProductStock), TestNet, TestInvoke, DefaultUserWif, BuildParameters(productId, newQuantity));




        }
    }
}
