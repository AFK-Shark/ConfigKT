using Newtonsoft.Json;
using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

public class RemoteConfigLoader : MonoBehaviour
{
    [SerializeField] private string url;
    [SerializeField] private float timeout;
    [SerializeField] private bool hasInternetConnection;

    private void Awake()
    {
        StartCoroutine(LoadConfig());
    }

    private IEnumerator LoadConfig()
    {
        using (UnityWebRequest www = UnityWebRequest.Get(url))
        {
            www.timeout = (int)timeout;
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success || !hasInternetConnection)
            {
                Debug.LogError($"Ошибка загрузки конфига: {www.error}");

                WeaponConfigContainer localContainer = LoadLocalConfig();
                if (localContainer != null)
                {
                    ApplyConfig(localContainer);
                }
                else
                {
                    Debug.LogError("Не удалось загрузить локальный конфиг, используем дефолтные значения");
                    UseDefaultConfig();
                }
                yield break;
            }

            string csv = www.downloadHandler.text;

            List<WeaponConfg> csvData = new();
            string[] linees = csv.Split('\n');

            int startIndex = 0;
            if (linees.Length > 0 && (linees[0].Contains("id") || linees[0].Contains("Id") || linees[0].Contains("ID")))
            {
                startIndex = 1;
            }

            for (int i = startIndex; i < linees.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(linees[i]))
                    continue;

                string[] values = linees[i].Split(',');

                if (values.Length < 3)
                {
                    Debug.LogWarning($"Пропускаем строку {i}: недостаточно данных");
                    continue;
                }

                string id = values[0];
                int damage = 0;
                float cooldown = 0.1f;

                if (!int.TryParse(values[1], out damage) || damage < 0)
                {
                    Debug.LogWarning($"Некорректное значение damage в строке {i}: {values[1]}, используем 0");
                    damage = 0;
                }

                if (!float.TryParse(values[2], out cooldown) || cooldown <= 0)
                {
                    Debug.LogWarning($"Некорректное значение cooldown в строке {i}: {values[2]}, используем 0.1");
                    cooldown = 0.1f;
                }

                csvData.Add(new WeaponConfg(id, damage, cooldown));
            }

            WeaponConfigContainer dataContainer = new(csvData);
            string json = JsonConvert.SerializeObject(dataContainer);

            SaveConfigLocally(json);

            ApplyConfig(dataContainer);
        }
    }

    private void SaveConfigLocally(string json)
    {
        try
        {
            string filePath = Path.Combine(Application.persistentDataPath, "weapon_config.json");
            File.WriteAllText(filePath, json);
            Debug.Log($"Конфиг сохранен локально: {filePath}");
        }
        catch (Exception ex)
        {
            Debug.LogError($"Ошибка сохранения конфига: {ex.Message}");
        }
    }

    private WeaponConfigContainer LoadLocalConfig()
    {
        try
        {
            string filePath = Path.Combine(Application.persistentDataPath, "weapon_config.json");

            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                WeaponConfigContainer container = JsonConvert.DeserializeObject<WeaponConfigContainer>(json);
                Debug.Log("Локальный конфиг загружен успешно");
                return container;
            }
            else
            {
                Debug.Log("Локальный конфиг не найден");
                return null;
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"Ошибка загрузки локального конфига: {ex.Message}");
            return null;
        }
    }

    private void UseDefaultConfig()
    {
        List<WeaponConfg> defaultConfigs = new List<WeaponConfg>
        {
            new WeaponConfg("default_weapon", 10, 1.0f)
        };

        WeaponConfigContainer defaultContainer = new WeaponConfigContainer(defaultConfigs);
        ApplyConfig(defaultContainer);
    }

    private void ApplyConfig(WeaponConfigContainer dataContainer)
    {
        foreach (var item in dataContainer.Weapons)
        {
            Debug.Log($"Weapon {item.Id}: damage {item.Damage}, cooldown {item.Cooldown}");

            WeaponConfg weapon = new WeaponConfg(item.Id, item.Damage, item.Cooldown);
            weapon.LogStats();
        }
    }
}