using UnityEngine;
using System.IO;
using System.Collections.Generic;

namespace JGD.Save
{
    /// <summary>
    /// 存读档管理器，负责处理游戏数据的序列化和文件读写。
    /// </summary>
    public class SaveManager : MonoBehaviour
    {
        private static SaveManager _instance;
        public static SaveManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<SaveManager>();
                    if (_instance == null)
                    {
                        GameObject go = new GameObject("SaveManager");
                        _instance = go.AddComponent<SaveManager>();
                    }
                }
                return _instance;
            }
        }

        private List<ISaveable> _saveableObjects;
        private string _saveFilePath;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);

            _saveFilePath = Path.Combine(Application.persistentDataPath, "savegame.json");
            _saveableObjects = new List<ISaveable>();
        }

        public void Register(ISaveable saveable)
        {
            if (!_saveableObjects.Contains(saveable))
            {
                _saveableObjects.Add(saveable);
            }
        }

        public void Unregister(ISaveable saveable)
        {
            _saveableObjects.Remove(saveable);
        }

        /// <summary>
        /// 保存游戏。
        /// </summary>
        public void SaveGame()
        {
            SaveData saveData = new SaveData();

            // 遍历所有已注册的可保存对象，并填充数据
            foreach (var saveable in _saveableObjects)
            {
                saveable.PopulateSaveData(saveData);
            }

            // 将数据序列化为JSON字符串
            string json = JsonUtility.ToJson(saveData, true);

            // 写入文件
            File.WriteAllText(_saveFilePath, json);

            Debug.Log($"游戏已保存到: {_saveFilePath}");
        }

        /// <summary>
        /// 读取游戏。
        /// </summary>
        public void LoadGame()
        {
            if (!File.Exists(_saveFilePath))
            {
                Debug.LogWarning("存档文件不存在！");
                return;
            }

            // 从文件读取JSON字符串
            string json = File.ReadAllText(_saveFilePath);

            // 将JSON反序列化为SaveData对象
            SaveData saveData = JsonUtility.FromJson<SaveData>(json);

            // 遍历所有已注册的可保存对象，并加载数据
            foreach (var saveable in _saveableObjects)
            {
                saveable.LoadFromSaveData(saveData);
            }

            Debug.Log("游戏已从存档加载。");
        }
    }
}
