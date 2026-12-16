// Checks of the battle map list and the saved choice (Revival.Game.Battle.BattleMaps):
//   Unity.exe -batchmode -quit -projectPath native -executeMethod Revival.Pipeline.BattleMapChecks.Run -logFile <log>
using System.IO;
using System.Linq;
using Revival.Game.Battle;
using UnityEditor;
using UnityEngine;

namespace Revival.Pipeline
{
    public static class BattleMapChecks
    {
        [MenuItem("Revival/Checks/Battle Maps")]
        public static void Run()
        {
            Equal("basic,christmas,christmas_stage", string.Join(",", BattleMaps.All.Select(m => m.Id)), "ids");
            Equal("Basic,Christmas,Christmas Stage", string.Join(",", BattleMaps.All.Select(m => m.Title)), "titles");
            Equal("basic", BattleMaps.Find(null).Id, "no id");
            Equal("basic", BattleMaps.Find("battleground_magic").Id, "unknown id");
            foreach (BattleMap m in BattleMaps.All)
            {
                Exists(m.ScenePath);
                if (m.CurtainPath.Length > 0) Exists(m.CurtainPath);
            }

            bool had = PlayerPrefs.HasKey(BattleMaps.PrefsKey);
            string before = PlayerPrefs.GetString(BattleMaps.PrefsKey);
            try
            {
                PlayerPrefs.DeleteKey(BattleMaps.PrefsKey);
                Equal("basic", BattleMaps.Selected.Id, "nothing saved");
                BattleMaps.Select("christmas_stage");
                Equal("christmas_stage", BattleMaps.Selected.Id, "saved");
                BattleMaps.Select("nope");
                Equal("basic", BattleMaps.Selected.Id, "unknown selection");
                PlayerPrefs.SetString(BattleMaps.PrefsKey, "gone");
                Equal("basic", BattleMaps.Selected.Id, "saved map that no longer exists");
            }
            finally
            {
                if (had) PlayerPrefs.SetString(BattleMaps.PrefsKey, before);
                else PlayerPrefs.DeleteKey(BattleMaps.PrefsKey);
                PlayerPrefs.Save();
            }
            Pipe.Log("battle map checks: passed");
        }

        static void Exists(string path)
        {
            if (!File.Exists(Pipe.Native + "/" + path)) Pipe.Fail("battle maps: no file " + path);
        }

        static void Equal(string want, string got, string what)
        {
            if (want != got) Pipe.Fail($"battle maps, {what}: want '{want}', got '{got}'");
        }
    }
}
