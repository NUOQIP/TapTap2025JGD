using UnityEngine;
using CardCore.Data;
// using MoonSharp.Interpreter; // 如果要使用Lua，需要导入MoonSharp

namespace CardCore.Core
{
    public class GlobalSpell : Spell
    {
        public TextAsset luaScript;

        public override void Initialize(SpellData data)
        {
            base.Initialize(data);
            this.luaScript = data.luaScript;
        }

        public override SpellResult Execute(SpellContext context)
        {
            Debug.Log($"执行全局词条 {spellName}, Lua脚本: {(luaScript != null ? luaScript.name : "无")}");

            if (luaScript != null)
            {
                /*
                // MoonSharp示例
                Script script = new Script();
                script.Globals["context"] = context;
                DynValue result = script.DoString(luaScript.text);
                return new SpellResult(spellName, $"执行Lua脚本: {luaScript.name}", result);
                */
            }

            return new SpellResult(spellName, "执行了一个全局效果");
        }
    }
}
