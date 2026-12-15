//! Port of server/test/neuvillette.test.ts.
use crate::battle::{make_cell, new_card};
use crate::battle_engine::*;
use crate::cfg::{base_table, row, rows, table};
use crate::jx::{Jx, JxMut};
use crate::script::{Obj, V};
use serde_json::Value;

const HERO: i64 = 110052;
const BLUE_GOLD: [i64; 4] = [110035, 110041, 110045, 110051];
const SK1: i64 = 105230; const SK2: i64 = 105240; const SK3: i64 = 105250; const EX: i64 = 105220;
const DROP: i64 = 105201; const GREAT: i64 = 105202; const EMPOWER: i64 = 22;

fn lang(k: &Value) -> String { crate::jx::text(row("Cfg_Language_Json", crate::jx::text(k)).g("en")) }
fn lv(hero: i64, level: i64) -> Value { rows("Cfg_HeroLvUp_Json").into_iter().find(|r| r.gi("hero_id") == hero && r.gi("heroLv") == level).unwrap_or(Value::Null) }
fn portrait_of() -> i64 { row("Cfg_Item_Json", 120252).gi("para2") }

#[test]
fn hero_row() {
    let h = row("Cfg_Hero_Json", HERO);
    assert!(!h.is_null());
    assert_eq!(h.gi("rare"), 3);
    assert_eq!(h.gi("heroType"), 3);
    assert_eq!(h.gs("skills"), "105210;105220;105230;105240;105250");
    assert_eq!(h.gs("skillUnlockLv"), "1;1;1;1;1");
}

#[test]
fn level_table_follows_the_blue_gold_average() {
    for level in [1, 15] {
        for col in ["hpMax", "attack"] {
            let mean = BLUE_GOLD.iter().map(|id| lv(*id, level).gf(col)).sum::<f64>() / 4.0;
            let mine = lv(HERO, level).gf(col);
            assert!((mine - mean).abs() <= mean * 0.1, "level {level} {col}: {mine} vs mean {mean}");
        }
    }
    assert_eq!(rows("Cfg_HeroLvUp_Json").iter().filter(|r| r.gi("hero_id") == HERO).count(), 15);
}

#[test]
fn economy_rows_exist() {
    assert_eq!(row("Cfg_Item_Json", 120252).gi("para1"), HERO);
    assert_eq!(row("Cfg_Item_Json", 127252).gi("para1"), HERO);
    assert!(!row("Cfg_Award_Json", 1100521).is_null());
    assert_eq!(row("Cfg_HeroSkin_Json", 1100520).gi("heroId"), HERO);
    assert_eq!(row("Cfg_HeroStory_Json", 1100520).gi("heroId"), HERO);
    assert!(!row("Cfg_Portrait_Json", row("Cfg_Item_Json", portrait_of()).gi("para1")).is_null());
}

#[test]
fn portrait_ids_are_new_and_linked() {
    let item_id = portrait_of();
    let item = row("Cfg_Item_Json", item_id);
    let pid = item.gi("para1");
    let portrait = row("Cfg_Portrait_Json", pid);
    assert!(base_table("Cfg_Item_Json").get(item_id.to_string().as_str()).is_none(), "portrait item id is taken by the 2.1 tables");
    assert!(base_table("Cfg_Portrait_Json").get(pid.to_string().as_str()).is_none(), "portrait id is taken by the 2.1 tables");
    assert_eq!(portrait.gi("activeItem"), item_id);
    assert!(portrait.gs("Portrait").contains("H052"));
    let orders: Vec<Value> = table("Cfg_Portrait_Json").as_object().unwrap().iter().filter(|(k, _)| **k != pid.to_string()).map(|(_, r)| r.g("order").clone()).collect();
    assert!(!orders.contains(portrait.g("order")), "portrait order is used twice");
}

#[test]
fn droplet_states() {
    for id in [105201, 105202] {
        let s = row("Cfg_SkillState_Json", id);
        assert!(!s.is_null(), "state {id} missing");
        assert!(s.gf("stack_limit") >= 99.0, "stack cap");
        assert_eq!(s.gi("duration"), -1);
        assert_eq!(s.gi("dead_clear"), 1);
        assert!(!lang(s.g("name_language")).is_empty() && !lang(s.g("desc_language")).is_empty());
    }
}

// ---- skills on the battle engine ------------------------------------------------------------------------------------------------
struct Duel { e: Engine, neu: usize, foes: Vec<usize> }
fn duel(hps: &[f64]) -> Duel {
    let mut e = Engine::new("nv", EngineOpts { seed: Some(1), ..Default::default() });
    e.teams_a[0] = BTeam::new("A", false, "A", 0);
    e.teams_a[1] = BTeam::new("B", true, "B", 0);
    let neu = make_cell(&mut e, 0, 1, HERO, 1, "A_110052", 1100520, 0);
    { let c = &mut e.cells[neu]; c.hp_base = 100.0; c.hp_now = 100.0; c.anger = 0.0; c.anger_max = 100.0; c.atk_base = lv(HERO, 1).gf("attack"); }
    let foes: Vec<usize> = hps.iter().enumerate().map(|(i, hp)| {
        let c = make_cell(&mut e, 1, i as i64 + 1, 110001, 1, &format!("B_{i}"), 1100010, 0);
        let x = &mut e.cells[c]; x.hp_base = *hp; x.hp_now = *hp; x.atk_base = 10.0; x.anger = 0.0; x.anger_max = 100.0;
        c
    }).collect();
    e.start().unwrap();
    e.take_events();
    Duel { e, neu, foes }
}
impl Duel {
    fn ctx(&self, card: Option<usize>, target: Option<usize>) -> Ctx { Ctx { atk_team: 0, atk_cell: Some(self.neu), now_skill: card, skill_target: target, now_state: None, eff_row: 0 } }
    fn give(&mut self, id: i64, n: f64) { let c = self.ctx(None, None); let neu = self.neu; self.e.with_ctx(c, |e| e.add_state(Obj::Cell(neu), id, n, vec![])).unwrap(); }
    fn stacks(&self, id: i64) -> f64 { self.e.cells[self.neu].states.iter().map(|s| &self.e.states[*s]).find(|s| s.cfg_id == id).map(|s| s.now_stack).unwrap_or(0.0) }
    fn play(&mut self, skill: i64, target: Option<usize>) {
        let card = new_card(&mut self.e, &format!("c{skill}"), skill, 0, Some(self.neu));
        let c = self.ctx(Some(card), target);
        let inst = row("Cfg_SkillDefine_Json", skill).gi("inst_effect");
        let var = match target { Some(t) => V::Obj(Obj::Cell(t)), None => V::Undef };
        self.e.with_ctx(c, |e| e.run_effect(inst, |_| {}, &[("target", var)])).unwrap();
    }
    fn hp(&self, c: usize) -> f64 { self.e.cells[c].hp_now }
}

#[test]
fn skill_1_without_enough_droplets() {
    let mut d = duel(&[100.0]);
    d.e.cells[d.neu].hp_now = 90.0;
    d.give(DROP, 1.0);
    d.play(SK1, Some(d.foes[0]));
    assert_eq!(d.hp(d.foes[0]), 95.0);
    assert_eq!(d.stacks(DROP), 1.0);
    assert_eq!(d.hp(d.neu), 90.0);
}
#[test]
fn skill_1_with_2_droplets() {
    let mut d = duel(&[100.0]);
    d.e.cells[d.neu].hp_now = 90.0;
    d.give(DROP, 2.0);
    d.play(SK1, Some(d.foes[0]));
    assert_eq!(d.hp(d.foes[0]), 90.0);
    assert_eq!(d.stacks(DROP), 0.0);
    assert_eq!(d.hp(d.neu), 91.0);
}
#[test]
fn skill_1_with_a_great_droplet() {
    let mut d = duel(&[100.0]);
    d.e.cells[d.neu].hp_now = 90.0;
    d.give(GREAT, 1.0);
    d.play(SK1, Some(d.foes[0]));
    assert_eq!(d.hp(d.foes[0]), 90.0);
    assert_eq!(d.stacks(GREAT), 0.0);
    assert_eq!(d.hp(d.neu), 92.0);
}
#[test]
fn skill_1_never_heals_above_max() {
    let mut d = duel(&[100.0]);
    d.give(DROP, 3.0);
    d.play(SK1, Some(d.foes[0]));
    assert_eq!(d.hp(d.neu), 100.0);
}
#[test]
fn skill_2_damage_droplets_and_kill_bonus() {
    let mut d = duel(&[100.0, 15.0]);
    d.play(SK2, Some(d.foes[0]));
    assert_eq!(d.hp(d.foes[0]), 80.0);
    assert_eq!(d.stacks(DROP), 2.0);
    d.play(SK2, Some(d.foes[1]));
    assert!(d.hp(d.foes[1]) <= 0.0);
    assert_eq!(d.stacks(DROP), 5.0);
}
#[test]
fn skill_3_at_full_hp() {
    let mut d = duel(&[100.0]);
    d.play(SK3, None);
    assert_eq!(d.stacks(GREAT), 1.0);
    assert_eq!(d.hp(d.neu), 100.0);
}
#[test]
fn skill_3_with_40_percent_missing() {
    let mut d = duel(&[100.0]);
    d.e.cells[d.neu].hp_now = 60.0;
    d.play(SK3, None);
    assert_eq!(d.hp(d.neu), 80.0);
    assert_eq!(d.stacks(GREAT), 3.0);
}
#[test]
fn skill_3_with_1_hp_left() {
    let mut d = duel(&[100.0]);
    d.e.cells[d.neu].hp_now = 1.0;
    d.play(SK3, None);
    assert_eq!(d.hp(d.neu), 41.0);
    assert_eq!(d.stacks(GREAT), 5.0);
}
#[test]
fn ex_hits_all_and_the_highest_hp_extra() {
    let mut d = duel(&[100.0, 80.0, 60.0]);
    d.play(EX, None);
    assert_eq!(d.hp(d.foes[0]), 50.0);
    assert_eq!(d.hp(d.foes[1]), 40.0);
    assert_eq!(d.hp(d.foes[2]), 20.0);
    assert_eq!(d.stacks(GREAT), 2.0);
    assert!(d.e.cells[d.neu].states.iter().any(|s| d.e.states[*s].cfg_id == EMPOWER));
}
#[test]
fn ex_ties_dead_and_solo() {
    let mut tie = duel(&[100.0, 100.0]);
    tie.play(EX, None);
    assert_eq!(tie.hp(tie.foes[0]) + tie.hp(tie.foes[1]), 60.0 + 50.0);
    let mut solo = duel(&[100.0]);
    solo.play(EX, None);
    assert_eq!(solo.hp(solo.foes[0]), 50.0);
    let mut dead = duel(&[100.0, 30.0]);
    dead.play(EX, None);
    assert!(dead.hp(dead.foes[1]) <= 0.0);
    assert_eq!(dead.hp(dead.foes[0]), 50.0);
}
#[test]
fn skill_rows_reference_only_existing_keys() {
    for id in [105210, 105220, SK1, SK2, SK3] {
        let s = row("Cfg_SkillDefine_Json", id);
        assert!(!s.is_null(), "skill {id}");
        assert_eq!(s.gi("owner"), HERO);
        for k in ["name_language", "skillDesc_language"] { assert!(!lang(s.g(k)).is_empty(), "{id} {k}"); }
    }
    assert_eq!(row("Cfg_SkillDefine_Json", SK1).gi("mp"), 0);
    assert_eq!(row("Cfg_SkillDefine_Json", SK2).gi("mp"), 2);
    assert_eq!(row("Cfg_SkillDefine_Json", SK3).gi("mp"), 1);
    assert_eq!(row("Cfg_SkillDefine_Json", EX).gi("skill_type"), 3);
}
#[test]
fn every_asset_the_rows_name_exists() {
    let pi = portrait_of();
    let mut rs = vec![row("Cfg_Hero_Json", HERO), row("Cfg_Item_Json", 120252), row("Cfg_Item_Json", 127252), row("Cfg_Item_Json", pi),
        row("Cfg_Portrait_Json", row("Cfg_Item_Json", pi).gi("para1")), row("Cfg_HeroSkin_Json", 1100520)];
    for id in [105210, 105220, 105230, 105240, 105250] { rs.push(row("Cfg_SkillDefine_Json", id)); }
    assert_eq!(crate::tests_aether::missing_assets(&rs, "h052", "H052"), Vec::<String>::new());
}
#[test]
fn gold_summon_pool_lists_neuvillette() {
    let drops: Vec<Value> = rows("Cfg_Drop_Json").into_iter().filter(|r| r.gi("dropId") == 10011).collect();
    let mine = drops.iter().find(|r| r.gi("itemId") == 120252).expect("no drop row for 120252 in dropId 10011");
    assert_eq!(mine.g("dropWeight"), drops.iter().find(|r| r.gi("itemId") != 120252).unwrap().g("dropWeight"));
    assert_eq!(mine.gi("itemNum"), 1);
}
