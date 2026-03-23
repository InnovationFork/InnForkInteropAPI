using InnFork.Blockchain.NEO3;
using InnFork.NeoN3;
using Neo;
using Neo.SmartContract.Framework.Native;
using Neo.SmartContract.Native;
using System;
using System.Numerics;
using System.Threading.Tasks;

namespace InnForkInteropAPI.BlockChain.NeoN3.SC_Wrappers
{


    public partial class IFPlatform
    {


        public class Ai_Moderator_API
        {
            // Локальная конфигурация вызова смарт-контракта (не используем SCPlatform_AiModerator)
            public static UInt160 ContractHash = UInt160.Parse("0xbe0fe0adc0702a7773723517f8d98b36393bb1c2");
            public static bool TestNet = true;
            public static bool TestInvoke = false;
            public static string? DefaultUserWif { get; set; } = "";


            public static void ConfigureOracle(string url, string jsonPath)
            {
                ExecuteContractWithoutResult(ContractHash,
                                             nameof(ConfigureOracle),
                                             TestNet,
                                             TestInvoke,
                                             DefaultUserWif,
                                             BuildParameters(url, jsonPath));
            }
            public static Task ConfigureOracleAsync(string url, string jsonPath)
            => ExecuteContractWithoutResultAsync(ContractHash, nameof(ConfigureOracle), TestNet, TestInvoke, DefaultUserWif, BuildParameters(url, jsonPath));


            public static BigInteger GetConfidenceScore(string requestId)
            {
                return ExecuteContractWithResult<BigInteger>(ContractHash,
                                                            nameof(GetConfidenceScore),
                                                            TestNet,
                                                            true,
                                                            DefaultUserWif,
                                                            BuildParameters(requestId));
            }
            public static Task<BigInteger> GetConfidenceScoreAsync(string requestId)
 => ExecuteContractWithResultAsync<BigInteger>(ContractHash, nameof(GetConfidenceScore), TestNet, true, DefaultUserWif, BuildParameters(requestId));

            // Исправление неоднозначности Dictionary<<TKey, TValue>:
            // Явно указываем пространство имён Neo.SmartContract.Framework для Dictionary<

            public static Dictionary<string, BigInteger> GetEnhancedModerationStats(string requestId, string projectId)
            {
                return ExecuteContractWithResult<Dictionary<string, BigInteger>>(ContractHash,
                                                                                                      nameof(GetEnhancedModerationStats),
                                                                                                      TestNet,
                                                                                                      true,
                                                                                                      DefaultUserWif,
                                                                                                      BuildParameters(requestId, projectId));
            }
            public static Task<Dictionary<string, BigInteger>> GetEnhancedModerationStatsAsync(string requestId, string projectId)
 => ExecuteContractWithResultAsync<Dictionary<string, BigInteger>>(ContractHash, nameof(GetEnhancedModerationStats), TestNet, true, DefaultUserWif, BuildParameters(requestId, projectId));

            public static string[] GetModerationHistory(UInt160 address)
            {
                return ExecuteContractWithResult<string[]>(ContractHash,
                                                           nameof(GetModerationHistory),
                                                           TestNet,
                                                           true,
                                                           DefaultUserWif,
                                                           BuildParameters(address)) ?? Array.Empty<string>();
            }
            public static async Task<string[]> GetModerationHistoryAsync(UInt160 address)
 => await ExecuteContractWithResultAsync<string[]>(ContractHash, nameof(GetModerationHistory), TestNet, TestInvoke, DefaultUserWif, BuildParameters(address)) ?? Array.Empty<string>();

            public static object[] GetModerationHistoryWithContext(UInt160 address, string projectId)
            {
                return ExecuteContractWithResult<object[]>(ContractHash,
                                                           nameof(GetModerationHistoryWithContext),
                                                           TestNet,
                                                           true,
                                                           DefaultUserWif,
                                                           BuildParameters(address, projectId)) ?? Array.Empty<object>();
            }
            public static async Task<object[]> GetModerationHistoryWithContextAsync(UInt160 address, string projectId)
 => await ExecuteContractWithResultAsync<object[]>(ContractHash, nameof(GetModerationHistoryWithContext), TestNet, TestInvoke, DefaultUserWif, BuildParameters(address, projectId)) ?? Array.Empty<object>();

            public static ModerationResult GetModerationResult(string requestId)
            {
                return ExecuteContractWithResult<ModerationResult>(ContractHash,
                                                                                  nameof(GetModerationResult),
                                                                                  TestNet,
                                                                                  true,
                                                                                  DefaultUserWif,
                                                                                  BuildParameters(requestId));
            }
            public static Task<ModerationResult> GetModerationResultAsync(string requestId)
 => ExecuteContractWithResultAsync<ModerationResult>(ContractHash, nameof(GetModerationResult), TestNet, true, DefaultUserWif, BuildParameters(requestId));

            public static Dictionary<string, BigInteger> GetModerationStats(string requestId)
            {
                return ExecuteContractWithResult<Dictionary<string, BigInteger>>(ContractHash,
                                                                                                      nameof(GetModerationStats),
                                                                                                      TestNet,
                                                                                                      true,
                                                                                                      DefaultUserWif,
                                                                                                      BuildParameters(requestId));
            }
            public static Task<Dictionary<string, BigInteger>> GetModerationStatsAsync(string requestId)
 => ExecuteContractWithResultAsync<Dictionary<string, BigInteger>>(ContractHash, nameof(GetModerationStats), TestNet, true, DefaultUserWif, BuildParameters(requestId));



            public static bool HasViolationFlag(string requestId, ViolationFlag flag)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                       nameof(HasViolationFlag),
                                                       TestNet,
                                                       TestInvoke,
                                                       DefaultUserWif,
                                                       BuildParameters(requestId, flag));
            }
            public static Task<bool> HasViolationFlagAsync(string requestId, ViolationFlag flag)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(HasViolationFlag), TestNet, TestInvoke, DefaultUserWif, BuildParameters(requestId, flag));

            public static void Initialize(UInt160 owner)
            {
                ExecuteContractWithoutResult(ContractHash,
                                             nameof(Initialize),
                                             TestNet,
                                             TestInvoke,
                                             DefaultUserWif,
                                             BuildParameters(owner));
            }
            public static Task InitializeAsync(UInt160 owner)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(Initialize), TestNet, TestInvoke, DefaultUserWif, BuildParameters(owner));

            public static bool IsModerationApproved(string requestId)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                       nameof(IsModerationApproved),
                                                       TestNet,
                                                       true,
                                                       DefaultUserWif,
                                                       BuildParameters(requestId));
            }
            public static Task<bool> IsModerationApprovedAsync(string requestId)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(IsModerationApproved), TestNet, true, DefaultUserWif, BuildParameters(requestId));



            public static void ManuallyApplySanctions(string requestId, string projectId, UInt160 admin)
            {
                ExecuteContractWithoutResult(ContractHash,
                                             nameof(ManuallyApplySanctions),
                                             TestNet,
                                             TestInvoke,
                                             DefaultUserWif,
                                             BuildParameters(requestId, projectId, admin));
            }
            public static Task ManuallyApplySanctionsAsync(string requestId, string projectId, UInt160 admin)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(ManuallyApplySanctions), TestNet, TestInvoke, DefaultUserWif, BuildParameters(requestId, projectId, admin));

            public static string ModerateDisputeEvidence(string projectId, string disputeId, string evidenceJson, UInt160 requester, bool autoEnforce = true)
            {
                return ExecuteContractWithResult<string>(ContractHash,
                                                         nameof(ModerateDisputeEvidence),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, disputeId, evidenceJson, requester, autoEnforce)) ?? string.Empty;
            }
            public static async Task<string> ModerateDisputeEvidenceAsync(string projectId, string disputeId, string evidenceJson, UInt160 requester, bool autoEnforce = true)
 => await ExecuteContractWithResultAsync<string>(ContractHash, nameof(ModerateDisputeEvidence), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, disputeId, evidenceJson, requester, autoEnforce)) ?? string.Empty;

            public static string ModerateManufacturerProfile(string projectId, UInt160 manufacturerAddress, string profileJson, UInt160 requester, bool autoEnforce = true)
            {
                return ExecuteContractWithResult<string>(ContractHash,
                                                         nameof(ModerateManufacturerProfile),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, manufacturerAddress, profileJson, requester, autoEnforce)) ?? string.Empty;
            }
            public static async Task<string> ModerateManufacturerProfileAsync(string projectId, UInt160 manufacturerAddress, string profileJson, UInt160 requester, bool autoEnforce = true)
 => await ExecuteContractWithResultAsync<string>(ContractHash, nameof(ModerateManufacturerProfile), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, manufacturerAddress, profileJson, requester, autoEnforce)) ?? string.Empty;

            public static string ModerateProductDescription(string productId, string productJson, UInt160 requester, bool autoEnforce = false)
            {
                return ExecuteContractWithResult<string>(ContractHash,
                                                         nameof(ModerateProductDescription),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(productId, productJson, requester, autoEnforce)) ?? string.Empty;
            }
            public static async Task<string> ModerateProductDescriptionAsync(string productId, string productJson, UInt160 requester, bool autoEnforce = false)
 => await ExecuteContractWithResultAsync<string>(ContractHash, nameof(ModerateProductDescription), TestNet, TestInvoke, DefaultUserWif, BuildParameters(productId, productJson, requester, autoEnforce)) ?? string.Empty;

            public static string ModerateProjectDescription(string projectId, string descriptionJson, UInt160 requester, bool autoEnforce = false)
            {
                return ExecuteContractWithResult<string>(ContractHash,
                                                         nameof(ModerateProjectDescription),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, descriptionJson, requester, autoEnforce)) ?? string.Empty;
            }
            public static async Task<string> ModerateProjectDescriptionAsync(string projectId, string descriptionJson, UInt160 requester, bool autoEnforce = false)
 => await ExecuteContractWithResultAsync<string>(ContractHash, nameof(ModerateProjectDescription), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, descriptionJson, requester, autoEnforce)) ?? string.Empty;

            public static string ModerateProjectOffer(string offerId, string offerJson, UInt160 requester, bool autoEnforce = false)
            {
                return ExecuteContractWithResult<string>(ContractHash,
                                                         nameof(ModerateProjectOffer),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(offerId, offerJson, requester, autoEnforce)) ?? string.Empty;
            }
            public static async Task<string> ModerateProjectOfferAsync(string offerId, string offerJson, UInt160 requester, bool autoEnforce = false)
 => await ExecuteContractWithResultAsync<string>(ContractHash, nameof(ModerateProjectOffer), TestNet, TestInvoke, DefaultUserWif, BuildParameters(offerId, offerJson, requester, autoEnforce)) ?? string.Empty;

            public static string ModerateProjectUpdate(string projectId, string updateId, string updateJson, UInt160 requester, bool autoEnforce = false)
            {
                return ExecuteContractWithResult<string>(ContractHash,
                                                         nameof(ModerateProjectUpdate),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, updateId, updateJson, requester, autoEnforce)) ?? string.Empty;
            }
            public static async Task<string> ModerateProjectUpdateAsync(string projectId, string updateId, string updateJson, UInt160 requester, bool autoEnforce = false)
 => await ExecuteContractWithResultAsync<string>(ContractHash, nameof(ModerateProjectUpdate), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, updateId, updateJson, requester, autoEnforce)) ?? string.Empty;

            public static string ModerateRefundRequest(string projectId, string refundId, string refundJson, UInt160 requester, bool autoEnforce = true)
            {
                return ExecuteContractWithResult<string>(ContractHash,
                                                         nameof(ModerateRefundRequest),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, refundId, refundJson, requester, autoEnforce)) ?? string.Empty;
            }
            public static async Task<string> ModerateRefundRequestAsync(string projectId, string refundId, string refundJson, UInt160 requester, bool autoEnforce = true)
 => await ExecuteContractWithResultAsync<string>(ContractHash, nameof(ModerateRefundRequest), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, refundId, refundJson, requester, autoEnforce)) ?? string.Empty;

            public static string ModerateUserComment(string projectId, string commentId, string commentJson, UInt160 author, bool autoEnforce = false)
            {
                return ExecuteContractWithResult<string>(ContractHash,
                                                         nameof(ModerateUserComment),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, commentId, commentJson, author, autoEnforce)) ?? string.Empty;
            }
            public static async Task<string> ModerateUserCommentAsync(string projectId, string commentId, string commentJson, UInt160 author, bool autoEnforce = false)
 => await ExecuteContractWithResultAsync<string>(ContractHash, nameof(ModerateUserComment), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, commentId, commentJson, author, autoEnforce)) ?? string.Empty;

            public static void OnOracleModerationResponse(string requestedUrl, object userData, OracleResponseCode code, string jsonResponse)
            {
                ExecuteContractWithoutResult(ContractHash,
                                             nameof(OnOracleModerationResponse),
                                             TestNet,
                                             TestInvoke,
                                             DefaultUserWif,
                                             BuildParameters(requestedUrl, userData, code, jsonResponse));
            }
            public static Task OnOracleModerationResponseAsync(string requestedUrl, object userData, OracleResponseCode code, string jsonResponse)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(OnOracleModerationResponse), TestNet, TestInvoke, DefaultUserWif, BuildParameters(requestedUrl, userData, code, jsonResponse));

            public static void RehabilitateParticipant(string projectId, UInt160 participant, UInt160 admin)
            {
                ExecuteContractWithoutResult(ContractHash,
                                             nameof(RehabilitateParticipant),
                                             TestNet,
                                             TestInvoke,
                                             DefaultUserWif,
                                             BuildParameters(projectId, participant, admin));
            }
            public static Task RehabilitateParticipantAsync(string projectId, UInt160 participant, UInt160 admin)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(RehabilitateParticipant), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, participant, admin));



            public static void SetMainGatewayContract(UInt160 newAddress)
            {
                ExecuteContractWithoutResult(ContractHash,
                                             nameof(SetMainGatewayContract),
                                             TestNet,
                                             TestInvoke,
                                             DefaultUserWif,
                                             BuildParameters(newAddress));
            }
            public static Task SetMainGatewayContractAsync(UInt160 newAddress)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(SetMainGatewayContract), TestNet, TestInvoke, DefaultUserWif, BuildParameters(newAddress));

            public static void SetPaused(bool paused)
            {
                ExecuteContractWithoutResult(ContractHash,
                                             nameof(SetPaused),
                                             TestNet,
                                             TestInvoke,
                                             DefaultUserWif,
                                             BuildParameters(paused));
            }
            public static Task SetPausedAsync(bool paused)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(SetPaused), TestNet, TestInvoke, DefaultUserWif, BuildParameters(paused));

            public static void SetStateStorageContract(UInt160 newAddress)
            {
                ExecuteContractWithoutResult(ContractHash,
                                             nameof(SetStateStorageContract),
                                             TestNet,
                                             TestInvoke,
                                             DefaultUserWif,
                                             BuildParameters(newAddress));
            }
            public static Task SetStateStorageContractAsync(UInt160 newAddress)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(SetStateStorageContract), TestNet, TestInvoke, DefaultUserWif, BuildParameters(newAddress));

            public static void TransferOwnership(UInt160 newOwner)
            {
                ExecuteContractWithoutResult(ContractHash,
                                             nameof(TransferOwnership),
                                             TestNet,
                                             TestInvoke,
                                             DefaultUserWif,
                                             BuildParameters(newOwner));
            }
            public static Task TransferOwnershipAsync(UInt160 newOwner)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(TransferOwnership), TestNet, TestInvoke, DefaultUserWif, BuildParameters(newOwner));


        }


        enum Network { TestNet, MainNet }
    }
}