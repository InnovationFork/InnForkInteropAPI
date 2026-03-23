using InnFork.NeoN3;

using System;
using System.Numerics;
using InnFork.Blockchain.NEO3;
using Neo;
using Neo.SmartContract;

using InnFork.NeoN3.Enums;
using Neo.VM.Types;
using System.Threading.Tasks;


namespace InnForkInteropAPI.BlockChain.NeoN3.SC_Wrappers
{

    public partial class IFPlatform
    {
        public partial class SCPlatform_Logic2
        {

            public static UInt160 ContractHash = UInt160.Parse("0xd769a0e844a2222720a950a6f84b062ac064bd99");
            public static bool TestNet = true;
            public static bool TestInvoke = false;
            public static string? DefaultUserWif { get; set; } = "";




            public static bool analyzeAccountConnections(string projectId, UInt160 voterAddress)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(analyzeAccountConnections),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, voterAddress));
            }
            public static Task<bool> analyzeAccountConnectionsAsync(string projectId, UInt160 voterAddress)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(analyzeAccountConnections), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, voterAddress));


            public static bool analyzeVotingFrequency(string projectId, UInt160 voterAddress, ulong currentVoteTime)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(analyzeVotingFrequency),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, voterAddress, currentVoteTime));
            }
            public static Task<bool> analyzeVotingFrequencyAsync(string projectId, UInt160 voterAddress, ulong currentVoteTime)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(analyzeVotingFrequency), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, voterAddress, currentVoteTime));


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


            public static void applyFraudPenalties(string projectId, UInt160 voterAddress)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(applyFraudPenalties),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, voterAddress));
            }
            public static Task applyFraudPenaltiesAsync(string projectId, UInt160 voterAddress)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(applyFraudPenalties), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, voterAddress));


            public static void applyGradedFraudPenalties(string projectId, UInt160 voterAddress, FraudType fraudType)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(applyGradedFraudPenalties),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, voterAddress, fraudType));
            }
            public static Task applyGradedFraudPenaltiesAsync(string projectId, UInt160 voterAddress, FraudType fraudType)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(applyGradedFraudPenalties), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, voterAddress, fraudType));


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


            public static bool checkIdenticalVotingPatterns(string projectId, UInt160 voterAddress)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(checkIdenticalVotingPatterns),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, voterAddress));
            }
            public static Task<bool> checkIdenticalVotingPatternsAsync(string projectId, UInt160 voterAddress)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(checkIdenticalVotingPatterns), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, voterAddress));


            public static bool detectBalanceManipulationFraud(string projectId, UInt160 voterAddress)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(detectBalanceManipulationFraud),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, voterAddress));
            }
            public static Task<bool> detectBalanceManipulationFraudAsync(string projectId, UInt160 voterAddress)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(detectBalanceManipulationFraud), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, voterAddress));


            public static bool detectCircularTransactions(string projectId, UInt160 voterAddress, BackerAccount backerAccount)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(detectCircularTransactions),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, voterAddress, backerAccount));
            }
            public static Task<bool> detectCircularTransactionsAsync(string projectId, UInt160 voterAddress, BackerAccount backerAccount)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(detectCircularTransactions), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, voterAddress, backerAccount));


            public static bool detectCollusionPattern(string projectId, UInt160 voterAddress)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(detectCollusionPattern),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, voterAddress));
            }
            public static Task<bool> detectCollusionPatternAsync(string projectId, UInt160 voterAddress)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(detectCollusionPattern), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, voterAddress));


            public static bool detectRapidVotingPattern(string projectId, UInt160 voterAddress)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(detectRapidVotingPattern),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, voterAddress));
            }
            public static Task<bool> detectRapidVotingPatternAsync(string projectId, UInt160 voterAddress)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(detectRapidVotingPattern), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, voterAddress));


            public static bool detectSybilAttack(string projectId, UInt160 voterAddress)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(detectSybilAttack),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, voterAddress));
            }
            public static Task<bool> detectSybilAttackAsync(string projectId, UInt160 voterAddress)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(detectSybilAttack), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, voterAddress));


            public static bool detectTemporalVotingAnomalies(string projectId, UInt160 voterAddress)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(detectTemporalVotingAnomalies),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, voterAddress));
            }
            public static Task<bool> detectTemporalVotingAnomaliesAsync(string projectId, UInt160 voterAddress)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(detectTemporalVotingAnomalies), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, voterAddress));


            public static bool detectUniformVotingIntervals(string projectId, UInt160 voterAddress)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(detectUniformVotingIntervals),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, voterAddress));
            }
            public static Task<bool> detectUniformVotingIntervalsAsync(string projectId, UInt160 voterAddress)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(detectUniformVotingIntervals), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, voterAddress));


            public static bool detectVoteSwitchingFraud(string projectId, UInt160 voterAddress, string votingType)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(detectVoteSwitchingFraud),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, voterAddress, votingType));
            }
            public static Task<bool> detectVoteSwitchingFraudAsync(string projectId, UInt160 voterAddress, string votingType)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(detectVoteSwitchingFraud), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, voterAddress, votingType));


            public static bool detectVotingFraud(UInt160 voterAddress, string projectId, string votingType)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(detectVotingFraud),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(voterAddress, projectId, votingType));
            }
            public static Task<bool> detectVotingFraudAsync(UInt160 voterAddress, string projectId, string votingType)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(detectVotingFraud), TestNet, TestInvoke, DefaultUserWif, BuildParameters(voterAddress, projectId, votingType));


            public static void distributeConsentedFunds(string projectId, UInt160 manufacturer)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(distributeConsentedFunds),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, manufacturer));
            }
            public static Task distributeConsentedFundsAsync(string projectId, UInt160 manufacturer)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(distributeConsentedFunds), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, manufacturer));


            public static void distributeManufacturerProfit(string projectId, UInt160 manufacturerAddress, BigInteger profitAmount)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(distributeManufacturerProfit),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, manufacturerAddress, profitAmount));
            }
            public static Task distributeManufacturerProfitAsync(string projectId, UInt160 manufacturerAddress, BigInteger profitAmount)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(distributeManufacturerProfit), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, manufacturerAddress, profitAmount));


            public static bool getBackerAutoConsent_ToUsePrizeFundToMilestoneFunding(string projectId, UInt160 backer)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(getBackerAutoConsent_ToUsePrizeFundToMilestoneFunding),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, backer));
            }
            public static Task<bool> getBackerAutoConsent_ToUsePrizeFundToMilestoneFundingAsync(string projectId, UInt160 backer)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(getBackerAutoConsent_ToUsePrizeFundToMilestoneFunding), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, backer));


            public static BigInteger getBackerPrizeFundDonation(string projectId, UInt160 backer)
            {
                return ExecuteContractWithResult<BigInteger>(ContractHash,
                                                         nameof(getBackerPrizeFundDonation),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, backer));
            }
            public static Task<BigInteger> getBackerPrizeFundDonationAsync(string projectId, UInt160 backer)
 => ExecuteContractWithResultAsync<BigInteger>(ContractHash, nameof(getBackerPrizeFundDonation), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, backer));


            public static BigInteger getBackerReservedAmountForManufacturer(string projectId, UInt160 backer, UInt160 manufacturerCandidate)
            {
                return ExecuteContractWithResult<BigInteger>(ContractHash,
                                                         nameof(getBackerReservedAmountForManufacturer),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, backer, manufacturerCandidate));
            }
            public static Task<BigInteger> getBackerReservedAmountForManufacturerAsync(string projectId, UInt160 backer, UInt160 manufacturerCandidate)
 => ExecuteContractWithResultAsync<BigInteger>(ContractHash, nameof(getBackerReservedAmountForManufacturer), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, backer, manufacturerCandidate));



            public static ProjectAccount getProjectAccount(string projectId)
            {
                return ExecuteContractWithResult<ProjectAccount>(ContractHash,
                                                         nameof(getProjectAccount),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId)) ?? new ProjectAccount();
            }
            public static async Task<ProjectAccount> getProjectAccountAsync(string projectId)
 => await ExecuteContractWithResultAsync<ProjectAccount>(ContractHash, nameof(getProjectAccount), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId)) ?? new ProjectAccount();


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


            public static bool isBackerDonatedToPrizeFund(string projectId, UInt160 backer)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(isBackerDonatedToPrizeFund),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId, backer));
            }
            public static Task<bool> isBackerDonatedToPrizeFundAsync(string projectId, UInt160 backer)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(isBackerDonatedToPrizeFund), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, backer));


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


            public static bool isProjectOpen(string projectId)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(isProjectOpen),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId));
            }
            public static Task<bool> isProjectOpenAsync(string projectId)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(isProjectOpen), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId));


            public static void moneyBackFromProjectToBackerAccount(string projectId, UInt160 backerAddress, BigInteger amount)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(moneyBackFromProjectToBackerAccount),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, backerAddress, amount));
            }
            public static Task moneyBackFromProjectToBackerAccountAsync(string projectId, UInt160 backerAddress, BigInteger amount)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(moneyBackFromProjectToBackerAccount), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, backerAddress, amount));


            public static void processBackerPrizeFundDonation(string projectId, UInt160 backerAddress, BigInteger amount)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(processBackerPrizeFundDonation),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, backerAddress, amount));
            }
            public static Task processBackerPrizeFundDonationAsync(string projectId, UInt160 backerAddress, BigInteger amount)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(processBackerPrizeFundDonation), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, backerAddress, amount));


            public static void proposeProfitShare(string projectId, UInt160 investorAddress, UInt160 manufacturerAddress, BigInteger profitSharePercentage)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(proposeProfitShare),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, investorAddress, manufacturerAddress, profitSharePercentage));
            }
            public static Task proposeProfitShareAsync(string projectId, UInt160 investorAddress, UInt160 manufacturerAddress, BigInteger profitSharePercentage)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(proposeProfitShare), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, investorAddress, manufacturerAddress, profitSharePercentage));



            public static void setBackerAutoConsent_ToUsePrizeFundToMilestoneFunding(string projectId, UInt160 backer, bool consent)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(setBackerAutoConsent_ToUsePrizeFundToMilestoneFunding),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, backer, consent));
            }
            public static Task setBackerAutoConsent_ToUsePrizeFundToMilestoneFundingAsync(string projectId, UInt160 backer, bool consent)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(setBackerAutoConsent_ToUsePrizeFundToMilestoneFunding), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, backer, consent));


            public static void setManufacturerMinInvestment(string projectId, UInt160 manufacturerId, BigInteger amount)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(setManufacturerMinInvestment),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId, manufacturerId, amount));
            }
            public static Task setManufacturerMinInvestmentAsync(string projectId, UInt160 manufacturerId, BigInteger amount)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(setManufacturerMinInvestment), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, manufacturerId, amount));


            public static bool validateVotingIntegrity(string projectId)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(validateVotingIntegrity),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId));
            }
            public static Task<bool> validateVotingIntegrityAsync(string projectId)
             => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(validateVotingIntegrity), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId));



            // Dependencies: State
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

            public static void OverrideStateContract(UInt160 newHash)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(OverrideStateContract),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(newHash));
            }
            public static Task OverrideStateContractAsync(UInt160 newHash)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(OverrideStateContract), TestNet, TestInvoke, DefaultUserWif, BuildParameters(newHash));

            // Dependencies: Moderator (AI)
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

            // Dependencies: StorageLogic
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