using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace GKTechBooks
{
    /// <summary>
    /// Using a tech book drops its points as orbs to pick up, instead of adding them straight to the total.
    /// The game's "collect points" achievements only count orbs, so book points now count too.
    /// </summary>
    [BepInPlugin("gktechbooks.books", "GK Tech Books", "0.1.0")]
    public class Plugin : BaseUnityPlugin
    {
        public static ManualLogSource Log;
        public static ConfigEntry<bool> CfgEnabled;

        void Awake()
        {
            Log = Logger;
            CfgEnabled = Config.Bind("General", "Enabled", true, "Tech books drop their points as orbs, which count towards the achievements.");
            new Harmony("gktechbooks.books").PatchAll();
            Log.LogInfo("GK Tech Books 0.1.0 loaded.");
        }

        /// <summary>The red, green and blue books, and their "Great book" versions.</summary>
        public static bool IsTechBook(Item item) => item?.id != null && item.id.StartsWith("techbook_", StringComparison.Ordinal);

        public static void SpawnOrbs(int r, int g, int b)
        {
            var spawner = GUIElements.me.tech_points_spawner.Copy(MainGame.me.world_root);
            spawner.transform.position = MainGame.me.player.tf.position;
            // the game spawns ten a second; a big book shouldn't take longer than a few seconds
            spawner.period = Mathf.Min(spawner.period, 2.5f / Mathf.Max(1, r + g + b));
            spawner.Spawn(r, g, b);
        }
    }

    /// <summary>Let the book do whatever it does, then swap the points it added for the same number of orbs.</summary>
    [HarmonyPatch(typeof(Item), nameof(Item.UseItem))]
    static class BookDropsOrbs
    {
        static readonly string[] Ids = { "r", "g", "b" };

        static void Prefix(Item __instance, out float[] __state)
        {
            __state = null;
            if (!Plugin.CfgEnabled.Value || !Plugin.IsTechBook(__instance)) return;
            var p = MainGame.me?.player;
            if (p == null) return;
            __state = new[] { p.GetParam("r"), p.GetParam("g"), p.GetParam("b") };
        }

        static void Postfix(Item __instance, float[] __state)
        {
            if (__state == null) return;
            var p = MainGame.me.player;
            var gain = new int[3];
            for (int i = 0; i < 3; i++) gain[i] = Mathf.Max(0, Mathf.RoundToInt(p.GetParam(Ids[i]) - __state[i]));
            if (gain[0] + gain[1] + gain[2] == 0) { Plugin.Log.LogWarning(__instance.id + " gave no points directly; left as is."); return; }
            try { Plugin.SpawnOrbs(gain[0], gain[1], gain[2]); }
            catch (Exception e) { Plugin.Log.LogWarning("Could not drop orbs, points were added normally: " + e.Message); return; }
            for (int i = 0; i < 3; i++) if (gain[i] > 0) p.AddToParams(Ids[i], -gain[i]);
            Plugin.Log.LogInfo(__instance.id + ": dropped " + gain[0] + " red, " + gain[1] + " green, " + gain[2] + " blue.");
        }
    }
}
