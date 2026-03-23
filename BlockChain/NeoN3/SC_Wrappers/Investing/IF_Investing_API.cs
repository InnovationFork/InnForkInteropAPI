using System;
using System.Numerics;
using InnFork.Blockchain.NEO3;
using InnFork.NeoN3;
using InnFork.NeoN3.Enums;
using Neo;
using Neo.SmartContract;
using Neo.VM.Types;
using System.Threading.Tasks;


namespace InnForkInteropAPI.BlockChain.NeoN3.SC_Wrappers;



public partial class IFPlatform
{


    public partial class SCPlatform_Investing
    {




        public static UInt160 ContractHash = UInt160.Parse("0x94dca07d1de6c84a3a462f73fbe20bed19671e71");

        public static bool TestNet = true;
        public static bool TestInvoke = false;

        public static string? DefaultUserWif { get; set; } = "";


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



        public static void autoFinalizeAllExpiredVotings(string projectId)
        {
            ExecuteContractWithoutResult(ContractHash,
                                         nameof(autoFinalizeAllExpiredVotings),
                                         TestNet,
                                         TestInvoke,
                                         DefaultUserWif,
                                         BuildParameters(projectId));
        }
        public static Task autoFinalizeAllExpiredVotingsAsync(string projectId)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(autoFinalizeAllExpiredVotings), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId));



        public static bool canWithdrawInvestment(string projectId, UInt160 investorAddress, UInt160 manufacturerAddress)
        {
            return ExecuteContractWithResult<bool>(ContractHash,
                                                   nameof(canWithdrawInvestment),
                                                   TestNet,
                                                   true,
                                                   DefaultUserWif,
                                                   BuildParameters(projectId, investorAddress, manufacturerAddress));
        }
        public static Task<bool> canWithdrawInvestmentAsync(string projectId, UInt160 investorAddress, UInt160 manufacturerAddress)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(canWithdrawInvestment), TestNet, true, DefaultUserWif, BuildParameters(projectId, investorAddress, manufacturerAddress));


        public static void donateToProjectManufacturerAsInvestor(string projectId, UInt160 investorAddress, UInt160 manufacturerAddress, BigInteger amount)
        {
            ExecuteContractWithoutResult(ContractHash,
                                         nameof(donateToProjectManufacturerAsInvestor),
                                         TestNet,
                                         TestInvoke,
                                         DefaultUserWif,
                                         BuildParameters(projectId, investorAddress, manufacturerAddress, amount));
        }
        public static Task donateToProjectManufacturerAsInvestorAsync(string projectId, UInt160 investorAddress, UInt160 manufacturerAddress, BigInteger amount)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(donateToProjectManufacturerAsInvestor), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, investorAddress, manufacturerAddress, amount));

        public static void investToManufacturer(string projectId, UInt160 investorAddress, UInt160 manufacturerAddress, BigInteger amount)
        {
            ExecuteContractWithoutResult(ContractHash,
                                         nameof(investToManufacturer),
                                         TestNet,
                                         TestInvoke,
                                         DefaultUserWif,
                                         BuildParameters(projectId, investorAddress, manufacturerAddress, amount));
        }
        public static Task investToManufacturerAsync(string projectId, UInt160 investorAddress, UInt160 manufacturerAddress, BigInteger amount)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(investToManufacturer), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, investorAddress, manufacturerAddress, amount));

        public static bool isMilestoneVotingCompleteSuccess(UInt160 manufacturer, string projectId, byte stepNumber)
        {
            return ExecuteContractWithResult<bool>(ContractHash,
                                                   nameof(isMilestoneVotingCompleteSuccess),
                                                   TestNet,
                                                   TestInvoke,
                                                   DefaultUserWif,
                                                   BuildParameters(manufacturer, projectId, stepNumber));
        }
        public static Task<bool> isMilestoneVotingCompleteSuccessAsync(UInt160 manufacturer, string projectId, byte stepNumber)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(isMilestoneVotingCompleteSuccess), TestNet, TestInvoke, DefaultUserWif, BuildParameters(manufacturer, projectId, stepNumber));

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

        public static void refundOfferDonate(UInt160 backer, string offerSha256Id, BigInteger amount)
        {
            ExecuteContractWithoutResult(ContractHash,
                                         nameof(refundOfferDonate),
                                         TestNet,
                                         TestInvoke,
                                         DefaultUserWif,
                                         BuildParameters(backer, offerSha256Id, amount));
        }
        public static Task refundOfferDonateAsync(UInt160 backer, string offerSha256Id, BigInteger amount)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(refundOfferDonate), TestNet, TestInvoke, DefaultUserWif, BuildParameters(backer, offerSha256Id, amount));

        public static void registerNewManufacturerCandidate(UInt160 ManufacturerAddress, string projectId)
        {
            ExecuteContractWithoutResult(ContractHash,
                                         nameof(registerNewManufacturerCandidate),
                                         TestNet,
                                         TestInvoke,
                                         DefaultUserWif,
                                         BuildParameters(ManufacturerAddress, projectId));
        }
        public static Task registerNewManufacturerCandidateAsync(UInt160 ManufacturerAddress, string projectId)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(registerNewManufacturerCandidate), TestNet, TestInvoke, DefaultUserWif, BuildParameters(ManufacturerAddress, projectId));


        public static void withdrawInvestment(string projectId, UInt160 investorAddress, UInt160 manufacturerAddress)
        {
            ExecuteContractWithoutResult(ContractHash,
                                         nameof(withdrawInvestment),
                                         TestNet,
                                         TestInvoke,
                                         DefaultUserWif,
                                         BuildParameters(projectId, investorAddress, manufacturerAddress));
        }
        public static Task withdrawInvestmentAsync(string projectId, UInt160 investorAddress, UInt160 manufacturerAddress)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(withdrawInvestment), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, investorAddress, manufacturerAddress));

        public static void withdrawInvestorProfit(string projectId, UInt160 investorAddress, UInt160 manufacturerAddress)
        {
            ExecuteContractWithoutResult(ContractHash,
                                         nameof(withdrawInvestorProfit),
                                         TestNet,
                                         TestInvoke,
                                         DefaultUserWif,
                                         BuildParameters(projectId, investorAddress, manufacturerAddress));
        }
        public static Task withdrawInvestorProfitAsync(string projectId, UInt160 investorAddress, UInt160 manufacturerAddress)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(withdrawInvestorProfit), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, investorAddress, manufacturerAddress));


        public static void CallAgreementCompleted(byte[] agreementId)
        {
            ExecuteContractWithoutResult(ContractHash,
                                         nameof(CallAgreementCompleted),
                                         TestNet,
                                         TestInvoke,
                                         DefaultUserWif,
                                         BuildParameters(agreementId));
        }
        public static Task CallAgreementCompletedAsync(byte[] agreementId)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(CallAgreementCompleted), TestNet, TestInvoke, DefaultUserWif, BuildParameters(agreementId));

        public static void CallAgreementConfirmed(byte[] agreementId)
        {
            ExecuteContractWithoutResult(ContractHash,
                                         nameof(CallAgreementConfirmed),
                                         TestNet,
                                         TestInvoke,
                                         DefaultUserWif,
                                         BuildParameters(agreementId));
        }
        public static Task CallAgreementConfirmedAsync(byte[] agreementId)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(CallAgreementConfirmed), TestNet, TestInvoke, DefaultUserWif, BuildParameters(agreementId));

        public static void CallAgreementCreated(byte[] agreementId, UInt160 investor, UInt160 manufacturer, BigInteger amount)
        {
            ExecuteContractWithoutResult(ContractHash,
                                         nameof(CallAgreementCreated),
                                         TestNet,
                                         TestInvoke,
                                         DefaultUserWif,
                                         BuildParameters(agreementId, investor, manufacturer, amount));
        }
        public static Task CallAgreementCreatedAsync(byte[] agreementId, UInt160 investor, UInt160 manufacturer, BigInteger amount)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(CallAgreementCreated), TestNet, TestInvoke, DefaultUserWif, BuildParameters(agreementId, investor, manufacturer, amount));

        public static void CallAgreementDefaulted(byte[] agreementId)
        {
            ExecuteContractWithoutResult(ContractHash,
                                         nameof(CallAgreementDefaulted),
                                         TestNet,
                                         TestInvoke,
                                         DefaultUserWif,
                                         BuildParameters(agreementId));
        }
        public static Task CallAgreementDefaultedAsync(byte[] agreementId)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(CallAgreementDefaulted), TestNet, TestInvoke, DefaultUserWif, BuildParameters(agreementId));

        public static void CallInvestmentPaymentMade(byte[] agreementId, BigInteger amount)
        {
            ExecuteContractWithoutResult(ContractHash,
                                         nameof(CallInvestmentPaymentMade),
                                         TestNet,
                                         TestInvoke,
                                         DefaultUserWif,
                                         BuildParameters(agreementId, amount));
        }
        public static Task CallInvestmentPaymentMadeAsync(byte[] agreementId, BigInteger amount)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(CallInvestmentPaymentMade), TestNet, TestInvoke, DefaultUserWif, BuildParameters(agreementId, amount));

        public static void CallRepaymentMade(byte[] agreementId, BigInteger amount)
        {
            ExecuteContractWithoutResult(ContractHash,
                                         nameof(CallRepaymentMade),
                                         TestNet,
                                         TestInvoke,
                                         DefaultUserWif,
                                         BuildParameters(agreementId, amount));
        }
        public static Task CallRepaymentMadeAsync(byte[] agreementId, BigInteger amount)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(CallRepaymentMade), TestNet, TestInvoke, DefaultUserWif, BuildParameters(agreementId, amount));


        public static void finalizeVoting(string projectId, string votingType)
        {
            ExecuteContractWithoutResult(ContractHash,
                                         nameof(finalizeVoting),
                                         TestNet,
                                         TestInvoke,
                                         DefaultUserWif,
                                         BuildParameters(projectId, votingType));
        }
        public static Task finalizeVotingAsync(string projectId, string votingType)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(finalizeVoting), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId, votingType));

        public static void withdrawBackerBalance(UInt160 backerAddress, BigInteger amount)
        {
            ExecuteContractWithoutResult(ContractHash,
                                         nameof(withdrawBackerBalance),
                                         TestNet,
                                         TestInvoke,
                                         DefaultUserWif,
                                         BuildParameters(backerAddress, amount));
        }
        public static Task withdrawBackerBalanceAsync(UInt160 backerAddress, BigInteger amount)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(withdrawBackerBalance), TestNet, TestInvoke, DefaultUserWif, BuildParameters(backerAddress, amount));

        public static void withdrawInvestorBalance(UInt160 investorAddress, BigInteger amount)
        {
            ExecuteContractWithoutResult(ContractHash,
                                         nameof(withdrawInvestorBalance),
                                         TestNet,
                                         TestInvoke,
                                         DefaultUserWif,
                                         BuildParameters(investorAddress, amount));
        }
        public static Task withdrawInvestorBalanceAsync(UInt160 investorAddress, BigInteger amount)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(withdrawInvestorBalance), TestNet, TestInvoke, DefaultUserWif, BuildParameters(investorAddress, amount));

        public static void withdrawManufacturerBalance(UInt160 manufacturerAddress, BigInteger amount)
        {
            ExecuteContractWithoutResult(ContractHash,
                                         nameof(withdrawManufacturerBalance),
                                         TestNet,
                                         TestInvoke,
                                         DefaultUserWif,
                                         BuildParameters(manufacturerAddress, amount));
        }
        public static Task withdrawManufacturerBalanceAsync(UInt160 manufacturerAddress, BigInteger amount)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(withdrawManufacturerBalance), TestNet, TestInvoke, DefaultUserWif, BuildParameters(manufacturerAddress, amount));

        public static void withdrawProjectCreatorBalance(UInt160 projectCreatorAddress, BigInteger amount)
        {
            ExecuteContractWithoutResult(ContractHash,
                                         nameof(withdrawProjectCreatorBalance),
                                         TestNet,
                                         TestInvoke,
                                         DefaultUserWif,
                                         BuildParameters(projectCreatorAddress, amount));
        }
        public static Task withdrawProjectCreatorBalanceAsync(UInt160 projectCreatorAddress, BigInteger amount)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(withdrawProjectCreatorBalance), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectCreatorAddress, amount));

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
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(SetStateContractHash), TestNet, false, DefaultUserWif, BuildParameters(newContract));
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