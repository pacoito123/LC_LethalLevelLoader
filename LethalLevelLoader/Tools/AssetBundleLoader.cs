using LethalLevelLoader.Tools;
using System;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;

namespace LethalLevelLoader
{
    public class AssetBundleLoader : MonoBehaviour
    {
        internal static List<AssetBundleInfo> AssetBundleInfos { get; private set; } = new List<AssetBundleInfo>();

        public enum LoadingStatus { Inactive, Loading, Complete };
        public static LoadingStatus CurrentLoadingStatus { get; internal set; } = LoadingStatus.Inactive;

        internal static Dictionary<string, AssetBundle> assetBundles = new Dictionary<string, AssetBundle>();
        internal static Dictionary<string, string> assetBundleLoadTimes = new Dictionary<string, string>();

        internal static bool HaveBundlesFinishedLoading
        {
            get
            {
                bool bundlesFinishedLoading = true;
                foreach (KeyValuePair<string, AssetBundle> assetBundle in assetBundles)
                    if (assetBundle.Value == null)
                        bundlesFinishedLoading = false;
                return (bundlesFinishedLoading);
            }
        }

        internal static int BundlesFinishedLoadingCount
        {
            get
            {
                int bundlesFinishedLoading = 0;
                foreach (KeyValuePair<string, AssetBundle> assetBundle in assetBundles)
                    if (assetBundle.Value != null)
                        bundlesFinishedLoading++;
                return (bundlesFinishedLoading);
            }
        }

        public delegate void BundlesFinishedLoading();
        public static event BundlesFinishedLoading onBundlesFinishedLoading;

        public delegate void BundleFinishedLoading(AssetBundle assetBundle);
        public static event BundleFinishedLoading onBundleFinishedLoading;

        internal static TextMeshProUGUI loadingBundlesHeaderText;

        //This Function is used to Register NetworkPrefabs to the GameNetworkManager on GameNetworkManager.Start()
        internal static void NetworkRegisterCustomContent(NetworkManager networkManager)
        {
            DebugHelper.Log("Registering Bundle Content!", DebugType.User);

            foreach (ExtendedMod extendedMod in PatchedContent.ExtendedMods)
            {
                // Allow v73 bundles with a missing DungeonFlow field to not softlock the game, while also registering indoor hazards:
                extendedMod.ExtendedDungeonFlows.RemoveAll(extendedDungeonFlow => !NetworkRegisterDungeonContent(extendedDungeonFlow, networkManager));

                foreach (ExtendedItem extendedItem in extendedMod.ExtendedItems)
                    LethalLevelLoaderNetworkManager.RegisterNetworkPrefab(extendedItem.Item.spawnPrefab);

                foreach (ExtendedEnemyType extendedEnemyType in extendedMod.ExtendedEnemyTypes)
                    LethalLevelLoaderNetworkManager.RegisterNetworkPrefab(extendedEnemyType.EnemyType.enemyPrefab);

                foreach (ExtendedBuyableVehicle extendedBuyableVehicle in extendedMod.ExtendedBuyableVehicles)
                {
                    LethalLevelLoaderNetworkManager.RegisterNetworkPrefab(extendedBuyableVehicle.BuyableVehicle.vehiclePrefab);
                    if (extendedBuyableVehicle.BuyableVehicle.secondaryPrefab != null)
                        LethalLevelLoaderNetworkManager.RegisterNetworkPrefab(extendedBuyableVehicle.BuyableVehicle.secondaryPrefab);
                }

                foreach (ExtendedUnlockableItem extendedUnlockableItem in extendedMod.ExtendedUnlockableItems)
                    if (extendedUnlockableItem.UnlockableItem.unlockableType == 1 && extendedUnlockableItem.UnlockableItem.prefabObject != null)
                        LethalLevelLoaderNetworkManager.RegisterNetworkPrefab(extendedUnlockableItem.UnlockableItem.prefabObject);
            }
        }

        internal static void InvokeBundlesFinishedLoading() => onBundlesFinishedLoading?.Invoke();

        public static bool TryGetAssetBundleInfo(string scenePath, out AssetBundleInfo info)
        {
            info = new AssetBundleInfo();
            foreach (AssetBundleInfo bundleInfo in AssetBundleInfos)
                if (bundleInfo.IsSceneBundle && bundleInfo.ContainsScene(scenePath))
                {
                    info = bundleInfo;
                    return (true);
                }

            return (false);
        }
        /*
        internal void LoadBundles()
        {
            DebugHelper.Log("Finding LethalBundles!", DebugType.User);

            CurrentLoadingStatus = LoadingStatus.Loading;
            Instance = this;
            //Instance = new AssetBundleLoader();

            onBundlesFinishedLoading += OnBundlesFinishedLoading;

            PatchedContent.VanillaMod = ExtendedMod.Create("LethalCompany", "Zeekerss");
            //PatchedContent.ExtendedMods.Add(PatchedContent.VanillaMod);

            lethalLibFolder = lethalLibFile.Parent;
            pluginsFolder = lethalLibFile.Parent.Parent;

            int counter = 0;
            foreach (string file in Directory.GetFiles(pluginsFolder.FullName, specifiedFileExtension, SearchOption.AllDirectories))
            {
                FileInfo fileInfo = new FileInfo(file);
                if (!assetBundles.ContainsKey(fileInfo.Name))
                {
                    counter++;
                    assetBundles.Add(fileInfo.Name, null);
                    UpdateLoadingBundlesHeaderText(null);
                    StartCoroutine(Instance.LoadBundle(file, fileInfo.Name));
                }
                else
                    DebugHelper.LogError("Failed To Load Lethalbundle: " + fileInfo.Name + ". A Lethalbundle with an indentical name has already been found.", DebugType.User);
            }
            if (counter == 0)
            {
                DebugHelper.Log("No Bundles Found!", DebugType.User);
                noBundlesFound = true;
                CurrentLoadingStatus = LoadingStatus.Complete;
                onBundlesFinishedLoading?.Invoke();
            }
        }
        */
        /*
        internal static void OnBundlesFinishedLoadingInvoke()
        {
            onBundlesFinishedLoading?.Invoke();
        }
        */
        /*
        IEnumerator LoadBundle(string bundleFile, string fileName)
        {
            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();
            //FileStream fileStream = new FileStream(Path.Combine(Application.streamingAssetsPath, bundleFile), FileMode.Open, FileAccess.Read);
            AssetBundleCreateRequest newBundleRequest = AssetBundle.LoadFromFileAsync(Path.Combine(Application.streamingAssetsPath, bundleFile));
            yield return newBundleRequest;

            AssetBundle newBundle = newBundleRequest.assetBundle;

            //yield return new WaitUntil(() => newBundle != null);

            if (newBundle != null)
            {
                AssetBundleInfos.Add(new AssetBundleInfo(bundleFile, newBundle));
                assetBundles[fileName] = newBundle;

                if (newBundle.isStreamedSceneAssetBundle == false)
                {
                    ExtendedMod[] extendedMods = newBundle.LoadAllAssets<ExtendedMod>();
                    if (extendedMods != null && extendedMods.Length > 0 && extendedMods[0] != null)
                        RegisterExtendedMod(extendedMods[0]);
                    else
                    {
                        DebugHelper.Log("No ExtendedMod Found In Bundle: " + newBundle.name + ". Forcefully Loading ExtendedContent!", DebugType.User);
                        foreach (ExtendedContent extendedContent in newBundle.LoadAllAssets<ExtendedContent>())
                            RegisterNewExtendedContent(extendedContent, newBundle.name);
                    }
                }

                onBundleFinishedLoading?.Invoke(newBundle);
            }
            else
            {
                DebugHelper.LogError("Failed To Load Bundle: " + bundleFile, DebugType.User);
                assetBundles.Remove(fileName);
                yield break;
            }
             
            if (HaveBundlesFinishedLoading == true)
            {
                CurrentLoadingStatus = LoadingStatus.Complete;
                onBundlesFinishedLoading?.Invoke();
            }
            else
            {
                
            }

            //fileStream.Close();
            stopWatch.Stop();
            try
            {
                assetBundleLoadTimes.Add(bundleFile.Substring(bundleFile.LastIndexOf("\\") + 1), $"{stopWatch.Elapsed.TotalSeconds:0.##} Seconds. ({stopWatch.ElapsedMilliseconds}ms)");
            }
            catch (Exception ex)
            {
                DebugHelper.LogError(ex, DebugType.User);
            }
        }
        */
        /*
        internal static void RegisterExtendedMod(ExtendedMod extendedMod)
        {
            DebugHelper.Log("Found ExtendedMod: " + extendedMod.name, DebugType.User);
            extendedMod.ModNameAliases.Add(extendedMod.ModName);
            ExtendedMod matchingExtendedMod = null;
            foreach (ExtendedMod registeredExtendedMod in obtainedExtendedModsDictionary.Values)
            {
                if (extendedMod.ModMergeSetting == ModMergeSetting.MatchingModName && registeredExtendedMod.ModMergeSetting == ModMergeSetting.MatchingModName)
                {
                    if (registeredExtendedMod.ModName == extendedMod.ModName)
                        matchingExtendedMod = registeredExtendedMod;
                }
                else if (extendedMod.ModMergeSetting == ModMergeSetting.MatchingAuthorName && registeredExtendedMod.ModMergeSetting == ModMergeSetting.MatchingAuthorName)
                {
                    if (registeredExtendedMod.AuthorName == extendedMod.AuthorName)
                        matchingExtendedMod = registeredExtendedMod;
                }
            }

            if (matchingExtendedMod != null)
            {
                if (!matchingExtendedMod.ModName.Contains(matchingExtendedMod.AuthorName))
                {
                    DebugHelper.Log("Renaming ExtendedMod: " + matchingExtendedMod.ModName + " To: " +  matchingExtendedMod.AuthorName + "sMod" + " Due To Upcoming ExtendedMod Merge!", DebugType.Developer);
                    matchingExtendedMod.ModNameAliases.Add(extendedMod.ModName);
                    matchingExtendedMod.ModName = matchingExtendedMod.AuthorName + "sMod";
                    //matchingExtendedMod.name = matchingExtendedMod.ModName;
                }
                DebugHelper.Log("Merging ExtendedMod: " + extendedMod.ModName + " (" + extendedMod.AuthorName + ")" + " With Already Obtained ExtendedMod: " + matchingExtendedMod.ModName + " (" + matchingExtendedMod.AuthorName + ")", DebugType.Developer);
                foreach (ExtendedContent extendedContent in extendedMod.ExtendedContents)
                {
                    try
                    {
                        matchingExtendedMod.RegisterExtendedContent(extendedContent);
                    }
                    catch (Exception ex)
                    {
                        DebugHelper.LogError(ex, DebugType.User);
                    }
                }
            }
            else
            {
                obtainedExtendedModsDictionary.Add(extendedMod.AuthorName, extendedMod);
                List<ExtendedContent> serializedExtendedContents = new List<ExtendedContent>(extendedMod.ExtendedContents);
                extendedMod.UnregisterAllExtendedContent();
                foreach (ExtendedContent extendedContent in serializedExtendedContents)
                {
                    try
                    {
                        extendedMod.RegisterExtendedContent(extendedContent);
                    }
                    catch (Exception ex)
                    {
                        DebugHelper.LogError(ex, DebugType.User);
                    }
                }
            }
        }
        */

        public static void AddOnLethalBundleLoadedListener(Action<AssetBundle> invokedFunction, string lethalBundleFileName)
        {
            if (invokedFunction != null && !string.IsNullOrEmpty(lethalBundleFileName))
            {
                if (!AssetBundles.AssetBundleLoader.onLethalBundleLoadedRequestDict.TryGetValue(lethalBundleFileName, out List<Action<AssetBundle>> list))
                    AssetBundles.AssetBundleLoader.onLethalBundleLoadedRequestDict.Add(lethalBundleFileName, [invokedFunction]);
                else
                    list.Add(invokedFunction);
            }
        }

        public static void AddOnExtendedModLoadedListener(Action<ExtendedMod> invokedFunction, string extendedModAuthorName = null, string extendedModModName = null)
        {
            if (invokedFunction != null && !string.IsNullOrEmpty(extendedModAuthorName))
            {
                if (!LethalBundleManager.onExtendedModLoadedRequestDict.TryGetValue(extendedModAuthorName, out List<Action<ExtendedMod>> list))
                    LethalBundleManager.onExtendedModLoadedRequestDict.Add(extendedModAuthorName, [invokedFunction]);
                else
                    list.Add(invokedFunction);
            }

            if (invokedFunction != null && !string.IsNullOrEmpty(extendedModModName))
            {
                if (!LethalBundleManager.onExtendedModLoadedRequestDict.TryGetValue(extendedModModName, out List<Action<ExtendedMod>> list))
                    LethalBundleManager.onExtendedModLoadedRequestDict.Add(extendedModModName, [invokedFunction]);
                else
                    list.Add(invokedFunction);
            }
        }
        /*
        internal static void OnBundlesFinishedLoading()
        {
            //foreach (KeyValuePair<string, string> loadedAssetBundles in assetBundleLoadTimes)
                //DebugHelper.Log(loadedAssetBundles.Key + " Loaded In " + loadedAssetBundles.Value, DebugType.User);

            foreach (KeyValuePair<string, ExtendedMod> obtainedExtendedMod in obtainedExtendedModsDictionary)
            {
                PatchedContent.ExtendedMods.Add(obtainedExtendedMod.Value);
                DebugHelper.DebugExtendedMod(obtainedExtendedMod.Value);
            }

            PatchedContent.ExtendedMods = new List<ExtendedMod>(PatchedContent.ExtendedMods.OrderBy(o => o.ModName).ToList());

            foreach (ExtendedMod extendedMod in PatchedContent.ExtendedMods)
                extendedMod.SortRegisteredContent();

            foreach (KeyValuePair<string, List<System.Action<AssetBundle>>> kvp in onLethalBundleLoadedRequestDictionary)
                if (assetBundles.ContainsKey(kvp.Key))
                    foreach (Action<AssetBundle> action in kvp.Value)
                        action(assetBundles[kvp.Key]);

            foreach (KeyValuePair<string, List<Action<ExtendedMod>>> kvp in onExtendedModLoadedRequestDictionary)
                foreach (ExtendedMod extendedMod in PatchedContent.ExtendedMods)
                    if (extendedMod.ModNameAliases.Contains(kvp.Key))
                        foreach (Action<ExtendedMod> action in kvp.Value)
                            action(extendedMod);
        }
        */
        internal static void RegisterNewExtendedContent(ExtendedContent extendedContent, string fallbackName)
        {
            LethalBundleManager.RegisterNewExtendedContent(extendedContent, null);
        }
        /*
        //This Function is used to Register new ExtendedConte to LethalLevelLoader, assiging content to it's relevant ExtendedMod or creating a new ExtendedMod if neccasary.
        internal static void RegisterNewExtendedContent(ExtendedContent extendedContent, string fallbackName)
        {
            if (extendedContent == null)
            {
                DebugHelper.LogError("Failed to register new ExtendedContent as it was null!", DebugType.User);
                return;
            }

            ExtendedMod extendedMod = null;
            if (extendedContent is ExtendedLevel extendedLevel)
            {
                if (string.IsNullOrEmpty(extendedLevel.contentSourceName))
                    extendedLevel.contentSourceName = fallbackName;
                extendedMod = GetOrCreateExtendedMod(extendedLevel.contentSourceName);
            }
            else if (extendedContent is ExtendedDungeonFlow extendedDungeonFlow)
            {
                if (string.IsNullOrEmpty(extendedDungeonFlow.contentSourceName))
                    extendedDungeonFlow.contentSourceName = fallbackName;
                extendedMod = GetOrCreateExtendedMod(extendedDungeonFlow.contentSourceName);
            }
            else if (extendedContent is ExtendedItem extendedItem)
            {
                extendedMod = GetOrCreateExtendedMod(extendedItem.Item.itemName.RemoveWhitespace());
            }
            else if (extendedContent is ExtendedEnemyType extendedEnemyType)
            {
                extendedMod = GetOrCreateExtendedMod(extendedEnemyType.EnemyType.enemyName.RemoveWhitespace());
            }
            else if (extendedContent is ExtendedWeatherEffect extendedWeatherEffect)
            {
                //if (extendedWeatherEffect.contentSourceName == string.Empty)
                    //extendedWeatherEffect.contentSourceName = fallbackName;
                //extendedMod = GetOrCreateExtendedMod(extendedWeatherEffect.contentSourceName);
            }
            else if (extendedContent is ExtendedBuyableVehicle extendedBuyableVehicle)
            {
                extendedMod = GetOrCreateExtendedMod(extendedBuyableVehicle.name);
            }

            if (extendedMod != null)
            {
                try
                {
                    extendedMod.RegisterExtendedContent(extendedContent);
                }
                catch (Exception ex)
                {
                    DebugHelper.LogError(ex, DebugType.User);
                }
            }
        }
        */
        /*
        internal static ExtendedMod GetOrCreateExtendedMod(string contentSourceName)
        {
            if (obtainedExtendedModsDictionary.TryGetValue(contentSourceName, out ExtendedMod extendedMod))
                return (extendedMod);
            else
            {
                DebugHelper.Log("Creating New ExtendedMod: " + contentSourceName, DebugType.Developer);
                ExtendedMod newExtendedMod = ExtendedMod.Create(contentSourceName);
                obtainedExtendedModsDictionary.Add(contentSourceName, newExtendedMod);
                return (newExtendedMod);

            }
        }
        */
        /*
        //This function should probably just be in NetworkRegisterContent
        internal static void LoadContentInBundles()
        {
            bool foundExtendedLevelScene;
            List<ExtendedMod> obtainedExtendedModsList = obtainedExtendedModsDictionary.Values.OrderBy(o => o.ModName).ToList();
            List<string> sceneNames = new List<string>();

            foreach (ExtendedMod extendedMod in obtainedExtendedModsList)
                foreach (ExtendedLevel extendedLevel in new List<ExtendedLevel>(extendedMod.ExtendedLevels))
                {
                    if (!sceneNames.Contains(extendedLevel.SelectableLevel.sceneName))
                        sceneNames.Add(extendedLevel.SelectableLevel.sceneName);
                    foreach (StringWithRarity sceneName in extendedLevel.SceneSelections)
                        if (!sceneNames.Contains(sceneName.Name))
                            sceneNames.Add(sceneName.Name);
                }

            foreach (ExtendedMod extendedMod in obtainedExtendedModsList)
            {
                foreach (ExtendedLevel extendedLevel in new List<ExtendedLevel>(extendedMod.ExtendedLevels))
                {
                    foundExtendedLevelScene = false;
                    string debugString = "Could Not Find Scene File For ExtendedLevel: " + extendedLevel.SelectableLevel.name + ", Unregistering Early. \nSelectable Scene Name Is: " + extendedLevel.SelectableLevel.sceneName + ". Scenes Found In Bundles Are: " + "\n";
                    foreach (KeyValuePair<string, AssetBundle> assetBundle in assetBundles)
                        if (assetBundle.Value != null && assetBundle.Value.isStreamedSceneAssetBundle)
                            foreach (string scenePath in assetBundle.Value.GetAllScenePaths())
                            {
                                debugString += ", " + GetSceneName(scenePath);
                                if (sceneNames.Contains(GetSceneName(scenePath)))
                                {
                                    //DebugHelper.Log("Found Scene File For ExtendedLevel: " + extendedLevel.selectableLevel.name + ". Scene Path Is: " + scenePath);
                                    foundExtendedLevelScene = true;
                                    NetworkScenePatcher.AddScenePath(GetSceneName(scenePath));
                                    if (!PatchedContent.AllLevelSceneNames.Contains(GetSceneName(scenePath)))
                                        PatchedContent.AllLevelSceneNames.Add(GetSceneName(scenePath));
                                }
                            }

                    if (foundExtendedLevelScene == false)
                    {
                        DebugHelper.LogError(debugString, DebugType.User);
                        extendedMod.UnregisterExtendedContent(extendedLevel);
                    }
                }
            }

            foreach (string loadedSceneName in PatchedContent.AllLevelSceneNames)
                DebugHelper.Log("Loaded SceneName: " + loadedSceneName, DebugType.Developer);
        }
        */
        internal static void InitializeBundles()
        {
            foreach (ExtendedMod extendedMod in PatchedContent.ExtendedMods)
            {
                foreach (ExtendedLevel extendedLevel in extendedMod.ExtendedLevels) // TODO: Null checks?
                {
                    extendedLevel.ContentType = ContentType.Custom;
                    extendedLevel.Initialize(generateTerminalAssets: true);
                    PatchedContent.ExtendedLevels.Add(extendedLevel);
                }
                foreach (ExtendedDungeonFlow extendedDungeonFlow in extendedMod.ExtendedDungeonFlows)
                {
                    extendedDungeonFlow.ContentType = ContentType.Custom;
                    extendedDungeonFlow.Initialize();
                    PatchedContent.ExtendedDungeonFlows.Add(extendedDungeonFlow);
                }
                foreach (ExtendedItem extendedItem in extendedMod.ExtendedItems)
                {
                    extendedItem.ContentType = ContentType.Custom;
                    extendedItem.Initialize();
                    PatchedContent.ExtendedItems.Add(extendedItem);
                }
                foreach (ExtendedEnemyType extendedEnemyType in extendedMod.ExtendedEnemyTypes)
                {
                    extendedEnemyType.ContentType = ContentType.Custom;
                    extendedEnemyType.Initialize();
                    PatchedContent.ExtendedEnemyTypes.Add(extendedEnemyType);
                }
                foreach (ExtendedWeatherEffect extendedWeatherEffect in extendedMod.ExtendedWeatherEffects)
                    PatchedContent.ExtendedWeatherEffects.Add(extendedWeatherEffect);
                foreach (ExtendedBuyableVehicle extendedBuyableVehicle in extendedMod.ExtendedBuyableVehicles)
                {
                    extendedBuyableVehicle.ContentType = ContentType.Custom;
                    extendedBuyableVehicle.Initialize();
                    PatchedContent.ExtendedBuyableVehicles.Add(extendedBuyableVehicle);
                }
                foreach (ExtendedUnlockableItem extendedUnlockableItem in extendedMod.ExtendedUnlockableItems)
                {
                    extendedUnlockableItem.ContentType = ContentType.Custom;
                    extendedUnlockableItem.Initialize();
                    PatchedContent.ExtendedUnlockableItems.Add(extendedUnlockableItem);
                }
                foreach (ExtendedFootstepSurface extendedFootstepSurface in extendedMod.ExtendedFootstepSurfaces)
                {
                    extendedFootstepSurface.ContentType = ContentType.Custom;
                    extendedFootstepSurface.Initialize();
                    PatchedContent.ExtendedFootstepSurfaces.Add(extendedFootstepSurface);
                }
                foreach (ExtendedContent content in extendedMod.ExtendedContents)
                {
                    _ = content.ContentTags.RemoveAll(static tag => string.Equals(tag.contentTagName, ExtendedMod.CustomContentTag.contentTagName, StringComparison.OrdinalIgnoreCase)
                        || string.Equals(tag.contentTagName, ExtendedMod.VanillaContentTag.contentTagName, StringComparison.OrdinalIgnoreCase));
                    content.ContentTags.Insert(0, ExtendedMod.CustomContentTag); // Add Custom ContentTag to the start.
                }
            }
            //DebugHelper.DebugAllLevels();
        }

        internal static void CreateVanillaExtendedLevels(StartOfRound startOfRound)
        {
            DebugHelper.Log("Creating ExtendedLevels For Vanilla SelectableLevels", DebugType.Developer);

            foreach (SelectableLevel selectableLevel in startOfRound.levels)
            {
                ExtendedLevel extendedLevel = ExtendedLevel.Create(selectableLevel);
                extendedLevel.UseTerrainFootsteps = selectableLevel.name.StartsWith("Vow", StringComparison.Ordinal)
                    || selectableLevel.name.StartsWith("March", StringComparison.Ordinal)
                    || selectableLevel.name.StartsWith("Adamance", StringComparison.Ordinal);

                foreach (CompatibleNoun compatibleRouteNoun in TerminalManager.routeKeyword.compatibleNouns)
                    if (compatibleRouteNoun.noun.name.Contains(ExtendedLevel.GetNumberlessPlanetName(selectableLevel), StringComparison.Ordinal))
                    {
                        extendedLevel.RouteNode = compatibleRouteNoun.result;
                        extendedLevel.RouteConfirmNode = compatibleRouteNoun.result.terminalOptions[1].result;
                        extendedLevel.RoutePrice = compatibleRouteNoun.result.itemCost;
                        break;
                    }
                PatchedContent.AllLevelSceneNames.Add(extendedLevel.SelectableLevel.sceneName);
                extendedLevel.Initialize(generateTerminalAssets: false);
                extendedLevel.name = extendedLevel.NumberlessPlanetName + "ExtendedLevel";
                extendedLevel.ContentTags.Add(ExtendedMod.VanillaContentTag);
                PatchedContent.VanillaMod.RegisterExtendedContent(extendedLevel);
                PatchedContent.ExtendedLevels.Add(extendedLevel);
            }
        }

        internal static void CreateVanillaExtendedDungeonFlows()
        {
            DebugHelper.Log("Creating ExtendedDungeonFlows For Vanilla DungeonFlows", DebugType.Developer);

            if (Patches.RoundManager.dungeonFlowTypes != null)
                foreach (IndoorMapType indoorMapType in Patches.RoundManager.dungeonFlowTypes)
                    CreateVanillaExtendedDungeonFlow(indoorMapType);
            else
                DebugHelper.Log("Error! RoundManager dungeonFlowTypes Array Was Null!", DebugType.User);
        }

        internal static void CreateVanillaExtendedItems()
        {
            foreach (Item scrapItem in OriginalContent.Items)
            {
                ExtendedItem newExtendedVanillaItem = ExtendedItem.Create(scrapItem);
                newExtendedVanillaItem.IsBuyableItem = false;
                newExtendedVanillaItem.ContentTags.Add(ExtendedMod.VanillaContentTag);
                PatchedContent.VanillaMod.RegisterExtendedContent(newExtendedVanillaItem);
                PatchedContent.ExtendedItems.Add(newExtendedVanillaItem);
            }

            Terminal terminal = Patches.Terminal;
            for (int i = 0; i < terminal.buyableItemsList.Length; i++)
            {
                ExtendedItem newExtendedVanillaItem = ExtendedItem.Create(terminal.buyableItemsList[i]);
                newExtendedVanillaItem.IsBuyableItem = true;
                foreach (CompatibleNoun compatibleNoun in TerminalManager.buyKeyword.compatibleNouns)
                    if (compatibleNoun.result.buyItemIndex == i)
                    {
                        newExtendedVanillaItem.BuyNode = compatibleNoun.result;
                        newExtendedVanillaItem.BuyConfirmNode = compatibleNoun.result.terminalOptions[0].result;
                        foreach (CompatibleNoun infoCompatibleNoun in TerminalManager.routeInfoKeyword.compatibleNouns)
                            if (string.Equals(infoCompatibleNoun.noun.word, compatibleNoun.noun.word, StringComparison.Ordinal))
                                newExtendedVanillaItem.BuyInfoNode = infoCompatibleNoun.result;
                    }
                newExtendedVanillaItem.ContentTags.Add(ExtendedMod.VanillaContentTag);
                PatchedContent.VanillaMod.RegisterExtendedContent(newExtendedVanillaItem);
                PatchedContent.ExtendedItems.Add(newExtendedVanillaItem);
            }
        }

        internal static void CreateVanillaExtendedEnemyTypes()
        {
            foreach (EnemyType enemyType in OriginalContent.Enemies)
            {
                ExtendedEnemyType newExtendedEnemyType = ExtendedEnemyType.Create(enemyType);

                ScanNodeProperties[] allEnemyScanNodes = newExtendedEnemyType.EnemyType.enemyPrefab.GetComponentsInChildren<ScanNodeProperties>(includeInactive: true);
                ScanNodeProperties enemyScanNode = Array.Find(allEnemyScanNodes, scanNode => (scanNode.creatureScanID >= 0) && (scanNode.creatureScanID < Patches.Terminal.enemyFiles.Count));
                if (enemyScanNode != null)
                {
                    newExtendedEnemyType.ScanNodeProperties = enemyScanNode;
                    newExtendedEnemyType.EnemyID = enemyScanNode.creatureScanID;
                    newExtendedEnemyType.EnemyInfoNode = Patches.Terminal.enemyFiles[enemyScanNode.creatureScanID];
                    if (newExtendedEnemyType.EnemyInfoNode != null)
                    {
                        newExtendedEnemyType.InfoNodeVideoClip = newExtendedEnemyType.EnemyInfoNode.displayVideo;
                        newExtendedEnemyType.InfoNodeDescription = newExtendedEnemyType.EnemyInfoNode.displayText;
                    }
                    newExtendedEnemyType.EnemyDisplayName = enemyScanNode.headerText;
                }
                if (string.IsNullOrEmpty(newExtendedEnemyType.EnemyDisplayName))
                    newExtendedEnemyType.EnemyDisplayName = enemyType.enemyName;

                newExtendedEnemyType.ContentTags.Add(ExtendedMod.VanillaContentTag);
                PatchedContent.VanillaMod.RegisterExtendedContent(newExtendedEnemyType);
                PatchedContent.ExtendedEnemyTypes.Add(newExtendedEnemyType);
            }
        }

        internal static void CreateVanillaExtendedWeatherEffects(TimeOfDay timeOfDay)
        {
            for (int i = -1; i < timeOfDay.effects.Length; i++)
            {
                LevelWeatherType weatherType = (LevelWeatherType)i;
                WeatherEffect weatherEffect = (i >= 0) ? timeOfDay.effects[i] : null;

                ExtendedWeatherEffect extendedEffect = ExtendedWeatherEffect.Create(weatherType, weatherEffect, $"{weatherType}");
                extendedEffect.ContentTags.Add(ExtendedMod.VanillaContentTag);
                PatchedContent.VanillaMod.ExtendedWeatherEffects.Add(extendedEffect);
                PatchedContent.ExtendedWeatherEffects.Add(extendedEffect);
            }
        }

        internal static void CreateVanillaExtendedDungeonFlow(IndoorMapType indoorMapType)
        {
            if (indoorMapType.dungeonFlow == null)
            {
                DebugHelper.LogError("Vanilla DungeonFlow In RoundManager dungeonFlowTypes Array Was Null!", DebugType.User);
                return;
            }

            string dungeonName = indoorMapType.dungeonFlow.name;
            ExtendedDungeonFlow extendedDungeonFlow = ExtendedDungeonFlow.Create(indoorMapType.dungeonFlow, indoorMapType.firstTimeAudio, indoorMapType.restrictBounds, indoorMapType.cullingTileDepth);
            extendedDungeonFlow.DungeonName = dungeonName.StartsWith("Level1", StringComparison.Ordinal) ? "Facility"
                : dungeonName.StartsWith("Level2", StringComparison.Ordinal) ? "Haunted Mansion"
                : dungeonName.StartsWith("Level3", StringComparison.Ordinal) ? "Mineshaft"
                : dungeonName.StartsWith("Level4", StringComparison.Ordinal) ? "Aquarium" // What if I call it though...
                : "Unknown";
            extendedDungeonFlow.DungeonName += dungeonName.EndsWith("ExtraLarge", StringComparison.Ordinal) ? "ExtraLarge"
                : dungeonName.EndsWith("3Exits", StringComparison.Ordinal) ? "3Exits"
                : string.Empty;
            extendedDungeonFlow.ContentTags.Add(ExtendedMod.VanillaContentTag);
            extendedDungeonFlow.Initialize();
            PatchedContent.VanillaMod.RegisterExtendedContent(extendedDungeonFlow);
            PatchedContent.ExtendedDungeonFlows.Add(extendedDungeonFlow);

            if (extendedDungeonFlow.DungeonID == -1)
                DungeonManager.RefreshDungeonFlowIDs();
            //Gotta assign the right audio later.
        }

        internal static void CreateVanillaExtendedBuyableVehicles()
        {
            foreach (BuyableVehicle vanillaBuyableVehicle in Patches.Terminal.buyableVehicles)
                CreateVanillaExtendedBuyableVehicle(vanillaBuyableVehicle);
        }

        internal static void CreateVanillaExtendedBuyableVehicle(BuyableVehicle buyableVehicle)
        {
            ExtendedBuyableVehicle newExtendedVanillaBuyableVehicle = ExtendedBuyableVehicle.Create(buyableVehicle);
            newExtendedVanillaBuyableVehicle.ContentTags.Add(ExtendedMod.VanillaContentTag);
            PatchedContent.VanillaMod.RegisterExtendedContent(newExtendedVanillaBuyableVehicle);
            PatchedContent.ExtendedBuyableVehicles.Add(newExtendedVanillaBuyableVehicle);
        }

        internal static void CreateVanillaExtendedUnlockableItems()
        {
            foreach (UnlockableItem vanillaUnlockableItem in OriginalContent.UnlockableItems)
                CreateVanillaExtendedUnlockableItem(vanillaUnlockableItem);

            if (TerminalManager.buyKeyword == null) return;

            List<UnlockableItem> unlockableItems = (Patches.StartOfRound == null || Patches.StartOfRound.unlockablesList == null) ? null
                : Patches.StartOfRound.unlockablesList.unlockables;
            if (unlockableItems == null) return;

            foreach (CompatibleNoun compatibleNoun in TerminalManager.buyKeyword.compatibleNouns)
            {
                TerminalNode node = compatibleNoun?.result;
                if (node == null || node.shipUnlockableID < 0 || node.shipUnlockableID >= unlockableItems.Count) continue;

                UnlockableItem unlockableItem = unlockableItems[node.shipUnlockableID];
                if (unlockableItem == null) continue;

                ExtendedUnlockableItem extendedUnlockableItem = PatchedContent.ExtendedUnlockableItems.Find(i => i.UnlockableItem == unlockableItem);
                if (extendedUnlockableItem == null)
                {
                    continue;
                }

                if (node.terminalOptions?.Length == 2)
                {
                    extendedUnlockableItem.BuyNode = node;

                    if (!unlockableItem.alreadyUnlocked)
                        extendedUnlockableItem.BuyConfirmNode = node.terminalOptions[0]?.result;

                    extendedUnlockableItem.ItemCost = (extendedUnlockableItem.BuyConfirmNode == null) ? node.itemCost
                        : extendedUnlockableItem.BuyConfirmNode.itemCost;
                }
            }
        }

        internal static void CreateVanillaExtendedUnlockableItem(UnlockableItem unlockableItem)
        {
            ExtendedUnlockableItem newExtendedVanillaUnlockableItem = ExtendedUnlockableItem.Create(unlockableItem);
            newExtendedVanillaUnlockableItem.ContentTags.Add(ExtendedMod.VanillaContentTag);
            newExtendedVanillaUnlockableItem.Initialize();
            PatchedContent.VanillaMod.RegisterExtendedContent(newExtendedVanillaUnlockableItem);
            PatchedContent.ExtendedUnlockableItems.Add(newExtendedVanillaUnlockableItem);
        }

        internal static void CreateVanillaExtendedFootstepSurfaces()
        {
            for (int footstepIndex = 0; footstepIndex < OriginalContent.FootstepSurfaces.Count; footstepIndex++)
            {
                FootstepSurface vanillaFootstepSurface = OriginalContent.FootstepSurfaces[footstepIndex];
                if (vanillaFootstepSurface == null) continue;

                bool allowSinking = footstepIndex is 1 or 4 or 7 or 8; // Gravel, Grass, Tiles, Snow
                // TODO: Natural surface tags?
                TerrainWithIndices[] terrainWithIndices = footstepIndex switch
                {
                    // Grass:
                    4 => [new("VowTerrain", 0, 1), new("MarchTerrainNew", 0, 2), new("ConstancyTerrain", 0, 2)],
                    // Rock:
                    5 => [new("VowTerrain", 2), new("MarchTerrainNew", 1), new("ConstancyTerrain", 1)],
                    _ => null,
                };
                CreateVanillaExtendedFootstepSurface(OriginalContent.FootstepSurfaces[footstepIndex], allowSinking, terrainWithIndices);
            }
        }

        internal static void CreateVanillaExtendedFootstepSurface(FootstepSurface footstepSurface, bool allowSinking, TerrainWithIndices[] associatedTerrains)
        {
            ExtendedFootstepSurface newExtendedFootstepSurface = ExtendedFootstepSurface.Create(footstepSurface, allowSinking, associatedTerrains);
            newExtendedFootstepSurface.ContentTags.Add(ExtendedMod.VanillaContentTag);
            newExtendedFootstepSurface.Initialize();
            PatchedContent.VanillaMod.RegisterExtendedContent(newExtendedFootstepSurface);
            PatchedContent.ExtendedFootstepSurfaces.Add(newExtendedFootstepSurface);
        }

        internal static bool NetworkRegisterDungeonContent(ExtendedDungeonFlow extendedDungeonFlow, NetworkManager networkManager)
        {
            HashSet<GameObject> registeredPrefabs = [];
            foreach (IndoorMapHazard indoorMapHazard in extendedDungeonFlow.IndoorMapHazards)
            {
                if (indoorMapHazard == null || indoorMapHazard.hazardType == null || indoorMapHazard.hazardType.prefabToSpawn == null
                    || registeredPrefabs.Contains(indoorMapHazard.hazardType.prefabToSpawn)) continue;

                if (!indoorMapHazard.hazardType.prefabToSpawn.TryGetComponent(out NetworkObject _))
                    indoorMapHazard.hazardType.prefabToSpawn.AddComponent<NetworkObject>();
                LethalLevelLoaderNetworkManager.RegisterNetworkPrefab(indoorMapHazard.hazardType.prefabToSpawn);
                registeredPrefabs.Add(indoorMapHazard.hazardType.prefabToSpawn);
            }

            string debugString = "Automatically Registered The Following IndoorMapHazards In " + extendedDungeonFlow.name + ": ";
            foreach (GameObject debug in registeredPrefabs)
                debugString += debug.name + ", ";
            DebugHelper.Log(debugString, DebugType.Developer);

            if (extendedDungeonFlow == null)
            {
                DebugHelper.LogError("Cannot Network Register Null ExtendedDungeonFlow!", DebugType.User);
                return false;
            }
            if (extendedDungeonFlow.DungeonFlow == null)
            {
                DebugHelper.LogError("Cannot Network Register ExtendedDungeonFlow: " + extendedDungeonFlow.name + " Due To Null DungeonFlow!", DebugType.User);
                return false;
            }

            HashSet<GameObject> restoredPrefabs = [];
            foreach (SpawnSyncedObject spawnSyncedObject in extendedDungeonFlow.DungeonFlow.GetSpawnSyncedObjects(extendedDungeonFlow.AllTiles))
            {
                if (spawnSyncedObject == null || spawnSyncedObject.spawnPrefab == null || registeredPrefabs.Contains(spawnSyncedObject.spawnPrefab))
                    continue;
                if (ContentRestorer.TryRestoreSpawnSyncedObject(spawnSyncedObject))
                {
                    restoredPrefabs.Add(spawnSyncedObject.spawnPrefab);
                    continue;
                }
                spawnSyncedObject.spawnPrefab.TryAddComponent<NetworkObject>();
                LethalLevelLoaderNetworkManager.RegisterNetworkPrefab(spawnSyncedObject.spawnPrefab);
                registeredPrefabs.Add(spawnSyncedObject.spawnPrefab);
            }

            debugString = "Automatically Restored The Following SpawnablePrefabs In " + extendedDungeonFlow.DungeonFlow.name + ": ";
            foreach (GameObject debug in restoredPrefabs)
                debugString += debug.name + ", ";
            DebugHelper.Log(debugString, DebugType.Developer);
            debugString = "Automatically Registered The Following SpawnablePrefabs In " + extendedDungeonFlow.DungeonFlow.name + ": ";
            foreach (GameObject debug in registeredPrefabs)
                debugString += debug.name + ", ";
            DebugHelper.Log(debugString, DebugType.Developer);

            return true;
        }

        /* internal static void CreateLoadingBundlesHeaderText(PreInitSceneScript preInitSceneScript)
        {
            GameObject newHeader = Instantiate(preInitSceneScript.headerText.gameObject, preInitSceneScript.headerText.transform.parent);
            RectTransform newHeaderRectTransform = newHeader.GetComponent<RectTransform>();
            TextMeshProUGUI newHeaderText = newHeader.GetComponent<TextMeshProUGUI>();

            newHeaderRectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            newHeaderRectTransform.anchorMax = new Vector2(0.0f, 0.0f);
            newHeaderRectTransform.offsetMin = new Vector2(0, -150);
            newHeaderRectTransform.offsetMax = new Vector2(0, -150);
            newHeaderRectTransform.anchoredPosition = new Vector2(0, -150);
            if (CurrentLoadingStatus != LoadingStatus.Inactive)
                newHeaderText.text = "Loading Bundles: " + assetBundles.First().Key + " (" + BundlesFinishedLoadingCount + " // " + assetBundles.Count + ")";
            else
                newHeaderText.text = "Loading Bundles: " + " (" + (assetBundles.Count - (assetBundles.Count - BundlesFinishedLoadingCount)) + " // " + assetBundles.Count + ")";
            newHeaderText.color = new Color(0.641f, 0.641f, 0.641f, 1);
            newHeaderText.fontSize = 20;
            //newHeaderRectTransform.sizeDelta = new Vector2(400, 47);
            newHeaderText.overflowMode = TextOverflowModes.Overflow;
            newHeaderText.enableWordWrapping = false;
            newHeaderText.alignment = TextAlignmentOptions.Center;

            loadingBundlesHeaderText = newHeaderText;

            onBundleFinishedLoading += UpdateLoadingBundlesHeaderText;
        }

        internal static void UpdateLoadingBundlesHeaderText(AssetBundle _)
        {
            if (loadingBundlesHeaderText != null)
            {
                if (CurrentLoadingStatus != LoadingStatus.Inactive)
                    loadingBundlesHeaderText.text = "Loading Bundles: " + assetBundles.First().Key + " " + "(" + (assetBundles.Count - (assetBundles.Count - BundlesFinishedLoadingCount)) + " // " + assetBundles.Count + ")";
                else
                    loadingBundlesHeaderText.text = "Loaded Bundles: " + " (" + (assetBundles.Count - (assetBundles.Count - BundlesFinishedLoadingCount)) + " // " + assetBundles.Count + ")";
            }
        } */
    }
}
