//! The Christmas skins of Winter Guard ("Yuletide Guard"), Frostmage ("Silent Night") and Squire ("Nutcracker Guard"): rows, texts, art (tools/make_xmas_skins.py).
use crate::cfg::{base_table, row, rows};
use crate::jx::Jx;
use crate::tests_aether::missing_assets;
use serde_json::Value;

/// (skin, hero, classic skin, item, art name, art folder)
const SKINS: [(i64, i64, i64, i64, &str, &str); 3] =
    [(1100092, 110009, 1100090, 120399, "H012_S2_X0", "h012"), (1100163, 110016, 1100160, 120472, "H020_S1_X0", "h020"),
     (1100016, 110001, 1100010, 120473, "H001_S2_X0", "h001")];

#[test]
fn rows_and_texts() {
    for (id, hero, classic, item_id, art, _) in SKINS {
        let (skin, base, item) = (row("Cfg_HeroSkin_Json", id), row("Cfg_HeroSkin_Json", classic), row("Cfg_Item_Json", item_id));
        assert_eq!((skin.gi("heroId"), skin.gi("isActive"), skin.gi("itemId")), (hero, 1, item_id));
        assert_eq!(row("Cfg_HeroStory_Json", id).gi("heroId"), hero);
        assert!(base_table("Cfg_Item_Json").get(item_id.to_string().as_str()).is_none(), "item id is new");
        assert_eq!((item.gi("itemType"), item.gi("para1")), (8, id));
        assert!(skin.gs("model").ends_with(&format!("Char_{art}_Bip.prefab")));
        for v in ["readyVoice_vlanguage", "dieVoice_vlanguage", "hit1Voice_vlanguage"] { assert_eq!(skin.g(v), base.g(v), "the hero keeps the voice"); }
        for k in [skin.g("skinName_language"), skin.g("tips_language"), item.g("itemName_language"), item.g("itemDesc_language"), item.g("itemUnlock_language")] {
            let text = row("Cfg_Language_Json", crate::jx::text(k));
            for lang in ["zh", "zht", "en", "ja", "de"] { assert!(!text.gs(lang).is_empty(), "{k} {lang}"); }
        }
        assert_eq!(rows("Cfg_HeroSkin_Json").iter().filter(|r| r.gi("order") == skin.gi("order")).count(), 1, "order of {id}");
    }
}

/// Every effect of the hero's own skills has its Christmas version where the client looks for it (SkinModel.FindSkinForCfg).
#[test]
fn skill_effects_have_a_christmas_version() {
    for (id, hero, _, _, art, dir) in SKINS {
        let skin = row("Cfg_HeroSkin_Json", id);
        let (index, hero_art) = (skin.gi("skillIndex"), art.split('_').next().unwrap());
        assert_eq!(format!("{hero_art}_S{}_X{}", skin.gi("skillIndex1"), skin.gi("skillIndex2")), art);
        let default = format!("Char_{hero_art}_S0_X0");
        let skills: Vec<Value> = rows("Cfg_SkillDefine_Json").into_iter().filter(|s| s.gi("owner") == hero).collect();
        let hits: Vec<Value> = rows("Cfg_SkillEffect_Json").into_iter().filter(|e| e.g("hitFx").to_string().contains(&default)).collect();
        let mut n = 0;
        for (r, field) in skills.iter().flat_map(|s| ["skillFx", "leftFx", "rightFx"].map(|f| (s, f))).chain(hits.iter().map(|e| (e, "hitFx"))) {
            let list: Vec<String> = r.g(field).as_array().map(|l| l.iter().map(|v| v.as_str().unwrap_or("").to_string()).collect()).unwrap_or_default();
            let Some(first) = list.first().filter(|p| p.contains(&default)) else { continue };
            assert!(list.get(index as usize).map_or(true, |p| p.is_empty()), "{field}: entry {index} would win over the name rule");
            let file = first.rsplit_once('/').unwrap().1.replace(&default, &format!("Char_{art}"));
            let folder = format!("char_{}", art.rsplit_once('_').unwrap().0.to_lowercase());
            let path = format!("{}/../content/native/heroes/{dir}/Assets/hotres/char/{folder}/{file}", env!("CARGO_MANIFEST_DIR"));
            assert!(std::path::Path::new(&path).exists(), "{path}");
            n += 1;
        }
        assert!(n >= 9, "skill effects of {hero}: {n}");
    }
}

/// The Import registers a hero folder as a whole bundle: art inside the game's own char_hNNN_s0 would replace that bundle.
#[test]
fn art_exists_in_a_folder_of_its_own() {
    for (id, _, classic, item_id, art, dir) in SKINS {
        let rs: Vec<Value> = vec![row("Cfg_HeroSkin_Json", id), row("Cfg_Item_Json", item_id)];
        assert_eq!(missing_assets(&rs, dir, art), Vec::<String>::new());
        let folder = |r: Value| r.gs("model").rsplit_once('/').unwrap().0.to_string();
        assert_ne!(folder(row("Cfg_HeroSkin_Json", id)), folder(row("Cfg_HeroSkin_Json", classic)));
    }
}
