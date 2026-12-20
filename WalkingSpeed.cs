// 真实步速（可设置）—— 城市天际线1 mod（2026-12-19）
// 思路沿用 egi 的 Realistic Walking Speed（工坊 1412844620）：按年龄/性别把 CitizenInfo.m_walkSpeed 设成真实步速。
// 数值来源也是它引用的两篇步态研究（self-selected gait speed）。本文件是重写，不含原作代码。
// 和原版的区别：中文设置页，可整体加减速、可单独调每个年龄段，改了立即生效（读档中也行），可一键恢复原版。
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using ColossalFramework.IO;
using ColossalFramework.UI;
using ICities;
using UnityEngine;

namespace WalkingSpeed
{
    // 设置页控件（2026-12-19）：原版滑块标签宽度很窄，长文字会换行压到滑块上（用户截图「挤到一起了」）。
    // 统一：标签只放「（」之前的短标题 + 当前值，括号里的说明放鼠标悬停提示；标签不换行；下拉框加宽。
    static class UIx
    {
        static void Split(string s, out string main, out string tip)
        {
            int i = s.IndexOf('（'); if (i < 0) i = s.IndexOf('(');
            if (i > 0) { main = s.Substring(0, i).TrimEnd(); tip = s.Substring(i).Trim('（', '）', '(', ')', ' '); } else { main = s; tip = ""; }
        }
        static void Wide(UILabel l) { if (l == null) return; l.wordWrap = false; l.autoSize = true; }
        public static object Slider(UIHelperBase g, string label, float min, float max, float step, float val, OnValueChanged cb)
        {
            string main, tip; Split(label, out main, out tip);
            string fmt = step < 0.1f ? "0.00" : step < 1f ? "0.0" : "0";
            UILabel lbl = null;
            var sl = g.AddSlider(main, min, max, step, val, v => { cb(v); if (lbl != null) lbl.text = main + "　【" + v.ToString(fmt) + "】"; }) as UISlider;
            if (sl != null)
            {
                sl.tooltip = tip.Length > 0 ? tip : main;
                lbl = sl.parent != null ? sl.parent.Find<UILabel>("Label") : null;
                if (lbl != null) { Wide(lbl); lbl.text = main + "　【" + val.ToString(fmt) + "】"; lbl.tooltip = sl.tooltip; }
            }
            return sl;
        }
        public static object Check(UIHelperBase g, string label, bool val, OnCheckChanged cb)
        {
            string main, tip; Split(label, out main, out tip);
            var c = g.AddCheckbox(main, val, cb) as UICheckBox;
            if (c != null) { if (tip.Length > 0) c.tooltip = tip; Wide(c.label); }
            return c;
        }
        public static object Drop(UIHelperBase g, string label, string[] opts, int sel, OnDropdownSelectionChanged cb)
        {
            var d = g.AddDropdown(label, opts, sel, cb) as UIDropDown;
            if (d != null) { d.width = 560f; d.listWidth = 560; }
            return d;
        }
    }

    public class Mod : LoadingExtensionBase, IUserMod
    {
        public string Name => "真实步速（可设置）1.1.1";
        public string Description => "按年龄把行人步速调成真实值；自行车可加速；可整体加减速、单独调每个年龄段，改了立即生效。";

        public void OnEnabled() { Settings.Load(); }
        public void OnDisabled() { Speeds.Restore(); }

        public override void OnLevelLoaded(LoadMode mode) { Speeds.Loaded = true; Speeds.Apply(); }
        public override void OnLevelUnloading() { Speeds.Loaded = false; Speeds.Forget(); }

        // 1.1.1：回调一律读写当前 Settings.I（原来捕获局部变量，Settings.I 被换掉后第一次点不生效）
        static Settings s => Settings.I;

        public void OnSettingsUI(UIHelperBase helper)
        {
            var g = helper.AddGroup("步速设置（改完立即生效）");
            UIx.Check(g, "启用真实步速（关掉 = 恢复游戏原版步速）", s.Enabled, b => { s.Enabled = b; Save(); });
            UIx.Slider(g, "整体倍率（1 = 真实值；调小走得更慢）", 0.3f, 2f, 0.05f, s.Overall, v => { s.Overall = v; Save(); });
            var a = helper.AddGroup("各年龄段步速（真实值，单位与游戏一致；丧尸 mod 默认 0.6）");
            UIx.Slider(a, "儿童（默认 0.67）", 0.2f, 1.5f, 0.01f, s.Child, v => { s.Child = v; Save(); });
            UIx.Slider(a, "青少年（默认 0.70）", 0.2f, 1.5f, 0.01f, s.Teen, v => { s.Teen = v; Save(); });
            UIx.Slider(a, "青年（默认 0.78）", 0.2f, 1.5f, 0.01f, s.Young, v => { s.Young = v; Save(); });
            UIx.Slider(a, "成年（默认 0.81）", 0.2f, 1.5f, 0.01f, s.Adult, v => { s.Adult = v; Save(); });
            UIx.Slider(a, "老人（默认 0.55）", 0.2f, 1.5f, 0.01f, s.Senior, v => { s.Senior = v; Save(); });
            UIx.Check(a, "男女有差别（男性略快，按研究数据）", s.GenderDiff, b => { s.GenderDiff = b; Save(); });
            var bk = helper.AddGroup("自行车（1.1.0：原版自行车偏慢，默认稍微调快）");
            UIx.Slider(bk, "自行车速度倍率（1 = 原版最高速；默认 1.25；加速度同比例调整；关掉上面的总开关也会恢复原版）", 0.5f, 3f, 0.05f, s.Bike, v => { s.Bike = v; Save(); });
            var o = helper.AddGroup("其他");
            o.AddButton("恢复默认数值", () => { Settings.I = new Settings(); Save(); Debug.Log("[步速] 已恢复默认值，重开设置页可看到新数值"); });
            o.AddButton("把当前各类行人步速写进日志", () => Debug.Log(Speeds.Report()));
        }

        static void Save() { Settings.Save(); Speeds.Apply(); }
    }

    public class Settings
    {
        public bool Enabled = true, GenderDiff = true;
        public float Overall = 1f, Child = 0.674f, Teen = 0.703f, Young = 0.778f, Adult = 0.812f, Senior = 0.550f, Bike = 1.25f;
        public static Settings I = new Settings();
        static string FilePath => Path.Combine(DataLocation.localApplicationData, "WalkingSpeedCN.xml");
        public static void Load()
        {
            try { if (File.Exists(FilePath)) using (var r = new StreamReader(FilePath)) I = (Settings)new XmlSerializer(typeof(Settings)).Deserialize(r); }
            catch (Exception e) { Debug.LogWarning("[步速] 读设置失败，用默认值: " + e.Message); I = new Settings(); }
        }
        public static void Save()
        {
            try { using (var w = new StreamWriter(FilePath)) new XmlSerializer(typeof(Settings)).Serialize(w, I); }
            catch (Exception e) { Debug.LogWarning("[步速] 存设置失败: " + e.Message); }
        }
    }

    static class Speeds
    {
        public static bool Loaded;
        static readonly Dictionary<CitizenInfo, float> original = new Dictionary<CitizenInfo, float>();

        // 研究数据里男/女相对平均值的比例（取自原作表格：成年男 0.824 / 女 0.801）
        static float GenderFactor(Citizen.Gender g) => !Settings.I.GenderDiff ? 1f : g == Citizen.Gender.Male ? 1.014f : 0.986f;

        static float Base(Citizen.AgePhase p)
        {
            var s = Settings.I;
            switch (p)
            {
                case Citizen.AgePhase.Child: return s.Child;
                case Citizen.AgePhase.Teen0: case Citizen.AgePhase.Teen1: return s.Teen;
                case Citizen.AgePhase.Young0: case Citizen.AgePhase.Young1: case Citizen.AgePhase.Young2: return s.Young;
                case Citizen.AgePhase.Senior0: case Citizen.AgePhase.Senior1: case Citizen.AgePhase.Senior2: case Citizen.AgePhase.Senior3: return s.Senior;
                default: return s.Adult;
            }
        }

        public static void Apply()
        {
            if (!Loaded) return;
            try
            {
                int n = 0;
                for (uint i = 0; i < PrefabCollection<CitizenInfo>.LoadedCount(); i++)
                {
                    var c = PrefabCollection<CitizenInfo>.GetLoaded(i);
                    if (c == null) continue;
                    if (!original.ContainsKey(c)) original[c] = c.m_walkSpeed;   // 第一次见到时记下原版值
                    c.m_walkSpeed = Settings.I.Enabled ? Base(c.m_agePhase) * GenderFactor(c.m_gender) * Settings.I.Overall : original[c];
                    n++;
                }
                Debug.Log($"[步速] 已应用到 {n} 种行人（{(Settings.I.Enabled ? "真实步速 ×" + Settings.I.Overall.ToString("0.00") : "原版步速")}）");
                ApplyBikes();
            }
            catch (Exception e) { Debug.LogError("[步速] 应用失败: " + e); }
        }

        // 1.1.0 自行车：VehicleInfo 里 AI 是 BicycleAI 的那些，按倍率改 m_maxSpeed / m_acceleration（第一次见到时记原版值）
        static readonly Dictionary<VehicleInfo, Vector2> bikeOrig = new Dictionary<VehicleInfo, Vector2>();
        static void ApplyBikes()
        {
            int n = 0; float k = Settings.I.Enabled ? Mathf.Clamp(Settings.I.Bike, 0.5f, 3f) : 1f; float sample = 0f;
            for (uint i = 0; i < PrefabCollection<VehicleInfo>.LoadedCount(); i++)
            {
                var v = PrefabCollection<VehicleInfo>.GetLoaded(i);
                if (v == null || !(v.m_vehicleAI is BicycleAI)) continue;
                Vector2 o; if (!bikeOrig.TryGetValue(v, out o)) bikeOrig[v] = o = new Vector2(v.m_maxSpeed, v.m_acceleration);
                v.m_maxSpeed = o.x * k; v.m_acceleration = o.y * k; sample = o.x; n++;
            }
            Debug.Log($"[步速] 自行车 {n} 种，速度 ×{k:0.00}（原版最高速 {sample:0.0} → {sample * k:0.0}）");
        }

        public static void Restore()
        {
            foreach (var kv in original) if (kv.Key != null) kv.Key.m_walkSpeed = kv.Value;
            foreach (var kv in bikeOrig) if (kv.Key != null) { kv.Key.m_maxSpeed = kv.Value.x; kv.Key.m_acceleration = kv.Value.y; }
        }

        public static void Forget() { original.Clear(); bikeOrig.Clear(); }

        public static string Report()
        {
            var sum = new Dictionary<string, List<float>>();
            for (uint i = 0; i < PrefabCollection<CitizenInfo>.LoadedCount(); i++)
            {
                var c = PrefabCollection<CitizenInfo>.GetLoaded(i);
                if (c == null) continue;
                string k = c.m_agePhase + "/" + c.m_gender;
                List<float> l; if (!sum.TryGetValue(k, out l)) sum[k] = l = new List<float>();
                l.Add(c.m_walkSpeed);
            }
            var sb = new System.Text.StringBuilder("[步速] 当前步速（年龄段/性别：最小~最大，种数）：");
            foreach (var kv in sum)
            {
                float mn = float.MaxValue, mx = float.MinValue; foreach (var v in kv.Value) { mn = Mathf.Min(mn, v); mx = Mathf.Max(mx, v); }
                sb.Append($"\n   {kv.Key}: {mn:0.000}~{mx:0.000}（{kv.Value.Count}）");
            }
            float vo = 0; int vn = 0; foreach (var v in original.Values) { vo += v; vn++; }
            if (vn > 0) sb.Append($"\n   原版平均步速 {vo / vn:0.000}");
            return sb.ToString();
        }
    }
}
