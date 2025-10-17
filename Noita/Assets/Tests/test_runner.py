import os
import sys
from lupa import LuaRuntime

# 将项目根目录添加到Python路径中，以便可以导入Assets下的模块
# 这是为了模拟Unity中Assets文件夹作为根目录的行为
sys.path.insert(0, os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..')))

from Assets.Scripts.Engine.spell import Spell

class LuaTestRunner:
    def __init__(self, tests_path):
        self.tests_path = tests_path
        self.lua = LuaRuntime(unpack_returned_tuples=True)
        self.tests_run = 0
        self.tests_passed = 0
        self.tests_failed = 0

    def run(self):
        print("--- Starting Lua Test Runner ---")
        try:
            for filename in os.listdir(self.tests_path):
                if filename.endswith(".lua"):
                    self._run_tests_in_file(os.path.join(self.tests_path, filename))
        except Exception as e:
            print(f"\n[ERROR] An error occurred during test execution: {e}")
        
        print("\n--- Test Summary ---")
        print(f"Total tests run: {self.tests_run}")
        print(f"  - Passed: {self.tests_passed}")
        print(f"  - Failed: {self.tests_failed}")
        print("--------------------")

        # 如果有测试失败，返回一个非零的退出码
        if self.tests_failed > 0:
            sys.exit(1)

    def _run_tests_in_file(self, filepath):
        print(f"\nRunning tests in: {os.path.basename(filepath)}")
        try:
            with open(filepath, 'r', encoding='utf-8') as f:
                lua_code = f.read()
            
            # 执行脚本并获取返回的测试套件表
            test_suite = self.lua.execute(lua_code)

            if test_suite is None:
                print(f"  [WARNING] Lua script '{os.path.basename(filepath)}' did not return a table. Skipping.")
                return

            # 遍历表中的所有项，查找以 "test_" 开头的函数
            for test_name, test_func in test_suite.items():
                if test_name.startswith('test_') and callable(test_func):
                    self.tests_run += 1
                    try:
                        # 调用测试函数
                        test_func(test_suite) # 将表自身作为self传入
                        print(f"  [PASS] {test_name}")
                        self.tests_passed += 1
                    except Exception as e:
                        print(f"  [FAIL] {test_name}\n    Error: {e}")
                        self.tests_failed += 1
        
        except Exception as e:
            print(f"  [ERROR] Failed to load or run tests from {os.path.basename(filepath)}: {e}")


def main():
    # 定义Lua测试文件所在的目录
    lua_tests_path = os.path.join("Assets", "Tests", "Lua")
    
    # 创建并运行测试器
    runner = LuaTestRunner(lua_tests_path)
    runner.run()

if __name__ == "__main__":
    main()
