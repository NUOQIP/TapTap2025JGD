using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using CardCore.Data;
using CardCore.Core;

namespace CardCore.Managers
{
    public class SpellManager : MonoBehaviour
    {
        public static SpellManager Instance { get; private set; }

        [SerializeField] private string spellDataPath = "Spells";
        private Dictionary<string, SpellData> _spellPrototypes = new Dictionary<string, SpellData>();

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                LoadSpells();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void LoadSpells()
        {
            var spellAssets = Resources.LoadAll<SpellData>(spellDataPath);
            foreach (var spellData in spellAssets)
            {
                if (!_spellPrototypes.ContainsKey(spellData.id))
                {
                    _spellPrototypes.Add(spellData.id, spellData);
                }
                else
                {
                    Debug.LogWarning($"重复的法术ID: {spellData.id}");
                }
            }
            Debug.Log($"加载了 {_spellPrototypes.Count} 个法术原型。");
        }

        public Spell GetSpell(string spellId)
        {
            if (!_spellPrototypes.TryGetValue(spellId, out SpellData data))
            {
                Debug.LogError($"未找到ID为 '{spellId}' 的法术原型。");
                return null;
            }

            GameObject spellObj = new GameObject(data.spellName);
            Spell spellComponent;

            switch (data.spellType)
            {
                case SpellType.Base:
                    spellComponent = spellObj.AddComponent<BaseSpell>();
                    break;
                case SpellType.Value:
                    spellComponent = spellObj.AddComponent<ValueSpell>();
                    break;
                case SpellType.Modifier:
                    spellComponent = spellObj.AddComponent<ModifierSpell>();
                    break;
                case SpellType.Global:
                    spellComponent = spellObj.AddComponent<GlobalSpell>();
                    break;
                default:
                    Debug.LogError($"未知的法术类型: {data.spellType}");
                    Destroy(spellObj);
                    return null;
            }

            spellComponent.Initialize(data);
            return spellComponent;
        }

        public List<string> ListAllSpellIds()
        {
            return new List<string>(_spellPrototypes.Keys);
        }

        public List<SpellData> ListSpellsByType(SpellType type)
        {
            return _spellPrototypes.Values.Where(s => s.spellType == type).ToList();
        }
    }
}
