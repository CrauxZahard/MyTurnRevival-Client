// Import step 6f: heroes of our own. content/native/heroes/<hero>/Assets/** (Unity files with their .meta, made by
// tools/make_char_art.py) are copied into native/Assets, and their bundles are added to the bundle map. The import wipes
// native/Assets/hotres first, so these cannot live there. Bundles follow the rip's naming: one bundle for the character
// folder (assets/hotres/char/char_h052_s0), one per picture under sglpic.
// Battleground boards of our own (content/native/battlegrounds/<stage>/Assets/**, made by StageBoards) come in the same way,
// one bundle per board folder.
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Revival.Pipeline
{
    public static partial class Import
    {
        static void StepContentHeroes()
        {
            int nFiles = 0, nBundles = 0;
            var owners = new[] { CONTENT + "/native/heroes", CONTENT + "/native/battlegrounds" }
                .Where(Directory.Exists)
                .SelectMany(d => ImportIo.SortPaths(Directory.GetDirectories(d).Select(x => x.Replace('\\', '/')).ToList()));
            foreach (string hero in owners)
            {
                string root = hero + "/Assets";
                if (!Directory.Exists(root)) continue;
                var byBundle = new SortedDictionary<string, List<object>>(System.StringComparer.Ordinal);
                foreach (string f in ImportIo.SortPaths(ImportIo.Walk(root)))
                {
                    string rel = ImportIo.Rel(root, f);                         // hotres/char/char_h052_s0/X.png(.meta)
                    ImportIo.Copy(f, ASSETS + "/" + rel);
                    nFiles++;
                    if (rel.EndsWith(".meta")) continue;
                    string[] parts = rel.Split('/');                            // hotres, char, char_h052_s0, file
                    string bundle = parts.Length >= 4 && (parts[1] == "char" || parts[1] == "battleground")
                        ? string.Join("/", parts.Take(3)).ToLowerInvariant() + ".bundle"
                        : rel.Substring(0, rel.LastIndexOf('.')).ToLowerInvariant() + ".bundle";
                    if (!byBundle.TryGetValue("assets/" + bundle, out var list)) byBundle["assets/" + bundle] = list = new List<object>();
                    list.Add("Assets/" + rel);
                }
                foreach (var kv in byBundle) { bundleMap[kv.Key] = kv.Value; nBundles++; }
            }
            Pipe.Log($"heroes and boards of our own: {nFiles} files, {nBundles} bundles (content/native/heroes, content/native/battlegrounds)");
        }
    }
}
