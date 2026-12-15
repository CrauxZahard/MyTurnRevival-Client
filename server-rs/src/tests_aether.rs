//! Port of server/test/aether.test.ts (content checks and the first engine tests of the Fate Shard kit).
use crate::battle::{make_cell, new_card};
use crate::battle_engine::*;
use crate::cfg::{base_table, row, rows, table};
use crate::jx::{Jx, JxMut};
use crate::script::{exec, new_scope, scope_set, Obj, V};
use serde_json::Value;

const HERO: i64 = 110053;
const YELLOW_GOLD: [i64; 4] = [110026, 110038, 110042, 110049];
const SHARD: i64 = 105301; const MARK: i64 = 105302; const SEALED: i64 = 105303; const RECORD: i64 = 105304; const ECHO: i64 = 105305;
const GENESIS: i64 = 105320; const POWER: i64 = 105350; const ATK: i64 = 105310; const UNWRITTEN: i64 = 105330; const IRMINSUL: i64 = 105340;
const FOE_SKILL: i64 = 103030; // 2 mana, damage = the user's attack to one target
const FOE_ATTACK: i64 = 100110;

fn lang(k: &Value) -> String { crate::jx::text(row("Cfg_Language_Json", crate::jx::text(k)).g("en")) }
fn lv(hero: i64, level: i64) -> Value { rows("Cfg_HeroLvUp_Json").into_iter().find(|r| r.gi("hero_id") == hero && r.gi("heroLv") == level).unwrap_or(Value::Null) }

#[test]
fn hero_row_yellow_gold_five_skills() {
    let h = row("Cfg_Hero_Json", HERO);
    assert!(!h.is_null(), "Cfg_Hero 110053 missing");
    assert_eq!(h.gi("rare"), 3);
    assert_eq!(h.gi("heroType"), 1);
    assert!(h.gs("career_icon").contains("IconYellow"));
    assert_eq!(h.gs("skills"), "105310;105320;105330;105340;105350");
    assert_eq!(lang(h.g("hero_name_language")), "Teyvat's Anomaly");
    assert_eq!(lang(h.g("hero_name1_language")), "Aether");
}

#[test]
fn level_table_follows_the_yellow_gold_average() {
    for level in [1, 8, 15] {
        for col in ["hpMax", "attack"] {
            let mean = YELLOW_GOLD.iter().map(|id| lv(*id, level).gf(col)).sum::<f64>() / 4.0;
            assert!((lv(HERO, level).gf(col) - mean).abs() <= 1.0, "level {level} {col}");
        }
    }
    assert_eq!(rows("Cfg_HeroLvUp_Json").iter().filter(|r| r.gi("hero_id") == HERO).count(), 15);
}

#[test]
fn skills_ids_costs_chant_texts() {
    let want: [(i64, i64, i64); 5] = [(105310, 1, 0), (105320, 3, 0), (105330, 2, 3), (105340, 2, 3), (105350, 2, 5)];
    for (id, ty, mp) in want {
        let s = row("Cfg_SkillDefine_Json", id);
        assert!(!s.is_null(), "skill {id}");
        assert_eq!(s.gi("owner"), HERO);
        assert_eq!(s.gi("skill_type"), ty);
        assert_eq!(s.gi("mp"), mp, "mp of {id}");
        for k in ["name_language", "skillDesc_language"] { assert!(!lang(s.g(k)).is_empty(), "{id} {k}"); }
    }
    assert_eq!(row("Cfg_SkillDefine_Json", 105320).gi("xp"), 100);
    let chant = row("Cfg_SkillEffect_Json", 1020001).gt("para3");
    for id in [105330, 105340, 105350] {
        assert!(chant.contains(&id.to_string()), "Chant list lacks {id}");
        assert!(row("Cfg_SkillDefine_Json", id).ga("keyWords").iter().any(|k| crate::jx::int(k) == 150017), "{id} lacks the Chant keyword");
    }
    assert_eq!(lang(row("Cfg_SkillDefine_Json", 105330).g("name_language")), "Unwritten Destiny");
    assert_eq!(lang(row("Cfg_SkillDefine_Json", 105340).g("name_language")), "Irminsul Rejection");
    assert_eq!(lang(row("Cfg_SkillDefine_Json", 105350).g("name_language")), "Power Beyond This World");
    assert_eq!(lang(row("Cfg_SkillDefine_Json", 105320).g("name_language")), "Genesis: The Fourth Descender");
}

#[test]
fn fate_shard_is_no_buff_and_stops_at_3() {
    let shard = row("Cfg_SkillState_Json", SHARD);
    assert_eq!(shard.gi("stack_limit"), 3);
    assert_eq!(shard.gi("positive"), 0);
    assert_eq!(shard.gi("remove"), 0, "buff removal selects remove == 1 and positive == 1");
    for id in 105301..=105306 {
        let s = row("Cfg_SkillState_Json", id);
        assert!(!s.is_null(), "state {id}");
        assert!(!lang(s.g("name_language")).is_empty() && !lang(s.g("desc_language")).is_empty(), "text of {id}");
    }
}

// ---- the kit on the battle engine ----------------------------------------------------------------------------------------------
struct Arena { e: Engine, a: usize, b: usize, aether: usize, enemy: Vec<usize>, n: i64 }
fn arena(foes: usize) -> Arena {
    let mut e = Engine::new("aether", EngineOpts { seed: Some(1), ..Default::default() });
    e.teams_a[0] = BTeam::new("A", false, "A", 0);
    e.teams_a[1] = BTeam::new("B", true, "B", 0);
    let aether = make_cell(&mut e, 0, 1, HERO, 1, "A_110053", 1100530, 0);
    { let c = &mut e.cells[aether]; c.hp_base = 100.0; c.hp_now = 100.0; c.anger = 0.0; c.anger_max = 100.0; c.atk_base = lv(HERO, 1).gf("attack"); }
    let mut enemy = vec![];
    for i in 0..foes {
        let c = make_cell(&mut e, 1, i as i64 + 1, 110030, 1, &format!("B_{i}"), 1100300, 0);
        let x = &mut e.cells[c]; x.hp_base = 100.0; x.hp_now = 100.0; x.atk_base = 10.0; x.anger = 0.0; x.anger_max = 100.0;
        enemy.push(c);
    }
    e.start().unwrap();
    e.take_events();
    Arena { e, a: 0, b: 1, aether, enemy, n: 0 }
}
impl Arena {
    fn cast(&mut self, cell: usize, skill: i64, target: Option<usize>) -> i64 {
        let t = self.e.cells[cell].team;
        self.n += 1;
        let uid = format!("skillT{}", self.n);
        let card = new_card(&mut self.e, &uid, skill, t, Some(cell));
        self.e.teams_a[t].cards_now = vec![card];
        self.e.teams_a[t].mana_now = 10.0;
        self.e.turn_team = t;
        let tid = target.map(|c| self.e.cells[c].cellid.clone()).unwrap_or_default();
        self.e.use_card(t, &uid, &tid).unwrap()
    }
    fn stack(&self, c: usize, id: i64) -> f64 { self.e.cells[c].states.iter().map(|s| &self.e.states[*s]).find(|s| s.cfg_id == id).map(|s| s.now_stack).unwrap_or(0.0) }
    fn has(&self, c: usize, id: i64) -> bool { self.e.cells[c].states.iter().any(|s| self.e.states[*s].cfg_id == id) }
    fn give_shards(&mut self, k: f64) { let a = self.aether; self.e.add_state(Obj::Cell(a), SHARD, k, vec![]).unwrap(); }
    fn foe_hits(&mut self, foe: usize) { let a = self.aether; self.cast(foe, FOE_SKILL, Some(a)); }
    fn hp(&self, c: usize) -> f64 { self.e.cells[c].hp_now }
}

#[test]
fn battle_start_aether_has_the_fate_passive() {
    let d = arena(1);
    assert!(d.has(d.aether, 105300));
    assert!(!d.has(d.enemy[0], 105300));
    assert_eq!(d.stack(d.aether, SHARD), 0.0);
}

#[test]
fn fate_shards_per_enemy_active_skill_max_3() {
    let mut d = arena(1);
    let (a, f) = (d.aether, d.enemy[0]);
    d.cast(f, FOE_ATTACK, Some(a));
    assert_eq!(d.stack(a, SHARD), 0.0, "an Attack card is no active skill");
    d.foe_hits(f);
    assert_eq!(d.stack(a, SHARD), 1.0);
    d.cast(a, IRMINSUL, None);
    assert_eq!(d.stack(a, SHARD), 1.0, "his own skill gives nothing");
    for _ in 0..5 { d.foe_hits(f); }
    assert_eq!(d.stack(a, SHARD), 3.0);
}

#[test]
fn fate_shards_survive_buff_removal() {
    let mut d = arena(1);
    let a = d.aether;
    d.give_shards(2.0);
    d.e.add_state(Obj::Cell(a), 22, 1.0, vec![]).unwrap(); // Empower, a buff
    let sc = new_scope(None);
    scope_set(&sc, "c", V::Obj(Obj::Cell(a)));
    exec(&mut d.e, "sts=getCellAttr(c,states);b=stateFilter(stateFilter(sts,remove,EQ,1),positive,EQ,1);setCellAttr(c,states,diff(sts,b));", &sc).unwrap();
    assert!(!d.has(a, 22), "the buff went");
    assert_eq!(d.stack(a, SHARD), 2.0);
}

#[test]
fn unwritten_destiny_cancels_the_next_active_skill() {
    let mut d = arena(2);
    let (a, f0, f1) = (d.aether, d.enemy[0], d.enemy[1]);
    assert_eq!(d.cast(a, UNWRITTEN, Some(f0)), 0);
    assert_eq!(d.hp(f0), 70.0);
    assert!(d.has(f0, MARK));
    d.foe_hits(f1); // the other enemy hero is not marked
    assert_eq!(d.hp(a), 90.0);
    d.e.cells[a].hp_now = 100.0;
    d.foe_hits(f0);
    assert_eq!(d.hp(a), 100.0, "cancelled: no damage");
    assert!(!d.has(f0, MARK), "the mark is used up");
    d.foe_hits(f0);
    assert_eq!(d.hp(a), 90.0, "the next one works");
    assert!(!d.has(f0, SEALED), "no shard: no seal");
}

#[test]
fn unwritten_destiny_ignores_attack_cards() {
    let mut d = arena(1);
    let (a, f) = (d.aether, d.enemy[0]);
    d.cast(a, UNWRITTEN, Some(f));
    d.cast(f, FOE_ATTACK, Some(a));
    assert_eq!(d.hp(a), 90.0);
    assert!(d.has(f, MARK), "still waiting for a skill");
}

#[test]
fn unwritten_destiny_with_a_shard_seals_the_skill_for_the_next_turn_only() {
    let mut d = arena(1);
    let (a, f) = (d.aether, d.enemy[0]);
    d.give_shards(1.0);
    d.cast(a, UNWRITTEN, Some(f));
    assert_eq!(d.stack(a, SHARD), 0.0, "the shard is spent");
    d.foe_hits(f); // cancelled (and Aether hears of it)
    assert_eq!(d.hp(a), 100.0);
    assert_eq!(d.stack(a, SHARD), 1.0);
    let sealed = d.e.cells[f].states.iter().map(|s| &d.e.states[*s]).find(|s| s.cfg_id == SEALED).expect("sealed");
    assert!(sealed.seq.iter().any(|x| x.key == format!("LE304_{FOE_SKILL}")));
    let probe = new_card(&mut d.e, "probe", FOE_SKILL, 1, Some(f));
    assert_ne!(d.e.can_use(probe, false), 0, "sealed in the rest of this turn");
    let (ta, tb) = (d.a, d.b);
    d.e.end_turn(tb).unwrap(); // A's turn
    d.e.end_turn(ta).unwrap(); // B's next turn
    assert_ne!(d.e.can_use(probe, false), 0, "sealed in the next turn");
    assert_eq!(d.cast(f, FOE_SKILL, Some(a)), 8, "the engine refuses the sealed skill");
    d.e.end_turn(tb).unwrap();
    d.e.end_turn(ta).unwrap(); // the turn after
    assert_eq!(d.e.can_use(probe, false), 0, "free again");
    assert_eq!(d.cast(f, FOE_SKILL, Some(a)), 0);
    let other = new_card(&mut d.e, "other", 100130, 1, Some(f));
    assert_eq!(d.e.can_use(other, false), 0, "other skills were never sealed");
}

#[test]
fn irminsul_rejection_removes_debuffs_shield_records() {
    let mut d = arena(1);
    let a = d.aether;
    d.e.add_state(Obj::Cell(a), 12, 1.0, vec![]).unwrap(); // Weak, a debuff
    d.e.add_state(Obj::Cell(a), 22, 1.0, vec![]).unwrap(); // Empower, a buff stays
    d.give_shards(2.0);
    d.cast(a, IRMINSUL, None);
    assert!(!d.has(a, 12), "debuff removed");
    assert!(d.has(a, 22), "buff kept");
    assert_eq!(d.stack(a, SHARD), 2.0, "shards are not touched when casting");
    let shield = d.e.cells[a].states.iter().map(|s| &d.e.states[*s]).find(|s| s.cfg_id == 19).unwrap();
    assert_eq!(shield.seq.iter().find(|x| x.key == "LE18").unwrap().value, 40.0);
    assert!(d.has(a, RECORD));
}

#[test]
fn irminsul_rejection_returns_the_recorded_damage_with_a_shard() {
    let mut d = arena(2);
    let (a, f0, f1) = (d.aether, d.enemy[0], d.enemy[1]);
    d.cast(a, IRMINSUL, None);
    d.foe_hits(f1); // 10 damage into the Shield; the enemy's skill also gives the shard
    assert_eq!(d.hp(a), 100.0, "the Shield took it");
    assert!(!d.has(a, RECORD));
    assert!(d.has(a, ECHO));
    assert_eq!(d.stack(a, SHARD), 1.0);
    d.foe_hits(f0); // a second hit is not recorded
    assert_eq!(d.hp(f1), 100.0);
    let tb = d.b;
    d.e.end_turn(tb).unwrap();
    assert_eq!(d.hp(f1), 90.0, "the recorded 10 came back to its source");
    assert_eq!(d.hp(f0), 100.0, "only the recorded hit is returned");
    assert_eq!(d.stack(a, SHARD), 1.0, "one shard was spent");
    assert!(!d.has(a, ECHO));
}

#[test]
fn aether_basic_attack_is_a_normal_attack() {
    let mut d = arena(1);
    let (a, f) = (d.aether, d.enemy[0]);
    assert_eq!(d.cast(a, ATK, Some(f)), 0);
    assert!(d.hp(f) < 100.0);
}

// ---- more content checks -------------------------------------------------------------------------------------------------------
#[test]
fn economy_rows_exist_and_use_new_ids() {
    let item = |id: i64| row("Cfg_Item_Json", id);
    assert_eq!(item(120253).gi("para1"), HERO);
    assert_eq!(item(127253).gi("para1"), HERO);
    let portrait_item = item(item(120253).gi("para2"));
    assert!(base_table("Cfg_Item_Json").get(portrait_item.gi("itemId").to_string().as_str()).is_none());
    let pid = portrait_item.gi("para1");
    let portrait = row("Cfg_Portrait_Json", pid);
    assert!(base_table("Cfg_Portrait_Json").get(pid.to_string().as_str()).is_none());
    assert_eq!(portrait.g("activeItem"), portrait_item.g("itemId"));
    assert!(portrait.gs("Portrait").contains("H053"));
    let orders: Vec<Value> = table("Cfg_Portrait_Json").as_object().unwrap().iter().filter(|(k, _)| **k != pid.to_string()).map(|(_, r)| r.g("order").clone()).collect();
    assert!(!orders.contains(portrait.g("order")), "portrait order is used twice");
    assert!(!row("Cfg_Award_Json", 1100531).is_null());
    assert_eq!(row("Cfg_HeroSkin_Json", 1100530).gi("heroId"), HERO);
    assert_eq!(row("Cfg_HeroStory_Json", 1100530).gi("heroId"), HERO);
    let drops: Vec<Value> = rows("Cfg_Drop_Json").into_iter().filter(|r| r.gi("dropId") == 10011).collect();
    let mine = drops.iter().find(|r| r.gi("itemId") == 120253).expect("gold summon pool has no row for 120253");
    let other = drops.iter().find(|r| r.gi("itemId") != 120253 && r.gi("itemId") != 120252).unwrap();
    assert_eq!(mine.g("dropWeight"), other.g("dropWeight"));
}

#[test]
fn second_skin_outlander() {
    let row_ = row("Cfg_HeroSkin_Json", 1100531);
    assert_eq!(row_.gi("heroId"), HERO);
    assert_eq!(row_.gi("isActive"), 1);
    assert!(row_.gf("order") > row("Cfg_HeroSkin_Json", 1100530).gf("order"));
    assert!(row_.gs("model").ends_with("Char_H053_S0_X1_Bip.prefab"));
    assert!(row_.gs("uiem").ends_with("CharL_Multiple_H053_S0_X1.png|1"));
    let item = row("Cfg_Item_Json", row_.gi("itemId"));
    assert!(base_table("Cfg_Item_Json").get(row_.gi("itemId").to_string().as_str()).is_none(), "item id is new");
    assert_eq!(item.gi("itemType"), 8);
    assert_eq!(item.gi("para1"), 1100531);
    for v in [row_.g("skinName_language"), row_.g("tips_language"), item.g("itemName_language"), item.g("itemDesc_language"), item.g("itemUnlock_language")] {
        assert!(!lang(v).is_empty(), "text {v}");
    }
    assert_ne!(row("Cfg_HeroSkin_Json", 1100530).g("model"), row_.g("model"), "own model");
}

/// Asset paths ("Assets/HotRes/...") named by the rows must exist: own art under content/native/heroes/<hero>, shared art in the project.
pub fn missing_assets(rows: &[Value], hero_dir: &str, marker: &str) -> Vec<String> {
    use std::collections::BTreeSet;
    let repo = crate::config::config().repo_root.clone();
    let own = repo.join("content/native/heroes").join(hero_dir).join("Assets/hotres");
    let shared = repo.join("native/Assets/hotres");
    let mut paths: BTreeSet<String> = BTreeSet::new();
    fn walk(v: &Value, out: &mut std::collections::BTreeSet<String>) {
        match v { Value::String(s) if s.starts_with("Assets/HotRes/") => { out.insert(s.split('|').next().unwrap().to_string()); }
            Value::Array(a) => a.iter().for_each(|x| walk(x, out)), _ => {} }
    }
    for r in rows { if let Some(o) = r.as_object() { o.values().for_each(|v| walk(v, &mut paths)); } }
    assert!(paths.len() > 10, "collected paths");
    let find = |root: &std::path::Path, p: &str, any_ext: bool| -> bool {
        let mut dir = root.to_path_buf();
        for part in p["Assets/HotRes/".len()..].split('/') {
            let stem = part.rsplit_once('.').map(|x| x.0).unwrap_or(part).to_lowercase();
            let Ok(rd) = std::fs::read_dir(&dir) else { return false };
            let hit = rd.flatten().map(|f| f.file_name().to_string_lossy().to_string()).find(|f| {
                let l = f.to_lowercase();
                l == part.to_lowercase() || (any_ext && { let b = l.rsplit_once('.').map(|x| x.0).unwrap_or(&l).to_string(); b.strip_suffix("_0").unwrap_or(&b) == stem })
            });
            match hit { Some(h) => dir = dir.join(h), None => return false }
        }
        true
    };
    paths.into_iter().filter(|p| if p.to_uppercase().contains(marker) { !find(&own, p, false) } else if shared.exists() { !find(&shared, p, true) } else { false }).collect()
}

#[test]
fn every_asset_the_rows_name_exists() {
    let item = |id: i64| row("Cfg_Item_Json", id);
    let pitem = item(item(120253).gi("para2"));
    let mut rs = vec![row("Cfg_Hero_Json", HERO), item(120253), item(127253), pitem.clone(), row("Cfg_Portrait_Json", pitem.gi("para1")),
        row("Cfg_HeroSkin_Json", 1100530), row("Cfg_HeroSkin_Json", 1100531), item(120398)];
    for id in [ATK, GENESIS, UNWRITTEN, IRMINSUL, POWER] { rs.push(row("Cfg_SkillDefine_Json", id)); }
    rs.extend(rows("Cfg_SkillEffect_Json").into_iter().filter(|r| (105300..105400).contains(&r.gi("effect_id"))));
    assert_eq!(missing_assets(&rs, "h053", "H053"), Vec::<String>::new());
}

// ---- engine: casting an EX, Power, Genesis ------------------------------------------------------------------------------------
impl Arena {
    fn cast_ex(&mut self, cell: usize, skill: i64) -> i64 {
        let t = self.e.cells[cell].team;
        self.n += 1;
        let uid = format!("skillex{}", self.n);
        let card = new_card(&mut self.e, &uid, skill, t, Some(cell));
        self.e.teams_a[t].bigskills = vec![card];
        self.e.cells[cell].anger = self.e.cells[cell].anger_max;
        self.e.turn_team = t;
        self.e.use_card(t, &uid, "").unwrap()
    }
    fn ctx(&self, team: usize, cell: usize) -> Ctx { Ctx { atk_team: team, atk_cell: Some(cell), now_skill: None, now_state: None, skill_target: None, eff_row: 0 } }
    fn hand_of(&self, t: usize, skill: i64) -> Vec<usize> { self.e.teams_a[t].cards_now.iter().copied().filter(|c| self.e.cards[*c].skill_id == skill).collect() }
}
const POWER_ID: i64 = 105350; const GENESIS_ID: i64 = 105320; const REALITY: i64 = 105306;

#[test]
fn irminsul_rejection_without_shard_returns_nothing() {
    let mut d = arena(1);
    let (a, f) = (d.aether, d.enemy[0]);
    d.cast(a, IRMINSUL, None);
    d.cast(f, FOE_ATTACK, Some(a)); // an Attack card: damage but no shard
    assert!(d.has(a, ECHO));
    assert_eq!(d.stack(a, SHARD), 0.0);
    let tb = d.b;
    d.e.end_turn(tb).unwrap();
    assert_eq!(d.hp(f), 100.0);
    assert!(!d.has(a, ECHO), "the record is spent either way");
}

#[test]
fn power_beyond_this_world_copies_the_last_skill() {
    let mut d = arena(1);
    let (a, f) = (d.aether, d.enemy[0]);
    assert_eq!(d.cast(a, POWER_ID, Some(f)), 0);
    assert_eq!(d.hp(f), 70.0);
    assert_eq!(d.hand_of(d.a, FOE_SKILL).len(), 0, "nothing to copy yet");
    d.foe_hits(f); // Aether 100 -> 90, 1 shard
    d.cast(a, POWER_ID, Some(f));
    let copy = *d.hand_of(d.a, FOE_SKILL).first().expect("the copy is in the hand");
    assert_eq!(d.e.cards[copy].owner_cell, Some(a));
    assert_eq!(d.e.card_mp(copy), 2.0, "one shard: the copy keeps its cost");
    assert_eq!(d.stack(a, SHARD), 1.0, "and the shard is kept");
    let hp = d.hp(f);
    d.e.turn_team = d.a;
    d.e.teams_a[0].mana_now = 10.0;
    let (uid, fid) = (d.e.cards[copy].uid.clone(), d.e.cells[f].cellid.clone());
    assert_eq!(d.e.use_card(0, &uid, &fid).unwrap(), 0);
    assert_eq!(d.hp(f), hp - lv(HERO, 1).gf("attack"), "the copied effect ran for Aether");
    assert!(!d.e.teams_a[0].cards_now.contains(&copy), "used once");
}

#[test]
fn power_with_two_shards_is_free() {
    let mut d = arena(1);
    let (a, f) = (d.aether, d.enemy[0]);
    d.foe_hits(f);
    d.give_shards(1.0); // 2 now
    d.cast(a, POWER_ID, Some(f));
    let copy = *d.hand_of(d.a, FOE_SKILL).first().unwrap();
    assert_eq!(d.e.card_mp(copy), 0.0);
    assert_eq!(d.stack(a, SHARD), 0.0);
}

#[test]
fn power_copies_only_that_heros_skills() {
    let mut d = arena(2);
    let (a, f0, f1) = (d.aether, d.enemy[0], d.enemy[1]);
    d.cast(f0, FOE_ATTACK, Some(a));
    d.foe_hits(f1);
    d.cast(a, POWER_ID, Some(f0));
    let n = d.e.teams_a[0].cards_now.iter().filter(|c| d.e.cards[**c].skill_id != POWER_ID && d.e.cards[**c].skill_id != 0).count();
    assert_eq!(n, 0, "nothing copied");
}

#[test]
fn genesis_hits_all_removes_buffs_spends_shards() {
    let mut d = arena(2);
    let (a, f0, f1) = (d.aether, d.enemy[0], d.enemy[1]);
    d.e.cells[a].hp_now = 50.0;
    d.give_shards(2.0);
    d.e.add_state(Obj::Cell(f0), 22, 1.0, vec![]).unwrap(); // a buff
    d.e.add_state(Obj::Cell(f1), 19, 1.0, vec![entry("LE18", 20.0, false)]).unwrap(); // a Shield
    assert_eq!(d.cast_ex(a, GENESIS_ID), 0);
    assert_eq!(d.hp(f0), 100.0 - 80.0);
    assert_eq!(d.hp(f1), 100.0 - 80.0, "the Shield went with the buffs and took nothing");
    assert!(!d.has(f0, 22));
    assert_eq!(d.stack(a, SHARD), 0.0);
    assert_eq!(d.hp(a), 80.0);
    assert!(d.has(a, REALITY));
}

#[test]
fn genesis_without_shards_deals_50() {
    let mut d = arena(1);
    let (a, f) = (d.aether, d.enemy[0]);
    d.cast_ex(a, GENESIS_ID);
    assert_eq!(d.hp(f), 50.0);
}

#[test]
fn genesis_pierce_flag_ignores_shield_and_defense() {
    let mut d = arena(1);
    let (a, f) = (d.aether, d.enemy[0]);
    let ctx = d.ctx(0, a);
    d.e.add_state(Obj::Cell(f), 19, 1.0, vec![entry("LE18", 15.0, false)]).unwrap();
    d.e.add_state(Obj::Cell(f), 6, 1.0, vec![entry("LE7_0", -0.5, false)]).unwrap(); // Deathmatch: damage taken -50%
    d.e.with_ctx(ctx, |e| e.damage(0.0, f, 40.0, "AF", "all")).unwrap();
    assert!(d.hp(f) > 100.0 - 40.0, "Shield and Defense reduced the plain hit");
    let before = d.hp(f);
    d.e.with_ctx(ctx, |e| e.damage(0.0, f, 40.0, "APF", "all")).unwrap();
    assert_eq!(d.hp(f), before - 40.0, "the pierce hit lost nothing");
}

#[test]
fn genesis_protects_aether_for_one_turn() {
    let mut d = arena(1);
    let (a, f) = (d.aether, d.enemy[0]);
    let (ta, tb) = (d.a, d.b);
    d.cast_ex(a, GENESIS_ID);
    d.e.end_turn(ta).unwrap(); // B's turn
    d.foe_hits(f);
    assert_eq!(d.hp(a), 100.0, "no damage");
    let ctx_b = d.ctx(tb, f);
    d.e.with_ctx(ctx_b, |e| { assert!(e.add_state(Obj::Cell(a), 12, 1.0, vec![]).unwrap().is_none(), "no status effect"); e.heal(0.0, a, 5.0, ""); });
    assert!(!d.has(a, 12));
    let ctx_a = d.ctx(ta, a);
    d.e.with_ctx(ctx_a, |e| assert!(e.add_state(Obj::Cell(a), 22, 1.0, vec![]).unwrap().is_some())); // his own team's effects still work on him
    d.e.end_turn(tb).unwrap(); // Aether's next turn starts: Reality Rewritten ends
    assert!(!d.has(a, REALITY));
    d.foe_hits(f);
    assert_eq!(d.hp(a), 90.0, "normal again");
}

#[test]
fn aether_attack_does_exactly_his_attack() {
    let mut d = arena(1);
    let (a, f) = (d.aether, d.enemy[0]);
    d.cast(a, ATK, Some(f));
    assert_eq!(d.hp(f), 100.0 - lv(HERO, 1).gf("attack"));
}

#[test]
fn lenient_json_handles_unescaped_client_json() {
    let j = crate::usercenter::lenient_json("{\"uuid\":\"\",\"svrId\":1,\"debugInfo\":\"line1\nline2 \"quoted\" end\",\"token\":\"x\"}");
    assert_eq!(j["svrId"], 1);
    assert_eq!(j["uuid"], "");
    assert_eq!(j["token"], "x");
}
