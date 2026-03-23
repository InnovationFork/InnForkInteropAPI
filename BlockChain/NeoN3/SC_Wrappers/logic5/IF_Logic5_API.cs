using System;
using System.Numerics;
using System.Threading.Tasks;
using InnFork.Blockchain.NEO3;
using InnFork.NeoN3;
using InnFork.NeoN3.Enums;
using Neo;
using Neo.SmartContract;
using Neo.VM.Types;

namespace InnForkInteropAPI.BlockChain.NeoN3.SC_Wrappers
{

    public partial class IFPlatform
    {
        public partial class SCPlatform_Logic5
        {
            public static UInt160 ContractHash = UInt160.Parse("0x34e377b4412f17c51d72be19516550844c74831f");
            public static bool TestNet = true;
            public static bool TestInvoke = false;
            public static string? DefaultUserWif { get; set; } = "";

            public static BigInteger calculateManufacturerFinalScore(string projectId, UInt160 manufacturer)
            {
                return ExecuteContractWithResult<BigInteger>(ContractHash,
                nameof(calculateManufacturerFinalScore),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(projectId, manufacturer));
            }
            public static Task<BigInteger> calculateManufacturerFinalScoreAsync(string projectId, UInt160 manufacturer)
            => ExecuteContractWithResultAsync<BigInteger>(ContractHash,
            nameof(calculateManufacturerFinalScore),
            TestNet,
            TestInvoke,
            DefaultUserWif,
            BuildParameters(projectId, manufacturer))!;

            public static BigInteger calculateManufacturerWeightedVoteResult(string projectId, UInt160 manufacturer)
            {
                return ExecuteContractWithResult<BigInteger>(ContractHash,
                nameof(calculateManufacturerWeightedVoteResult),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(projectId, manufacturer));
            }
            public static Task<BigInteger> calculateManufacturerWeightedVoteResultAsync(string projectId, UInt160 manufacturer)
            => ExecuteContractWithResultAsync<BigInteger>(ContractHash,
            nameof(calculateManufacturerWeightedVoteResult),
            TestNet,
            TestInvoke,
            DefaultUserWif,
            BuildParameters(projectId, manufacturer))!;

            public static bool canActivateManufacturer(string projectId, UInt160 manufacturer)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                nameof(canActivateManufacturer),
                TestNet,
                true,
                DefaultUserWif,
                BuildParameters(projectId, manufacturer));
            }
            public static Task<bool> canActivateManufacturerAsync(string projectId, UInt160 manufacturer)
            => ExecuteContractWithResultAsync<bool>(ContractHash,
            nameof(canActivateManufacturer),
            TestNet,
            true,
            DefaultUserWif,
            BuildParameters(projectId, manufacturer))!;

            public static bool canBackerVote(string projectId, UInt160 backer, bool ignoreAlreadyVoted = false)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                nameof(canBackerVote),
                TestNet,
                true,
                DefaultUserWif,
                BuildParameters(projectId, backer, ignoreAlreadyVoted));
            }
            public static Task<bool> canBackerVoteAsync(string projectId, UInt160 backer, bool ignoreAlreadyVoted = false)
            => ExecuteContractWithResultAsync<bool>(ContractHash,
            nameof(canBackerVote),
            TestNet,
            true,
            DefaultUserWif,
            BuildParameters(projectId, backer, ignoreAlreadyVoted))!;

            public static void ClearVotingTierWeightsAll(string projectId)
            {
                ExecuteContractWithoutResult(ContractHash,
                nameof(ClearVotingTierWeightsAll),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(projectId));
            }
            public static Task ClearVotingTierWeightsAllAsync(string projectId)
            => ExecuteContractWithoutResultAsync(ContractHash,
            nameof(ClearVotingTierWeightsAll),
            TestNet,
            TestInvoke,
            DefaultUserWif,
            BuildParameters(projectId));

            public static BigInteger getBackerVoteWeight(string projectId, UInt160 backer)
            {
                return ExecuteContractWithResult<BigInteger>(ContractHash,
                nameof(getBackerVoteWeight),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(projectId, backer));
            }
            public static Task<BigInteger> getBackerVoteWeightAsync(string projectId, UInt160 backer)
            => ExecuteContractWithResultAsync<BigInteger>(ContractHash,
            nameof(getBackerVoteWeight),
            TestNet,
            TestInvoke,
            DefaultUserWif,
            BuildParameters(projectId, backer))!;

            public static BigInteger getExternalRating(string projectId, UInt160 manufacturer)
            {
                return ExecuteContractWithResult<BigInteger>(ContractHash,
                nameof(getExternalRating),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(projectId, manufacturer));
            }
            public static Task<BigInteger> getExternalRatingAsync(string projectId, UInt160 manufacturer)
            => ExecuteContractWithResultAsync<BigInteger>(ContractHash,
            nameof(getExternalRating),
            TestNet,
            TestInvoke,
            DefaultUserWif,
            BuildParameters(projectId, manufacturer))!;

            public static byte GetVoterTier(string projectId, string voteId, UInt160 voter)
            {
                return ExecuteContractWithResult<byte>(ContractHash,
                nameof(GetVoterTier),
                TestNet,
                true,
                DefaultUserWif,
                BuildParameters(projectId, voteId, voter));
            }
            public static Task<byte> GetVoterTierAsync(string projectId, string voteId, UInt160 voter)
            => ExecuteContractWithResultAsync<byte>(ContractHash,
            nameof(GetVoterTier),
            TestNet,
            true,
            DefaultUserWif,
            BuildParameters(projectId, voteId, voter))!;

            public static string[] GetVotingTierIds(string projectId)
            {
                return ExecuteContractWithResult<string[]>(ContractHash,
                nameof(GetVotingTierIds),
                TestNet,
                true,
                DefaultUserWif,
                BuildParameters(projectId)) ?? System.Array.Empty<string>();
            }
            public static async Task<string[]> GetVotingTierIdsAsync(string projectId)
            {
                var res = await ExecuteContractWithResultAsync<string[]>(ContractHash,
                nameof(GetVotingTierIds),
                TestNet,
                true,
                DefaultUserWif,
                BuildParameters(projectId)).ConfigureAwait(false);
                return res ?? System.Array.Empty<string>();
            }

            public static BigInteger GetVotingTierWeight(string projectId, string tierId)
            {
                return ExecuteContractWithResult<BigInteger>(ContractHash,
                nameof(GetVotingTierWeight),
                TestNet,
                true,
                DefaultUserWif,
                BuildParameters(projectId, tierId));
            }
            public static Task<BigInteger> GetVotingTierWeightAsync(string projectId, string tierId)
            => ExecuteContractWithResultAsync<BigInteger>(ContractHash,
            nameof(GetVotingTierWeight),
            TestNet,
            true,
            DefaultUserWif,
            BuildParameters(projectId, tierId))!;

            public static void handleContractBreachResolution(string projectId, string disputeId)
            {
                ExecuteContractWithoutResult(ContractHash,
                nameof(handleContractBreachResolution),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(projectId, disputeId));
            }
            public static Task handleContractBreachResolutionAsync(string projectId, string disputeId)
            => ExecuteContractWithoutResultAsync(ContractHash,
            nameof(handleContractBreachResolution),
            TestNet,
            TestInvoke,
            DefaultUserWif,
            BuildParameters(projectId, disputeId));

            public static void handleDisputeEscalation(string projectId, string disputeId)
            {
                ExecuteContractWithoutResult(ContractHash,
                nameof(handleDisputeEscalation),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(projectId, disputeId));
            }
            public static Task handleDisputeEscalationAsync(string projectId, string disputeId)
            => ExecuteContractWithoutResultAsync(ContractHash,
            nameof(handleDisputeEscalation),
            TestNet,
            TestInvoke,
            DefaultUserWif,
            BuildParameters(projectId, disputeId));

            public static void handleDisputeRejection(string projectId, string disputeId)
            {
                ExecuteContractWithoutResult(ContractHash,
                nameof(handleDisputeRejection),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(projectId, disputeId));
            }
            public static Task handleDisputeRejectionAsync(string projectId, string disputeId)
            => ExecuteContractWithoutResultAsync(ContractHash,
            nameof(handleDisputeRejection),
            TestNet,
            TestInvoke,
            DefaultUserWif,
            BuildParameters(projectId, disputeId));

            public static void handleDisputeResolution(string projectId, string disputeId)
            {
                ExecuteContractWithoutResult(ContractHash,
                nameof(handleDisputeResolution),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(projectId, disputeId));
            }
            public static Task handleDisputeResolutionAsync(string projectId, string disputeId)
            => ExecuteContractWithoutResultAsync(ContractHash,
            nameof(handleDisputeResolution),
            TestNet,
            TestInvoke,
            DefaultUserWif,
            BuildParameters(projectId, disputeId));

            public static void handleFraudDisputeResolution(string projectId, string disputeId)
            {
                ExecuteContractWithoutResult(ContractHash,
                nameof(handleFraudDisputeResolution),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(projectId, disputeId));
            }
            public static Task handleFraudDisputeResolutionAsync(string projectId, string disputeId)
            => ExecuteContractWithoutResultAsync(ContractHash,
            nameof(handleFraudDisputeResolution),
            TestNet,
            TestInvoke,
            DefaultUserWif,
            BuildParameters(projectId, disputeId));

            public static void handleFraudEscalation(string projectId, string disputeId)
            {
                ExecuteContractWithoutResult(ContractHash,
                nameof(handleFraudEscalation),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(projectId, disputeId));
            }
            public static Task handleFraudEscalationAsync(string projectId, string disputeId)
            => ExecuteContractWithoutResultAsync(ContractHash,
            nameof(handleFraudEscalation),
            TestNet,
            TestInvoke,
            DefaultUserWif,
            BuildParameters(projectId, disputeId));

            public static void handleGeneralDisputeResolution(string projectId, string disputeId)
            {
                ExecuteContractWithoutResult(ContractHash,
                nameof(handleGeneralDisputeResolution),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(projectId, disputeId));
            }
            public static Task handleGeneralDisputeResolutionAsync(string projectId, string disputeId)
            => ExecuteContractWithoutResultAsync(ContractHash,
            nameof(handleGeneralDisputeResolution),
            TestNet,
            TestInvoke,
            DefaultUserWif,
            BuildParameters(projectId, disputeId));

            public static void handleMilestoneDisputeResolution(string projectId, string disputeId)
            {
                ExecuteContractWithoutResult(ContractHash,
                nameof(handleMilestoneDisputeResolution),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(projectId, disputeId));
            }
            public static Task handleMilestoneDisputeResolutionAsync(string projectId, string disputeId)
            => ExecuteContractWithoutResultAsync(ContractHash,
            nameof(handleMilestoneDisputeResolution),
            TestNet,
            TestInvoke,
            DefaultUserWif,
            BuildParameters(projectId, disputeId));

            public static void handleMilestoneEscalation(string projectId, string disputeId)
            {
                ExecuteContractWithoutResult(ContractHash,
                nameof(handleMilestoneEscalation),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(projectId, disputeId));
            }
            public static Task handleMilestoneEscalationAsync(string projectId, string disputeId)
            => ExecuteContractWithoutResultAsync(ContractHash,
            nameof(handleMilestoneEscalation),
            TestNet,
            TestInvoke,
            DefaultUserWif,
            BuildParameters(projectId, disputeId));

            public static void handlePaymentDisputeResolution(string projectId, string disputeId)
            {
                ExecuteContractWithoutResult(ContractHash,
                nameof(handlePaymentDisputeResolution),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(projectId, disputeId));
            }
            public static Task handlePaymentDisputeResolutionAsync(string projectId, string disputeId)
            => ExecuteContractWithoutResultAsync(ContractHash,
            nameof(handlePaymentDisputeResolution),
            TestNet,
            TestInvoke,
            DefaultUserWif,
            BuildParameters(projectId, disputeId));

            public static void handlePaymentEscalation(string projectId, string disputeId)
            {
                ExecuteContractWithoutResult(ContractHash,
                nameof(handlePaymentEscalation),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(projectId, disputeId));
            }
            public static Task handlePaymentEscalationAsync(string projectId, string disputeId)
            => ExecuteContractWithoutResultAsync(ContractHash,
            nameof(handlePaymentEscalation),
            TestNet,
            TestInvoke,
            DefaultUserWif,
            BuildParameters(projectId, disputeId));

            public static void handleQualityDisputeResolution(string projectId, string disputeId)
            {
                ExecuteContractWithoutResult(ContractHash,
                nameof(handleQualityDisputeResolution),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(projectId, disputeId));
            }
            public static Task handleQualityDisputeResolutionAsync(string projectId, string disputeId)
            => ExecuteContractWithoutResultAsync(ContractHash,
            nameof(handleQualityDisputeResolution),
            TestNet,
            TestInvoke,
            DefaultUserWif,
            BuildParameters(projectId, disputeId));

            public static bool hasManufacturerUsedMilestoneFunding(string projectId, UInt160 manufacturerId)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                nameof(hasManufacturerUsedMilestoneFunding),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(projectId, manufacturerId));
            }
            public static Task<bool> hasManufacturerUsedMilestoneFundingAsync(string projectId, UInt160 manufacturerId)
            => ExecuteContractWithResultAsync<bool>(ContractHash,
            nameof(hasManufacturerUsedMilestoneFunding),
            TestNet,
            TestInvoke,
            DefaultUserWif,
            BuildParameters(projectId, manufacturerId))!;

            public static void RemoveVotingTierWeight(string projectId, string tierId)
            {
                ExecuteContractWithoutResult(ContractHash,
                nameof(RemoveVotingTierWeight),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(projectId, tierId));
            }
            public static Task RemoveVotingTierWeightAsync(string projectId, string tierId)
            => ExecuteContractWithoutResultAsync(ContractHash,
            nameof(RemoveVotingTierWeight),
            TestNet,
            TestInvoke,
            DefaultUserWif,
            BuildParameters(projectId, tierId));

            public static void setAutoSelectWinner(string projectId, UInt160 backer, UInt160 manufacturer)
            {
                ExecuteContractWithoutResult(ContractHash,
                nameof(setAutoSelectWinner),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(projectId, backer, manufacturer));
            }
            public static Task setAutoSelectWinnerAsync(string projectId, UInt160 backer, UInt160 manufacturer)
            => ExecuteContractWithoutResultAsync(ContractHash,
            nameof(setAutoSelectWinner),
            TestNet,
            TestInvoke,
            DefaultUserWif,
            BuildParameters(projectId, backer, manufacturer));

            public static void SetVoterTier(string projectId, string voteId, UInt160 voter, byte tier)
            {
                ExecuteContractWithoutResult(ContractHash,
                nameof(SetVoterTier),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(projectId, voteId, voter, tier));
            }
            public static Task SetVoterTierAsync(string projectId, string voteId, UInt160 voter, byte tier)
            => ExecuteContractWithoutResultAsync(ContractHash,
            nameof(SetVoterTier),
            TestNet,
            TestInvoke,
            DefaultUserWif,
            BuildParameters(projectId, voteId, voter, tier));

            public static void SetVotingTierWeight(string projectId, string tierId, BigInteger weight)
            {
                ExecuteContractWithoutResult(ContractHash,
                nameof(SetVotingTierWeight),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(projectId, tierId, weight));
            }
            public static Task SetVotingTierWeightAsync(string projectId, string tierId, BigInteger weight)
            => ExecuteContractWithoutResultAsync(ContractHash,
            nameof(SetVotingTierWeight),
            TestNet,
            TestInvoke,
            DefaultUserWif,
            BuildParameters(projectId, tierId, weight));

            public static void validateManufacturer(string projectId, UInt160 manufacturer)
            {
                ExecuteContractWithoutResult(ContractHash,
                nameof(validateManufacturer),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(projectId, manufacturer));
            }
            public static Task validateManufacturerAsync(string projectId, UInt160 manufacturer)
            => ExecuteContractWithoutResultAsync(ContractHash,
            nameof(validateManufacturer),
            TestNet,
            TestInvoke,
            DefaultUserWif,
            BuildParameters(projectId, manufacturer));

            // ---------------- Dependencies (State / Moderator / StorageLogic) ----------------
            // State
            public static UInt160 GetStateContractHash()
            {
                return ExecuteContractWithResult<UInt160>(ContractHash,
                nameof(GetStateContractHash),
                TestNet,
                true,
                DefaultUserWif,
                BuildParameters()) ?? UInt160.Zero;
            }
            public static Task<UInt160> GetStateContractHashAsync()
            => ExecuteContractWithResultAsync<UInt160>(ContractHash, nameof(GetStateContractHash), TestNet, true, DefaultUserWif, BuildParameters())!;

            public static void SetStateContractHash(UInt160 newContract)
            {
                ExecuteContractWithoutResult(ContractHash,
                nameof(SetStateContractHash),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(newContract));
            }
            public static Task SetStateContractHashAsync(UInt160 newContract)
            => ExecuteContractWithoutResultAsync(ContractHash, nameof(SetStateContractHash), TestNet, TestInvoke, DefaultUserWif, BuildParameters(newContract));

            public static void OverrideStateContract(UInt160 newContract)
            {
                ExecuteContractWithoutResult(ContractHash,
                nameof(OverrideStateContract),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(newContract));
            }
            public static Task OverrideStateContractAsync(UInt160 newContract)
            => ExecuteContractWithoutResultAsync(ContractHash, nameof(OverrideStateContract), TestNet, TestInvoke, DefaultUserWif, BuildParameters(newContract));

            // Moderator
            public static UInt160 GetModeratorContractHash()
            {
                return ExecuteContractWithResult<UInt160>(ContractHash,
                nameof(GetModeratorContractHash),
                TestNet,
                true,
                DefaultUserWif,
                BuildParameters()) ?? UInt160.Zero;
            }
            public static Task<UInt160> GetModeratorContractHashAsync()
            => ExecuteContractWithResultAsync<UInt160>(ContractHash, nameof(GetModeratorContractHash), TestNet, true, DefaultUserWif, BuildParameters())!;

            public static void SetModeratorContractHash(UInt160 newContract)
            {
                ExecuteContractWithoutResult(ContractHash,
                nameof(SetModeratorContractHash),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(newContract));
            }
            public static Task SetModeratorContractHashAsync(UInt160 newContract)
            => ExecuteContractWithoutResultAsync(ContractHash, nameof(SetModeratorContractHash), TestNet, TestInvoke, DefaultUserWif, BuildParameters(newContract));

            public static void OverrideModeratorContract(UInt160 newContract)
            {
                ExecuteContractWithoutResult(ContractHash,
                nameof(OverrideModeratorContract),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(newContract));
            }
            public static Task OverrideModeratorContractAsync(UInt160 newContract)
            => ExecuteContractWithoutResultAsync(ContractHash, nameof(OverrideModeratorContract), TestNet, TestInvoke, DefaultUserWif, BuildParameters(newContract));

            // StorageLogic
            public static UInt160 GetLogicContractHash()
            {
                return ExecuteContractWithResult<UInt160>(ContractHash,
                nameof(GetLogicContractHash),
                TestNet,
                true,
                DefaultUserWif,
                BuildParameters()) ?? UInt160.Zero;
            }
            public static Task<UInt160> GetLogicContractHashAsync()
            => ExecuteContractWithResultAsync<UInt160>(ContractHash, nameof(GetLogicContractHash), TestNet, true, DefaultUserWif, BuildParameters())!;

            public static void SetStorageLogicContractHash(UInt160 newContract)
            {
                ExecuteContractWithoutResult(ContractHash,
                nameof(SetStorageLogicContractHash),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(newContract));
            }
            public static Task SetStorageLogicContractHashAsync(UInt160 newContract)
            => ExecuteContractWithoutResultAsync(ContractHash, nameof(SetStorageLogicContractHash), TestNet, TestInvoke, DefaultUserWif, BuildParameters(newContract));

            public static void OverrideStorageLogicContract(UInt160 newContract)
            {
                ExecuteContractWithoutResult(ContractHash,
                nameof(OverrideStorageLogicContract),
                TestNet,
                TestInvoke,
                DefaultUserWif,
                BuildParameters(newContract));
            }
            public static Task OverrideStorageLogicContractAsync(UInt160 newContract)
            => ExecuteContractWithoutResultAsync(ContractHash, nameof(OverrideStorageLogicContract), TestNet, TestInvoke, DefaultUserWif, BuildParameters(newContract));
        }
    }
}