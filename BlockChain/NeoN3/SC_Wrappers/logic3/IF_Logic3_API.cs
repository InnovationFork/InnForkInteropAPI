using InnFork.NeoN3;

using System;
using System.Numerics;
using InnFork.Blockchain.NEO3;
using Neo;
using Neo.SmartContract;
using Neo.VM;

using InnFork.NeoN3.Enums;
using Neo.VM.Types;
using System.Threading.Tasks;

namespace InnForkInteropAPI.BlockChain.NeoN3.SC_Wrappers
{
    public partial class IFPlatform
    {

        public partial class SCPlatform_Logic3
        {

            public static UInt160 ContractHash = UInt160.Parse("0x947b18857d4eb8a0b7fa304b18f5a874053e612e");
            public static bool TestNet = true;
            public static bool TestInvoke = false;
            public static string? DefaultUserWif { get; set; } = "";



            public static void addConditionalVotingRule(string projectId, string ruleId, BigInteger threshold)
            {

                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(addConditionalVotingRule),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, ruleId, threshold));
            }
            public static Task addConditionalVotingRuleAsync(string projectId, string ruleId, BigInteger threshold)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(addConditionalVotingRule), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, ruleId, threshold));


            public static BigInteger calculateVoteWeight(string projectId, UInt160 voterAddress, string voteId)
            {
                return ExecuteContractWithResult<BigInteger>(ContractHash,
                                                         nameof(calculateVoteWeight),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, voterAddress, voteId));
            }
            public static Task<BigInteger> calculateVoteWeightAsync(string projectId, UInt160 voterAddress, string voteId)
 => ExecuteContractWithResultAsync<BigInteger>(ContractHash, nameof(calculateVoteWeight), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, voterAddress, voteId));


            public static bool checkConditionalVotingStatus(string projectId, string ruleId)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(checkConditionalVotingStatus),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, ruleId));
            }
            public static Task<bool> checkConditionalVotingStatusAsync(string projectId, string ruleId)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(checkConditionalVotingStatus), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, ruleId));


            public static string createBlockedFundsKey(UInt160 backerAddress, BanReason reason)
            {
                return ExecuteContractWithResult<string>(ContractHash,
                                                         nameof(createBlockedFundsKey),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(backerAddress, reason)) ?? string.Empty;
            }
            public static async Task<string> createBlockedFundsKeyAsync(UInt160 backerAddress, BanReason reason)
 => await ExecuteContractWithResultAsync<string>(ContractHash, nameof(createBlockedFundsKey), TestNet, TestInvoke, DefaultUserWif, BuildParameters(backerAddress, reason)) ?? string.Empty;


            public static string createDispute(string projectId, UInt160 initiator, DisputeType disputeType, string description, UInt160 manufacturerInvolved = null, byte milestoneStepInvolved = 0)
            {
                return ExecuteContractWithResult<string>(ContractHash,
                                                         nameof(createDispute),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, initiator, disputeType, description, manufacturerInvolved, milestoneStepInvolved)) ?? string.Empty;
            }
            public static async Task<string> createDisputeAsync(string projectId, UInt160 initiator, DisputeType disputeType, string description, UInt160 manufacturerInvolved = null, byte milestoneStepInvolved = 0)
 => await ExecuteContractWithResultAsync<string>(ContractHash, nameof(createDispute), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, initiator, disputeType, description, manufacturerInvolved, milestoneStepInvolved)) ?? string.Empty;


            public static void createMilestoneDispute(UInt160 initiatorAddress, string projectId, UInt160 manufacturerAddress, byte stepNumber, string disputeReason)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(createMilestoneDispute),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(initiatorAddress, projectId, manufacturerAddress, stepNumber, disputeReason));
            }
            public static Task createMilestoneDisputeAsync(UInt160 initiatorAddress, string projectId, UInt160 manufacturerAddress, byte stepNumber, string disputeReason)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(createMilestoneDispute), TestNet, TestInvoke, DefaultUserWif, BuildParameters(initiatorAddress, projectId, manufacturerAddress, stepNumber, disputeReason));


            public static void distributeTokenRewards(string projectId, UInt160 backerAddress, BigInteger tokenAmount)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(distributeTokenRewards),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, backerAddress, tokenAmount));
            }
            public static Task distributeTokenRewardsAsync(string projectId, UInt160 backerAddress, BigInteger tokenAmount)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(distributeTokenRewards), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, backerAddress, tokenAmount));


            public static Dictionary<string, BigInteger> getMilestonePerformanceAnalytics(string projectId, UInt160 manufacturerAddress)
            {
                return ExecuteContractWithResult<Dictionary<string, BigInteger>>(ContractHash,
                                                                         nameof(getMilestonePerformanceAnalytics),
                                                                         TestNet,
                                                                         TestInvoke,
                                                                         DefaultUserWif,
                                                                         BuildParameters(projectId, manufacturerAddress));
            }
            public static Task<Dictionary<string, BigInteger>> getMilestonePerformanceAnalyticsAsync(string projectId, UInt160 manufacturerAddress)
 => ExecuteContractWithResultAsync<Dictionary<string, BigInteger>>(ContractHash, nameof(getMilestonePerformanceAnalytics), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, manufacturerAddress));


            public static BigInteger getParticipationTrend(string projectId, ulong startTimestamp, ulong endTimestamp)
            {
                return ExecuteContractWithResult<BigInteger>(ContractHash,
                                                         nameof(getParticipationTrend),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, startTimestamp, endTimestamp));
            }
            public static Task<BigInteger> getParticipationTrendAsync(string projectId, ulong startTimestamp, ulong endTimestamp)
 => ExecuteContractWithResultAsync<BigInteger>(ContractHash, nameof(getParticipationTrend), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, startTimestamp, endTimestamp));


            public static Dictionary<string, BigInteger> getProjectAnalytics(string projectId)
            {
                return ExecuteContractWithResult<Dictionary<string, BigInteger>>(ContractHash,
                                                                         nameof(getProjectAnalytics),
                                                                         TestNet,
                                                                         TestInvoke,
                                                                         DefaultUserWif,
                                                                         BuildParameters(projectId));
            }
            public static Task<Dictionary<string, BigInteger>> getProjectAnalyticsAsync(string projectId)
 => ExecuteContractWithResultAsync<Dictionary<string, BigInteger>>(ContractHash, nameof(getProjectAnalytics), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId));

            public static bool isValidStatusTransition(DisputeStatus current, DisputeStatus next)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(isValidStatusTransition),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(current, next));
            }
            public static Task<bool> isValidStatusTransitionAsync(DisputeStatus current, DisputeStatus next)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(isValidStatusTransition), TestNet, TestInvoke, DefaultUserWif, BuildParameters(current, next));


            public static void resolveDispute(string projectId, string disputeId, DisputeStatus newStatus, string resolutionNote)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(resolveDispute),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, disputeId, newStatus, resolutionNote));
            }
            public static Task resolveDisputeAsync(string projectId, string disputeId, DisputeStatus newStatus, string resolutionNote)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(resolveDispute), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, disputeId, newStatus, resolutionNote));



            public static void setRewardTokenContract(string projectId, UInt160 tokenContractAddress)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(setRewardTokenContract),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, tokenContractAddress));
            }
            public static Task setRewardTokenContractAsync(string projectId, UInt160 tokenContractAddress)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(setRewardTokenContract), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, tokenContractAddress));

            public static void updateDailyParticipation(string projectId, ulong timestamp, BigInteger participantsCount)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(updateDailyParticipation),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, timestamp, participantsCount));
            }
            public static Task updateDailyParticipationAsync(string projectId, ulong timestamp, BigInteger participantsCount)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(updateDailyParticipation), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, timestamp, participantsCount));


            public static void voteForTransferProjectManagementToInnFork(string projectId, UInt160 backer, bool votingFor)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(voteForTransferProjectManagementToInnFork),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, backer, votingFor));
            }
            public static Task voteForTransferProjectManagementToInnForkAsync(string projectId, UInt160 backer, bool votingFor)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(voteForTransferProjectManagementToInnFork), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, backer, votingFor));


            public static void voteFundraisingCompletion(string projectId, UInt160 backer, BackerVotesEnum vote)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(voteFundraisingCompletion),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, backer, vote));
            }
            public static Task voteFundraisingCompletionAsync(string projectId, UInt160 backer, BackerVotesEnum vote)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(voteFundraisingCompletion), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, backer, vote));


            public static void voteIncreaseProjectBudget(string projectId, UInt160 backer, BackerVotesEnum vote)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(voteIncreaseProjectBudget),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, backer, vote));
            }
            public static Task voteIncreaseProjectBudgetAsync(string projectId, UInt160 backer, BackerVotesEnum vote)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(voteIncreaseProjectBudget), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, backer, vote));


            public static void votePauseResume(string projectId, UInt160 backer, BackerVotesEnum vote)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(votePauseResume),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, backer, vote));
            }
            public static Task votePauseResumeAsync(string projectId, UInt160 backer, BackerVotesEnum vote)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(votePauseResume), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, backer, vote));


            public static void voteSuccessfulClosure(string projectId, UInt160 backer, BackerVotesEnum vote)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(voteSuccessfulClosure),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, backer, vote));
            }
            public static Task voteSuccessfulClosureAsync(string projectId, UInt160 backer, BackerVotesEnum vote)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(voteSuccessfulClosure), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, backer, vote));


            public static void voteTerminationWithRefund(string projectId, UInt160 backer, BackerVotesEnum vote)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(voteTerminationWithRefund),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, backer, vote));
            }
            public static Task voteTerminationWithRefundAsync(string projectId, UInt160 backer, BackerVotesEnum vote)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(voteTerminationWithRefund), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, backer, vote));




            public static void applyBackerBanSanctions(string projectId, UInt160 backerAddress, BanReason reason)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(applyBackerBanSanctions),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, backerAddress, reason));
            }
            public static Task applyBackerBanSanctionsAsync(string projectId, UInt160 backerAddress, BanReason reason)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(applyBackerBanSanctions), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, backerAddress, reason));

            public static void banBacker(string projectId, UInt160 backerAddress, BanReason reason)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(banBacker),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, backerAddress, reason));
            }
            public static Task banBackerAsync(string projectId, UInt160 backerAddress, BanReason reason)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(banBacker), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, backerAddress, reason));

            public static void blockBackerFinance(string projectId, UInt160 backerAddress, BanReason banReason, BigInteger amountToBlock)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(blockBackerFinance),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, backerAddress, banReason, amountToBlock));
            }
            public static Task blockBackerFinanceAsync(string projectId, UInt160 backerAddress, BanReason banReason, BigInteger amountToBlock)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(blockBackerFinance), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, backerAddress, banReason, amountToBlock));


            public static BigInteger getRiskScoreForBanReason(BanReason reason)
            {

                return ExecuteContractWithResult<BigInteger>(ContractHash,
                                                         nameof(getRiskScoreForBanReason),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(reason));
            }
            public static Task<BigInteger> getRiskScoreForBanReasonAsync(BanReason reason)
 => ExecuteContractWithResultAsync<BigInteger>(ContractHash, nameof(getRiskScoreForBanReason), TestNet, TestInvoke, DefaultUserWif, BuildParameters(reason));


            public static bool isParticipantBanned(string projectId, UInt160 participantAddress)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                            nameof(isParticipantBanned),
                                                            TestNet,
                                                            TestInvoke,
                                                            DefaultUserWif,
                                                            BuildParameters(projectId, participantAddress));
            }
            public static Task<bool> isParticipantBannedAsync(string projectId, UInt160 participantAddress)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(isParticipantBanned), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, participantAddress));


            // State dependency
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

            // Moderator dependency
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

            // StorageLogic dependency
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