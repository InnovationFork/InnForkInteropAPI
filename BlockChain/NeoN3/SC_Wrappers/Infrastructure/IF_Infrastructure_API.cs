using InnFork.Blockchain.NEO3;
using InnFork.NeoN3;
using InnFork.NeoN3.Enums;
using Neo;
using Neo.SmartContract;
using Neo.VM.Types;
using System;
using System.IO.Packaging;
using System.Numerics;
using System.Threading.Tasks;

namespace InnForkInteropAPI.BlockChain.NeoN3.SC_Wrappers
{

    public partial class IFPlatform
    {

        public partial class SCPlatform_Infrastructure
        {
            public static UInt160 ContractHash = UInt160.Parse("0x16df6ac25d778263d8162f1d1682677a09e682d1");



            public static bool TestNet = true;
            public static bool TestInvoke = false;

            public static string? DefaultUserWif { get; set; } = "";


            public static void autoSetToPause(string projectId)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(autoSetToPause),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId));
            }
            public static Task autoSetToPauseAsync(string projectId)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(autoSetToPause), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId));


            public static BigInteger calculateTotalReservedForOffer(string offerId)
            {
                return ExecuteContractWithResult<BigInteger>(ContractHash,
                                                         nameof(calculateTotalReservedForOffer),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(offerId));
            }
            public static Task<BigInteger> calculateTotalReservedForOfferAsync(string offerId)
 => ExecuteContractWithResultAsync<BigInteger>(ContractHash, nameof(calculateTotalReservedForOffer), TestNet, TestInvoke, DefaultUserWif, BuildParameters(offerId));


            public static int getContractVersion()
            {
                return ExecuteContractWithResult<int>(ContractHash,
                                                         nameof(getContractVersion),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters());
            }
            public static Task<int> getContractVersionAsync()
 => ExecuteContractWithResultAsync<int>(ContractHash, nameof(getContractVersion), TestNet, TestInvoke, DefaultUserWif, BuildParameters());


            public static string getContractVersionChangelog()
            {
                return ExecuteContractWithResult<string>(ContractHash,
                                                         nameof(getContractVersionChangelog),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters()) ?? string.Empty;
            }
            public static async Task<string> getContractVersionChangelogAsync()
 => await ExecuteContractWithResultAsync<string>(ContractHash, nameof(getContractVersionChangelog), TestNet, TestInvoke, DefaultUserWif, BuildParameters()) ?? string.Empty;


            public static int getCountOfSelectedMapName(string MapName)
            {
                return ExecuteContractWithResult<int>(ContractHash,
                                                         nameof(getCountOfSelectedMapName),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(MapName));
            }
            public static Task<int> getCountOfSelectedMapNameAsync(string MapName)
 => ExecuteContractWithResultAsync<int>(ContractHash, nameof(getCountOfSelectedMapName), TestNet, TestInvoke, DefaultUserWif, BuildParameters(MapName));


            public static int getCountOf_Sha256Offers()
            {
                return ExecuteContractWithResult<int>(ContractHash,
                                                         nameof(getCountOf_Sha256Offers),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters());
            }
            public static Task<int> getCountOf_Sha256OffersAsync()
 => ExecuteContractWithResultAsync<int>(ContractHash, nameof(getCountOf_Sha256Offers), TestNet, TestInvoke, DefaultUserWif, BuildParameters());


            public static UInt160 GetModeratorContractHash()
            {
                return ExecuteContractWithResult<UInt160>(ContractHash,
                                                         nameof(GetModeratorContractHash),
                                                         TestNet,
                                                         true,
                                                         DefaultUserWif,
                                                         BuildParameters()) ?? UInt160.Zero;
            }
            public static async Task<UInt160> GetModeratorContractHashAsync()
 => await ExecuteContractWithResultAsync<UInt160>(ContractHash, nameof(GetModeratorContractHash), TestNet, true, DefaultUserWif, BuildParameters()) ?? UInt160.Zero;


            public static bool getProjectStatusAsBoolean(string ProjectId, ProjectStateRequest statusType)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(getProjectStatusAsBoolean),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(ProjectId, statusType));
            }
            public static Task<bool> getProjectStatusAsBooleanAsync(string ProjectId, ProjectStateRequest statusType)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(getProjectStatusAsBoolean), TestNet, TestInvoke, DefaultUserWif, BuildParameters(ProjectId, statusType));


            public static string[] getProjectStatuses(string projectId)
            {
                return ExecuteContractWithResult<string[]>(ContractHash,
                                                         nameof(getProjectStatuses),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId)) ?? System.Array.Empty<string>();
            }
            public static async Task<string[]> getProjectStatusesAsync(string projectId)
 => await ExecuteContractWithResultAsync<string[]>(ContractHash, nameof(getProjectStatuses), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId)) ?? System.Array.Empty<string>();


            public static string[] getSerializedGlobalProjectsPackagesList()
            {
                return ExecuteContractWithResult<string[]>(ContractHash,
                                                         nameof(getSerializedGlobalProjectsPackagesList),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters()) ?? System.Array.Empty<string>();
            }
            public static async Task<string[]> getSerializedGlobalProjectsPackagesListAsync()
 => await ExecuteContractWithResultAsync<string[]>(ContractHash, nameof(getSerializedGlobalProjectsPackagesList), TestNet, TestInvoke, DefaultUserWif, BuildParameters()) ?? System.Array.Empty<string>();


            public static UInt160 GetStateContractHash()
            {
                return ExecuteContractWithResult<UInt160>(ContractHash,
                                                         nameof(GetStateContractHash),
                                                         TestNet,
                                                         true,
                                                         DefaultUserWif,
                                                         BuildParameters()) ?? UInt160.Zero;
            }
            public static async Task<UInt160> GetStateContractHashAsync()
 => await ExecuteContractWithResultAsync<UInt160>(ContractHash, nameof(GetStateContractHash), TestNet, true, DefaultUserWif, BuildParameters()) ?? UInt160.Zero;


            public static BigInteger getTotalReservedDonatesToOffer(string offerSha256Id)
            {
                return ExecuteContractWithResult<BigInteger>(ContractHash,
                                                         nameof(getTotalReservedDonatesToOffer),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(offerSha256Id));
            }
            public static Task<BigInteger> getTotalReservedDonatesToOfferAsync(string offerSha256Id)
 => ExecuteContractWithResultAsync<BigInteger>(ContractHash, nameof(getTotalReservedDonatesToOffer), TestNet, TestInvoke, DefaultUserWif, BuildParameters(offerSha256Id));


            public static void ImportNewProjectSettings(string jsonSettings)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(ImportNewProjectSettings),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(jsonSettings));
            }
            public static Task ImportNewProjectSettingsAsync(string jsonSettings)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(ImportNewProjectSettings), TestNet, TestInvoke, DefaultUserWif, BuildParameters(jsonSettings));


            public static bool isProjectRegistered(string projectId)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(isProjectRegistered),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId));
            }
            public static Task<bool> isProjectRegisteredAsync(string projectId)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(isProjectRegistered), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId));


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


            public static string registerProjectEx(UInt160 ProjectCreatorId, string AuthorPubKey, string ProjectJson, byte[] signatureOfJson, byte[] pubKeyOfJsonSigner, string ProjectOfferId_Sha256, bool bool_StoreOffer, string projectOfferJson)
            {
                return ExecuteContractWithResult<string>(ContractHash,
                                                         nameof(registerProjectEx),
                                                         TestNet,
                                                         false,
                                                         DefaultUserWif,
                                                         BuildParameters(ProjectCreatorId, AuthorPubKey, ProjectJson, signatureOfJson, pubKeyOfJsonSigner, ProjectOfferId_Sha256, bool_StoreOffer, projectOfferJson)) ?? string.Empty;
            }
            public static async Task<string> registerProjectExAsync(UInt160 ProjectCreatorId, string AuthorPubKey, string ProjectJson, byte[] signatureOfJson, byte[] pubKeyOfJsonSigner, string ProjectOfferId_Sha256, bool bool_StoreOffer, string projectOfferJson)
 => await ExecuteContractWithResultAsync<string>(ContractHash, nameof(registerProjectEx), TestNet, TestInvoke, DefaultUserWif, BuildParameters(ProjectCreatorId, AuthorPubKey, ProjectJson, signatureOfJson, pubKeyOfJsonSigner, ProjectOfferId_Sha256, bool_StoreOffer, projectOfferJson)) ?? string.Empty;



            public static void removeOffer(string offerSha256Id)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(removeOffer),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(offerSha256Id));
            }
            public static Task removeOfferAsync(string offerSha256Id)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(removeOffer), TestNet, TestInvoke, DefaultUserWif, BuildParameters(offerSha256Id));


            /* public static void removeProjectFromGlobalProjectsLists(ProjectAccount Account)
 {
 ExecuteContractWithoutResult(ContractHash,
 nameof(removeProjectFromGlobalProjectsLists),
 TestNet,
 TestInvoke,
 DefaultUserWif,
 BuildParameters(Account));
 }
*/

            public static void removeProjectFromGlobalProjectsListsByProjectId(string projectId)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(removeProjectFromGlobalProjectsListsByProjectId),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId));
            }
            public static Task removeProjectFromGlobalProjectsListsByProjectIdAsync(string projectId)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(removeProjectFromGlobalProjectsListsByProjectId), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId));


            public static bool removeProjectOfferByTimeLine(UInt160 projectCreatorAddress, string offerSha256Id)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(removeProjectOfferByTimeLine),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectCreatorAddress, offerSha256Id));
            }
            public static Task<bool> removeProjectOfferByTimeLineAsync(UInt160 projectCreatorAddress, string offerSha256Id)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(removeProjectOfferByTimeLine), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectCreatorAddress, offerSha256Id));


            public static void resumeProject(string projectId)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(resumeProject),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(projectId));
            }
            public static Task resumeProjectAsync(string projectId)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(resumeProject), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId));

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


            public static void setProjectOfferShortJsonToExistingProject(string offerShortJson, string ProjectOfferId_Sha256, byte[] projectIdSha256)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(setProjectOfferShortJsonToExistingProject),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(offerShortJson, ProjectOfferId_Sha256, projectIdSha256));
            }
            public static Task setProjectOfferShortJsonToExistingProjectAsync(string offerShortJson, string ProjectOfferId_Sha256, byte[] projectIdSha256)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(setProjectOfferShortJsonToExistingProject), TestNet, TestInvoke, DefaultUserWif, BuildParameters(offerShortJson, ProjectOfferId_Sha256, projectIdSha256));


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


            public static string storeProjectOfferMetaData(UInt160 projectCreatorAddress, string AuthorPubKey, string JsonOfferDoc, byte[] signatureOfJson, byte[] pubKeyOfJsonSigner)
            {
                return ExecuteContractWithResult<string>(ContractHash,
                                                         nameof(storeProjectOfferMetaData),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectCreatorAddress, AuthorPubKey, JsonOfferDoc, signatureOfJson, pubKeyOfJsonSigner)) ?? string.Empty;
            }
            public static async Task<string> storeProjectOfferMetaDataAsync(UInt160 projectCreatorAddress, string AuthorPubKey, string JsonOfferDoc, byte[] signatureOfJson, byte[] pubKeyOfJsonSigner)
 => await ExecuteContractWithResultAsync<string>(ContractHash, nameof(storeProjectOfferMetaData), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectCreatorAddress, AuthorPubKey, JsonOfferDoc, signatureOfJson, pubKeyOfJsonSigner)) ?? string.Empty;


            public static string storeProjectOfferMetaData_HashOnly(UInt160 projectCreatorAddress, string AuthorPubKey, byte[] offerDocHash, BigInteger offerDocSize, byte[] signatureOfHash, byte[] pubKeyOfJsonSigner)
            {
                return ExecuteContractWithResult<string>(ContractHash,
                                                         nameof(storeProjectOfferMetaData_HashOnly),
                                                         TestNet,
                                                         TestInvoke,
                                                         DefaultUserWif,
                                                         BuildParameters(projectCreatorAddress, AuthorPubKey, offerDocHash, offerDocSize, signatureOfHash, pubKeyOfJsonSigner)) ?? string.Empty;
            }
            public static async Task<string> storeProjectOfferMetaData_HashOnlyAsync(UInt160 projectCreatorAddress, string AuthorPubKey, byte[] offerDocHash, BigInteger offerDocSize, byte[] signatureOfHash, byte[] pubKeyOfJsonSigner)
 => await ExecuteContractWithResultAsync<string>(ContractHash, nameof(storeProjectOfferMetaData_HashOnly), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectCreatorAddress, AuthorPubKey, offerDocHash, offerDocSize, signatureOfHash, pubKeyOfJsonSigner)) ?? string.Empty;



            // ============ NEW STORE METHODS (CustomContracts compatible) ============

            /// <summary>
            /// Combined atomic method: stores both ProjectPackage and ProjectAccount in single call.
            /// Uses only 1 cross-contract call inside StateStorage, so works with Neon3 wallet.
            /// </summary>
            public static string storeProject_Combined(
                UInt160 ProjectCreatorId,
                string AuthorPubKey,
                byte[] projectJsonHash,
                BigInteger projectJsonSize,
                byte[] signatureOfHash,
                string ProjectOfferId_Sha256)
            {
                return ExecuteContractWithResult<string>(ContractHash,
                    nameof(storeProject_Combined),
                    TestNet,
                    TestInvoke,
                    DefaultUserWif,
                    BuildParameters(ProjectCreatorId, AuthorPubKey, projectJsonHash, projectJsonSize, signatureOfHash, ProjectOfferId_Sha256)) ?? string.Empty;
            }

            public static async Task<string> storeProject_CombinedAsync(
                UInt160 ProjectCreatorId,
                string AuthorPubKey,
                byte[] projectJsonHash,
                BigInteger projectJsonSize,
                byte[] signatureOfHash,
                string ProjectOfferId_Sha256)
                => await ExecuteContractWithResultAsync<string>(ContractHash,
                    nameof(storeProject_Combined),
                    TestNet,
                    TestInvoke,
                    DefaultUserWif,
                    BuildParameters(ProjectCreatorId, AuthorPubKey, projectJsonHash, projectJsonSize, signatureOfHash, ProjectOfferId_Sha256)) ?? string.Empty;


            /// <summary>
            /// MINIMAL VERSION: Only saves ProjectPackage (1 cross-contract call).
            /// Use with storeProjectAccount_minimal for sequential invoke with Neon3.
            /// </summary>
            public static string storeProjectRecord_minimal(
                UInt160 ProjectCreatorId,
                string AuthorPubKey,
                byte[] projectJsonHash,
                BigInteger projectJsonSize,
                byte[] signatureOfHash,
                string ProjectOfferId_Sha256)
            {
                return ExecuteContractWithResult<string>(ContractHash,
                    nameof(storeProjectRecord_minimal),
                    TestNet,
                    TestInvoke,
                    DefaultUserWif,
                    BuildParameters(ProjectCreatorId, AuthorPubKey, projectJsonHash, projectJsonSize, signatureOfHash, ProjectOfferId_Sha256)) ?? string.Empty;
            }

            public static async Task<string> storeProjectRecord_minimalAsync(
                UInt160 ProjectCreatorId,
                string AuthorPubKey,
                byte[] projectJsonHash,
                BigInteger projectJsonSize,
                byte[] signatureOfHash,
                string ProjectOfferId_Sha256)
                => await ExecuteContractWithResultAsync<string>(ContractHash,
                    nameof(storeProjectRecord_minimal),
                    TestNet,
                    TestInvoke,
                    DefaultUserWif,
                    BuildParameters(ProjectCreatorId, AuthorPubKey, projectJsonHash, projectJsonSize, signatureOfHash, ProjectOfferId_Sha256)) ?? string.Empty;


            /// <summary>
            /// MINIMAL VERSION: Only saves ProjectAccount (1 cross-contract call).
            /// Use after storeProjectRecord_minimal for sequential invoke with Neon3.
            /// </summary>
            public static string storeProjectAccount_minimal(
                UInt160 ProjectCreatorId,
                string projectId,
                string ProjectOfferId_Sha256)
            {
                return ExecuteContractWithResult<string>(ContractHash,
                    nameof(storeProjectAccount_minimal),
                    TestNet,
                    TestInvoke,
                    DefaultUserWif,
                    BuildParameters(ProjectCreatorId, projectId, ProjectOfferId_Sha256)) ?? string.Empty;
            }

            public static async Task<string> storeProjectAccount_minimalAsync(
                UInt160 ProjectCreatorId,
                string projectId,
                string ProjectOfferId_Sha256)
                => await ExecuteContractWithResultAsync<string>(ContractHash,
                    nameof(storeProjectAccount_minimal),
                    TestNet,
                    TestInvoke,
                    DefaultUserWif,
                    BuildParameters(ProjectCreatorId, projectId, ProjectOfferId_Sha256)) ?? string.Empty;


            public static void updateContractVersion(int newVersion, string changelogHash)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(updateContractVersion),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(newVersion, changelogHash));
            }
            public static Task updateContractVersionAsync(int newVersion, string changelogHash)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(updateContractVersion), TestNet, TestInvoke, DefaultUserWif, BuildParameters(newVersion, changelogHash));


            /* public static void updateProjectPackage(ProjectPackage package, byte[] projectId)
 {
 ExecuteContractWithoutResult(ContractHash,
 nameof(updateProjectPackage),
 TestNet,
 TestInvoke,
 DefaultUserWif,
 BuildParameters(package, projectId));
 }
*/

            public static bool validateProjectIsLiving(string projectId)
            {
                return ExecuteContractWithResult<bool>(ContractHash,
                                                         nameof(validateProjectIsLiving),
                                                         TestNet,
                                                         true,
                                                         DefaultUserWif,
                                                         BuildParameters(projectId));
            }
            public static Task<bool> validateProjectIsLivingAsync(string projectId)
 => ExecuteContractWithResultAsync<bool>(ContractHash, nameof(validateProjectIsLiving), TestNet, true, DefaultUserWif, BuildParameters(projectId));


            /// <summary>
            /// Reads the full ProjectAccount from the Infrastructure contract (read-only).
            /// This contract properly deserializes core bytes via StdLib.Deserialize.
            /// </summary>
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


            public static ProjectOfferPackage getProjectOfferPack(string projectOfferId)
            {
                return ExecuteContractWithResult<ProjectOfferPackage>(ContractHash,
                                               nameof(getProjectOfferPack),
                                               TestNet,
                                               true,
                                               DefaultUserWif,
                                               BuildParameters(projectOfferId));
            }
            public static Task<ProjectOfferPackage> getProjectOfferPackAsync(string projectOfferId)
 => ExecuteContractWithResultAsync<ProjectOfferPackage>(ContractHash, nameof(getProjectOfferPack), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectOfferId));

            public static ProjectPackage getProjectPack(string projectId)
            {
                return ExecuteContractWithResult<ProjectPackage>(ContractHash,
                                               nameof(getProjectPack),
                                               TestNet,
                                               TestInvoke,
                                               DefaultUserWif,
                                               BuildParameters(projectId));

            }
            public static Task<ProjectPackage> getProjectPackAsync(string projectId)
 => ExecuteContractWithResultAsync<ProjectPackage>(ContractHash, nameof(getProjectPack), TestNet, TestInvoke, DefaultUserWif, BuildParameters(projectId));



            public static void removeProjectFromGlobalProjectsLists(ProjectAccount Account)
            {


            }


            public static void saveProjectToProjectsAccountStore(ProjectPackage package)
            {

            }

            public static void saveToGlobalProjectsLists(ProjectAccount Account)
            {


            }





            public static void updateProjectPackage(ProjectPackage package, byte[] projectId)
            {
                ExecuteContractWithoutResult(ContractHash,
                                                 nameof(updateProjectPackage),
                                                 TestNet,
                                                 TestInvoke,
                                                 DefaultUserWif,
                                                 BuildParameters(package, projectId));
            }
            public static Task updateProjectPackageAsync(ProjectPackage package, byte[] projectId)
 => ExecuteContractWithoutResultAsync(ContractHash, nameof(updateProjectPackage), TestNet, TestInvoke, DefaultUserWif, BuildParameters(package, projectId));



        }
    }
}