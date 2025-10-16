```
input
 ├── bundles
 │    ├── bundle_windows2019
 │    ├── bundle_windows2021
 │    ├── takeover_windows2019
 │    └── takeover_windows2021
 ├── maps
 │    ├── (your maps here).zip
 │    └── (names irrelevant, script will rename them).zip
 └── mods
      ├── (your mods here).zip
      └── (this folder likely unnecessary, all mods can be downloaded from github or beatmods).zip
SynapseZipping.exe
```

`appsettings.json`:
```json5
{
  "General": {
    "GameVersion2019": "1.29.1", // comma separated game versions for 2019
    "GameVersion2021": "1.34.2,1.37.1,1.39.1,1.40.0", // comma separated game versions for 2021
    "BaseUrl": "https://cdn.synapse.totalbs.dev" // base url for all download links
  },
  "Maps": {
    "ZipFullMaps": false // optionally create zips of maps with all bundles included. useful for manually sharing playtest versions of maps
  },
  "Mods": {
    "ZipCombinedMods": false, // optionally combine zips of all mods used for each game version. used for the exsii.totalbs.dev website
    "Github": {
      "Repos": [ // optional repos to look for releases. needed for synapse as it is not approved on beatmods.
        "Aeroluna/CustomJSONData",
        "Aeroluna/Heck",
        "Aeroluna/Vivify",
        "Aeroluna/Synapse"
      ],
      "Token": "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" // optional bearer token for accessing private repos. leave blank if not necessary.
    },
    "RequiredMods": { // mods required for each game version.
      "1.29.1": [
        "BeatSaberMarkupLanguage",
        "Ini Parser",
        "BS Utils",
        "CustomJSONData",
        "SongCore",
        "SiraUtil",
        "Heck",
        "LookupID",
        "Chroma",
        "NoodleExtensions",
        "Vivify",
        "AudioLink",
        "Synapse",
        "CameraUtils"
      ],
      "1.34.2": [
        "BeatSaberMarkupLanguage",
        "Ini Parser",
        "BS Utils",
        "CustomJSONData",
        "SongCore",
        "SiraUtil",
        "Heck",
        "LookupID",
        "Chroma",
        "NoodleExtensions",
        "Vivify",
        "AudioLink",
        "Synapse",
        "CameraUtils",
        "AssetBundleLoadingTools",
        "System.IO.Compression",
        "System.IO.Compression.FileSystem"
      ],
      "1.37.1": [
        "BeatSaberMarkupLanguage",
        "CustomJSONData",
        "SongCore",
        "SiraUtil",
        "Heck",
        "LookupID",
        "Chroma",
        "NoodleExtensions",
        "Vivify",
        "AudioLink",
        "Synapse",
        "CameraUtils",
        "AssetBundleLoadingTools",
        "System.IO.Compression",
        "System.IO.Compression.FileSystem"
      ],
      "1.39.1": [
        "BeatSaberMarkupLanguage",
        "CustomJSONData",
        "SongCore",
        "SiraUtil",
        "Heck",
        "LookupID",
        "Chroma",
        "NoodleExtensions",
        "Vivify",
        "AudioLink",
        "Synapse",
        "CameraUtils",
        "AssetBundleLoadingTools",
        "System.IO.Compression",
        "System.IO.Compression.FileSystem"
      ],
      "1.40.3": [
        "BeatSaberMarkupLanguage",
        "CustomJSONData",
        "SongCore",
        "SiraUtil",
        "Heck",
        "LookupID",
        "Chroma",
        "NoodleExtensions",
        "Vivify",
        "AudioLink",
        "Synapse",
        "CameraUtils",
        "AssetBundleLoadingTools",
        "System.IO.Compression",
        "System.IO.Compression.FileSystem"
      ]
    }
  }
}
```
