using InnFork.NeoN3;
using System.Numerics;
using Neo;
using InnFork.NeoN3.Enums;
using System.Threading.Tasks;

namespace InnForkInteropAPI.BlockChain.NeoN3.SC_Wrappers
{




    public partial class IFPlatform
    {




        public partial class SCPlatform_Logic4
        {

            public static UInt160 ContractHash = UInt160.Parse("0x74aaf03ddd6535d250169d95a568d01ab12d7118");
            public static bool TestNet = true;
            public static bool TestInvoke = false;
            public static string? DefaultUserWif { get; set; } = "";

            public static void allocateFunds(string projectId, UInt160 backer, byte prizeFundPartAllocation)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(allocateFunds),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, backer, prizeFundPartAllocation));
            }
            public static Task allocateFundsAsync(string projectId, UInt160 backer, byte prizeFundPartAllocation)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(allocateFunds), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, backer, prizeFundPartAllocation));


            public static void archiveProject(string projectId)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(archiveProject),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId));
            }
            public static Task archiveProjectAsync(string projectId)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(archiveProject), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId));


            public static byte calculateReliabilityTier(string projectId, UInt160 manufacturer)
            {
                return ExecuteContractWithResult<byte>(ContractHash,
                                                         nameof(calculateReliabilityTier),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, manufacturer));
            }
            public static Task<byte> calculateReliabilityTierAsync(string projectId, UInt160 manufacturer)
 => ExecuteContractWithResultAsync<byte>(ContractHash, nameof(calculateReliabilityTier), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, manufacturer));


            public static void calculateWinners(UInt160 FromAddress)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(calculateWinners),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(FromAddress));
            }
            public static Task calculateWinnersAsync(UInt160 FromAddress)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(calculateWinners), TestNet, TestInvoke, DefaultUserWif, BuildParameters(FromAddress));


            public static bool canSelectWinner(string projectId)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(canSelectWinner),
                                                         TestNet,
                                                         true,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId));
            }
            public static Task<bool> canSelectWinnerAsync(string projectId)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(canSelectWinner), TestNet, true, DefaultUserWif, BuildParameters(projectId));


            public static bool canWithdrawFromProject(string projectId, UInt160 backer)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(canWithdrawFromProject),
                                                         TestNet,
                                                         true,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, backer));
            }
            public static Task<bool> canWithdrawFromProjectAsync(string projectId, UInt160 backer)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(canWithdrawFromProject), TestNet, true, DefaultUserWif, BuildParameters(projectId, backer));


            public static void ClearMilestoneFraudFlags(string projectId, UInt160 ManufacturerCandidate, byte StepNumber)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(ClearMilestoneFraudFlags),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, ManufacturerCandidate, StepNumber));
            }
            public static Task ClearMilestoneFraudFlagsAsync(string projectId, UInt160 ManufacturerCandidate, byte StepNumber)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(ClearMilestoneFraudFlags), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, ManufacturerCandidate, StepNumber));


            public static void ClearMilestoneTemplateParams(string projectId, string templateId)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(ClearMilestoneTemplateParams),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, templateId));
            }
            public static Task ClearMilestoneTemplateParamsAsync(string projectId, string templateId)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(ClearMilestoneTemplateParams), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, templateId));


            public static void ClearMilestoneVotes(string projectId, UInt160 ManufacturerCandidate, byte StepNumber)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(ClearMilestoneVotes),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, ManufacturerCandidate, StepNumber));
            }
            public static Task ClearMilestoneVotesAsync(string projectId, UInt160 ManufacturerCandidate, byte StepNumber)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(ClearMilestoneVotes), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, ManufacturerCandidate, StepNumber));


            public static void collectFeeForProjectAuthor(string projectId, UInt160 ProjectCreatorAddressParam)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(collectFeeForProjectAuthor),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, ProjectCreatorAddressParam));
            }
            public static Task collectFeeForProjectAuthorAsync(string projectId, UInt160 ProjectCreatorAddressParam)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(collectFeeForProjectAuthor), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, ProjectCreatorAddressParam));


            public static void configureVotingSystem(string projectId, BigInteger minRequiredParticipationPercent, BigInteger minApprovalPercent)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(configureVotingSystem),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, minRequiredParticipationPercent, minApprovalPercent));
            }
            public static Task configureVotingSystemAsync(string projectId, BigInteger minRequiredParticipationPercent, BigInteger minApprovalPercent)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(configureVotingSystem), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, minRequiredParticipationPercent, minApprovalPercent));


            public static void distributeReferralReward(string projectId, UInt160 referrerAddress, BigInteger amount)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(distributeReferralReward),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, referrerAddress, amount));
            }
            public static Task distributeReferralRewardAsync(string projectId, UInt160 referrerAddress, BigInteger amount)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(distributeReferralReward), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, referrerAddress, amount));


            public static void finalizeWinnerSelectionVoting(string projectId)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(finalizeWinnerSelectionVoting),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId));
            }
            public static Task finalizeWinnerSelectionVotingAsync(string projectId)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(finalizeWinnerSelectionVoting), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId));


            public static UInt160 getFinalDelegateForVoting(string projectId, Dictionary<UInt160, UInt160> delegationMap, UInt160 backerAddress)
            {
                return ExecuteContractWithResult<UInt160>(ContractHash,
                                                         nameof(getFinalDelegateForVoting),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, delegationMap, backerAddress)) ?? UInt160.Zero;
            }
            public static async Task<UInt160> getFinalDelegateForVotingAsync(string projectId, Dictionary<UInt160, UInt160> delegationMap, UInt160 backerAddress)
 => await ExecuteContractWithResultAsync<UInt160>(ContractHash, nameof(getFinalDelegateForVoting), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, delegationMap, backerAddress)) ?? UInt160.Zero;


            public static BackerVotesEnum GetMilestoneBackerVote(string projectId, UInt160 ManufacturerCandidate, UInt160 backer, byte StepNumber)
            {
                return ExecuteContractWithResult<BackerVotesEnum>(ContractHash,
                                                         nameof(GetMilestoneBackerVote),
                                                         TestNet,
                                                         true,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, ManufacturerCandidate, backer, StepNumber));
            }
            public static Task<BackerVotesEnum> GetMilestoneBackerVoteAsync(string projectId, UInt160 ManufacturerCandidate, UInt160 backer, byte StepNumber)
 => ExecuteContractWithResultAsync<BackerVotesEnum>(ContractHash, nameof(GetMilestoneBackerVote), TestNet, true, DefaultUserWif, BuildParameters(projectId, ManufacturerCandidate, backer, StepNumber));


            public static bool GetMilestoneFraudFlag(string projectId, UInt160 ManufacturerCandidate, UInt160 backer, byte StepNumber)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(GetMilestoneFraudFlag),
                                                         TestNet,
                                                         true,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, ManufacturerCandidate, backer, StepNumber));
            }
            public static Task<bool> GetMilestoneFraudFlagAsync(string projectId, UInt160 ManufacturerCandidate, UInt160 backer, byte StepNumber)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(GetMilestoneFraudFlag), TestNet, true, DefaultUserWif, BuildParameters(projectId, ManufacturerCandidate, backer, StepNumber));


            public static string GetMilestoneTemplateParam(string projectId, string templateId, string key)
            {
                return ExecuteContractWithResult<string>(ContractHash,
                                                         nameof(GetMilestoneTemplateParam),
                                                         TestNet,
                                                         true,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, templateId, key)) ?? string.Empty;
            }
            public static async Task<string> GetMilestoneTemplateParamAsync(string projectId, string templateId, string key)
 => await ExecuteContractWithResultAsync<string>(ContractHash, nameof(GetMilestoneTemplateParam), TestNet, true, DefaultUserWif, BuildParameters(projectId, templateId, key)) ?? string.Empty;


            public static ProjectAccount getProjectAccount(string projectId)
            {
                return ExecuteContractWithResult<ProjectAccount>(ContractHash,
                                                         nameof(getProjectAccount),
                                                         TestNet,
                                                         true,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId)) ?? new ProjectAccount();
            }
            public static async Task<ProjectAccount> getProjectAccountAsync(string projectId)
 => await ExecuteContractWithResultAsync<ProjectAccount>(ContractHash, nameof(getProjectAccount), TestNet, true, DefaultUserWif, BuildParameters(projectId)) ?? new ProjectAccount();


            public static bool isFundingGoalReached(string projectId)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(isFundingGoalReached),
                                                         TestNet,
                                                         true,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId));
            }
            public static Task<bool> isFundingGoalReachedAsync(string projectId)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(isFundingGoalReached), TestNet, true, DefaultUserWif, BuildParameters(projectId));


            public static bool isManufacturerCandidateRegistered(string projectId, UInt160 manufacturerId)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(isManufacturerCandidateRegistered),
                                                         TestNet,
                                                         true,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, manufacturerId));
            }
            public static Task<bool> isManufacturerCandidateRegisteredAsync(string projectId, UInt160 manufacturerId)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(isManufacturerCandidateRegistered), TestNet, true, DefaultUserWif, BuildParameters(projectId, manufacturerId));


            public static void paymentPrizeFundToManufacturer(string projectId, UInt160 winnerAddress)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(paymentPrizeFundToManufacturer),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, winnerAddress));
            }
            public static Task paymentPrizeFundToManufacturerAsync(string projectId, UInt160 winnerAddress)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(paymentPrizeFundToManufacturer), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, winnerAddress));


            public static void processProjectsWinner(string projectId, UInt160 FromAddress)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(processProjectsWinner),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, FromAddress));
            }
            public static Task processProjectsWinnerAsync(string projectId, UInt160 FromAddress)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(processProjectsWinner), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, FromAddress));


            public static void registerReferrer(string projectId, UInt160 backerAddress, UInt160 referrerAddress)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(registerReferrer),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, backerAddress, referrerAddress));
            }
            public static Task registerReferrerAsync(string projectId, UInt160 backerAddress, UInt160 referrerAddress)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(registerReferrer), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, backerAddress, referrerAddress));


            public static void RemoveMilestoneBackerVote(string projectId, UInt160 ManufacturerCandidate, UInt160 backer, byte StepNumber)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(RemoveMilestoneBackerVote),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, ManufacturerCandidate, backer, StepNumber));
            }
            public static Task RemoveMilestoneBackerVoteAsync(string projectId, UInt160 ManufacturerCandidate, UInt160 backer, byte StepNumber)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(RemoveMilestoneBackerVote), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, ManufacturerCandidate, backer, StepNumber));


            public static void RemoveMilestoneTemplateParam(string projectId, string templateId, string key)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(RemoveMilestoneTemplateParam),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, templateId, key));
            }
            public static Task RemoveMilestoneTemplateParamAsync(string projectId, string templateId, string key)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(RemoveMilestoneTemplateParam), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, templateId, key));


            public static void reserveBackerFundsForManufacturer(string projectId, UInt160 backer, UInt160 manufacturer, BigInteger amount)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(reserveBackerFundsForManufacturer),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, backer, manufacturer, amount));
            }
            public static Task reserveBackerFundsForManufacturerAsync(string projectId, UInt160 backer, UInt160 manufacturer, BigInteger amount)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(reserveBackerFundsForManufacturer), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, backer, manufacturer, amount));


            public static void safeRefundAllDonations(string projectId)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(safeRefundAllDonations),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId));
            }
            public static Task safeRefundAllDonationsAsync(string projectId)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(safeRefundAllDonations), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId));


            public static UInt160 selectWinnerManufacturer(string projectId)
            {
                return ExecuteContractWithResult<UInt160>(ContractHash,
                                                         nameof(selectWinnerManufacturer),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId)) ?? UInt160.Zero;
            }
            public static async Task<UInt160> selectWinnerManufacturerAsync(string projectId)
 => await ExecuteContractWithResultAsync<UInt160>(ContractHash, nameof(selectWinnerManufacturer), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId)) ?? UInt160.Zero;


            public static void sendDeadlineNotifications(string projectId, int voteType)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(sendDeadlineNotifications),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, voteType));
            }
            public static Task sendDeadlineNotificationsAsync(string projectId, int voteType)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(sendDeadlineNotifications), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, voteType));


            public static void setBillingProductBuyContractCallbackAddressOwner(string projectId, UInt160 manufacturerAddress, UInt160 callbackAddress)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(setBillingProductBuyContractCallbackAddressOwner),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, manufacturerAddress, callbackAddress));
            }
            public static Task setBillingProductBuyContractCallbackAddressOwnerAsync(string projectId, UInt160 manufacturerAddress, UInt160 callbackAddress)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(setBillingProductBuyContractCallbackAddressOwner), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, manufacturerAddress, callbackAddress));


            public static void SetMilestoneBackerVote(string projectId, UInt160 backer, UInt160 ManufacturerCandidate, BackerVotesEnum vote, byte StepNumber)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(SetMilestoneBackerVote),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, backer, ManufacturerCandidate, vote, StepNumber));
            }
            public static Task SetMilestoneBackerVoteAsync(string projectId, UInt160 backer, UInt160 ManufacturerCandidate, BackerVotesEnum vote, byte StepNumber)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(SetMilestoneBackerVote), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, backer, ManufacturerCandidate, vote, StepNumber));


            public static void SetMilestoneFraudFlag(string projectId, UInt160 ManufacturerCandidate, UInt160 backer, bool detected, byte StepNumber)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(SetMilestoneFraudFlag),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, ManufacturerCandidate, backer, detected, StepNumber));
            }
            public static Task SetMilestoneFraudFlagAsync(string projectId, UInt160 ManufacturerCandidate, UInt160 backer, bool detected, byte StepNumber)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(SetMilestoneFraudFlag), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, ManufacturerCandidate, backer, detected, StepNumber));


            public static void SetMilestoneTemplateParam(string projectId, string templateId, string key, string value)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(SetMilestoneTemplateParam),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, templateId, key, value));
            }
            public static Task SetMilestoneTemplateParamAsync(string projectId, string templateId, string key, string value)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(SetMilestoneTemplateParam), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, templateId, key, value));


            public static void setVoterTier(string projectId, string voteId, UInt160 voterAddress, byte tierLevel)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(setVoterTier),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, voteId, voterAddress, tierLevel));
            }
            public static Task setVoterTierAsync(string projectId, string voteId, UInt160 voterAddress, byte tierLevel)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(setVoterTier), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, voteId, voterAddress, tierLevel));


            public static void setVotingReminder(string projectId, int voteType, ulong reminderTimestamp)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(setVotingReminder),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, voteType, reminderTimestamp));
            }
            public static Task setVotingReminderAsync(string projectId, int voteType, ulong reminderTimestamp)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(setVotingReminder), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, voteType, reminderTimestamp));





            public static void updateManufacturerKPI(string projectId, UInt160 manufacturer, BigInteger deliveryScore, BigInteger qualityScore)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(updateManufacturerKPI),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, manufacturer, deliveryScore, qualityScore));
            }
            public static Task updateManufacturerKPIAsync(string projectId, UInt160 manufacturer, BigInteger deliveryScore, BigInteger qualityScore)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(updateManufacturerKPI), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, manufacturer, deliveryScore, qualityScore));


            public static void updateProjectActivityScore(string projectId)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(updateProjectActivityScore),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId));
            }
            public static Task updateProjectActivityScoreAsync(string projectId)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(updateProjectActivityScore), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId));


            public static void updateVotingTimeParameters(string projectId, string votingTypeAsString, ulong newDeadline)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(updateVotingTimeParameters),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, votingTypeAsString, newDeadline));
            }
            public static Task updateVotingTimeParametersAsync(string projectId, string votingTypeAsString, ulong newDeadline)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(updateVotingTimeParameters), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, votingTypeAsString, newDeadline));


            public static void voteLaunchProject(string projectId, UInt160 backer, BackerVotesEnum vote)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(voteLaunchProject),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, backer, vote));
            }
            public static Task voteLaunchProjectAsync(string projectId, UInt160 backer, BackerVotesEnum vote)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(voteLaunchProject), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, backer, vote));


            public void ClearWinnerVoteFraudFlags(string projectId, UInt160 ManufacturerCandidate)
            {
                ExecuteContractWithoutResult(ContractHash,
                                             nameof(ClearWinnerVoteFraudFlags),
                                             TestNet,
                                             TestInvoke,
                                             DefaultUserWif,
                                             BuildParameters(projectId, ManufacturerCandidate));
            }
            public Task ClearWinnerVoteFraudFlagsAsync(string projectId, UInt160 ManufacturerCandidate)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(ClearWinnerVoteFraudFlags), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, ManufacturerCandidate));

            public BackerVotesEnum GetWinnerSelectionVote(string projectId, UInt160 backer, UInt160 ManufacturerCandidate)
            {
                return ExecuteContractWithResult<BackerVotesEnum>(ContractHash,
                                                                  nameof(GetWinnerSelectionVote),
                                                                  TestNet,
                                                                  true,
                                                                  DefaultUserWif,
                                                                  BuildParameters(projectId, backer, ManufacturerCandidate));
            }
            public Task<BackerVotesEnum> GetWinnerSelectionVoteAsync(string projectId, UInt160 backer, UInt160 ManufacturerCandidate)
 => ExecuteContractWithResultAsync<BackerVotesEnum>(ContractHash, nameof(GetWinnerSelectionVote), TestNet, true, DefaultUserWif, BuildParameters(projectId, backer, ManufacturerCandidate));

            public bool GetWinnerVoteFraudFlag(string projectId, UInt160 backer, UInt160 ManufacturerCandidate)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                       nameof(GetWinnerVoteFraudFlag),
                                                       TestNet,
                                                       true,
                                                       DefaultUserWif,
                                                       BuildParameters(projectId, backer, ManufacturerCandidate));
            }
            public Task<bool> GetWinnerVoteFraudFlagAsync(string projectId, UInt160 backer, UInt160 ManufacturerCandidate)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(GetWinnerVoteFraudFlag), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, backer, ManufacturerCandidate));

            public bool IsMilestoneStepCompletedSuccessfully(string projectId, UInt160 ManufacturerCandidate, byte StepNumber)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                       nameof(IsMilestoneStepCompletedSuccessfully),
                                                       TestNet,
                                                       true,
                                                       DefaultUserWif,
                                                       BuildParameters(projectId, ManufacturerCandidate, StepNumber));
            }
            public Task<bool> IsMilestoneStepCompletedSuccessfullyAsync(string projectId, UInt160 ManufacturerCandidate, byte StepNumber)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(IsMilestoneStepCompletedSuccessfully), TestNet, true, DefaultUserWif, BuildParameters(projectId, ManufacturerCandidate, StepNumber));

            public bool isMilestoneStepStillRunning(string projectId, UInt160 ManufacturerCandidate, byte StepNumber)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                       nameof(isMilestoneStepStillRunning),
                                                       TestNet,
                                                       TestInvoke,
                                                       DefaultUserWif,
                                                       BuildParameters(projectId, ManufacturerCandidate, StepNumber));
            }
            public Task<bool> isMilestoneStepStillRunningAsync(string projectId, UInt160 ManufacturerCandidate, byte StepNumber)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(isMilestoneStepStillRunning), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, ManufacturerCandidate, StepNumber));

            public void SetWinnerSelectionVote(string projectId, UInt160 backer, UInt160 ManufacturerCandidate, BackerVotesEnum vote)
            {
                ExecuteContractWithoutResult(ContractHash,
                                             nameof(SetWinnerSelectionVote),
                                             TestNet,
                                             TestInvoke,
                                             DefaultUserWif,
                                             BuildParameters(projectId, backer, ManufacturerCandidate, vote));
            }
            public Task SetWinnerSelectionVoteAsync(string projectId, UInt160 backer, UInt160 ManufacturerCandidate, BackerVotesEnum vote)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(SetWinnerSelectionVote), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, backer, ManufacturerCandidate, vote));

            public void SetWinnerVoteFraudFlag(string projectId, UInt160 backer, UInt160 ManufacturerCandidate, bool detected)
            {
                ExecuteContractWithoutResult(ContractHash,
                                             nameof(SetWinnerVoteFraudFlag),
                                             TestNet,
                                             TestInvoke,
                                             DefaultUserWif,
                                             BuildParameters(projectId, backer, ManufacturerCandidate, detected));
            }
            public Task SetWinnerVoteFraudFlagAsync(string projectId, UInt160 backer, UInt160 ManufacturerCandidate, bool detected)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(SetWinnerVoteFraudFlag), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, backer, ManufacturerCandidate, detected));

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