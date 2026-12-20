using HarmonyLib;
using System;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityModManagerNet;

namespace DT4000.Importer
{
    public static class Main
    {
        public static UnityModManager.ModEntry? mod;

        public static Settings Settings { get; private set; }

        private static bool Load(UnityModManager.ModEntry modEntry)
        {
            Harmony? harmony = null;

            try
            {
                try
                {
                    Settings = Settings.Load<Settings>(modEntry);
                }
                catch
                {
                    LogWarning("Unable to load mod settings. Using defaults instead.");
                    Settings = new Settings();
                }
                mod = modEntry;

                string typesPath = Path.Combine(modEntry.Path, "DT4000.Types.dll");
                Assembly typesAssembly = Assembly.LoadFrom(typesPath);
                DebugLog($"Loaded assembly {typesAssembly.FullName}");

                ComponentMapper.Register(
                    Assembly.GetExecutingAssembly()
                );

                modEntry.OnGUI = Settings.DrawGUI;
                modEntry.OnSaveGUI = Settings.Save;

                harmony = new Harmony(modEntry.Info.Id);
                harmony.PatchAll(Assembly.GetExecutingAssembly());
                DebugLog("Attempting patch.");
            }
            catch (Exception ex)
            {
                modEntry.Logger.LogException($"Failed to load {modEntry.Info.DisplayName}:", ex);
                harmony?.UnpatchAll(modEntry.Info.Id);
                return false;
            }

            return true;
        }

        public static void DebugLog(string message)
        {
            if (Settings.isLoggingEnabled)
                mod?.Logger.Log(message);
        }

        public static void LogError(string message)
        {
            Debug.LogError("[CATS DT4000] " + message);
        }

        public static void LogWarning(string message)
        {
            if (Settings.isLoggingEnabled)
            {
                Debug.LogWarning("[CATS DT4000] " + message);
            }
        }
    }
}
